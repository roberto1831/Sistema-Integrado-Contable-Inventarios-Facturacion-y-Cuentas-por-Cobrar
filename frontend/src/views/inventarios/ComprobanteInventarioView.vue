<template>
  <div>
    <h2>Nuevo Comprobante de Inventario</h2>

    <div v-if="userMessage" :class="`alert ${messageType === 'success' ? 'alert-success' : 'alert-danger'}`" role="alert">
      {{ userMessage }}
    </div>

    <div class="card mb-4">
      <div class="card-header fw-bold">1. Datos de la Cabecera</div>
      <div class="card-body">
        <div v-if="cargando" class="text-center">Cargando datos maestros...</div>
        <div v-else class="row">
          <div class="col-md-4 mb-3">
            <label for="tipoMovimiento" class="form-label">Tipo de Movimiento</label>
            <select id="tipoMovimiento" class="form-select" v-model="cabecera.tipoMovimientoId" required>
              <option disabled value="">Seleccione un tipo de movimiento</option>
              <option v-for="tipo in tiposMovimiento" :key="tipo.codigo_tipo" :value="tipo.codigo_tipo">
                {{ tipo.nombre }}
              </option>
            </select>
          </div>
          <!-- CORRECCIÓN: Campo de Fecha añadido y visible -->
          <div class="col-md-4 mb-3">
            <label for="fecha" class="form-label">Fecha del Comprobante</label>
            <input type="date" class="form-control" id="fecha" v-model="cabecera.fecha" required>
          </div>
           <!-- CORRECCIÓN: Campo de Observaciones añadido -->
          <div class="col-md-4 mb-3">
            <label for="observaciones" class="form-label">Observaciones</label>
            <input type="text" class="form-control" id="observaciones" v-model="cabecera.observaciones" placeholder="Ej: Compra a proveedor X...">
          </div>
        </div>
      </div>
    </div>

    <!-- El resto del template (detalle, tabla, botones) se mantiene igual -->
    <div class="card mb-4">
      <div class="card-header fw-bold">2. Agregar Artículos al Detalle</div>
      <div class="card-body">
        <form @submit.prevent="agregarDetalle" class="row g-3 align-items-end">
          <div class="col-md-5">
            <label for="articulo-detalle" class="form-label">Artículo</label>
            <select id="articulo-detalle" class="form-select" v-model="detalleActual.articuloId" @change="actualizarPrecioArticulo">
              <option disabled value="">Seleccione un artículo</option>
              <option v-for="articulo in articulos" :key="articulo.codigoArticulo" :value="articulo.codigoArticulo">
                {{ articulo.nombre }} (Stock: {{ articulo.saldoActual }})
              </option>
            </select>
          </div>
          <div class="col-md-2">
            <label for="cantidad-detalle" class="form-label">Cantidad</label>
            <input type="number" id="cantidad-detalle" class="form-control" v-model.number="detalleActual.cantidad" min="1">
          </div>
          <div class="col-md-2">
            <label for="precio-detalle" class="form-label">Precio/Costo Unit.</label>
            <input type="number" id="precio-detalle" class="form-control" v-model.number="detalleActual.precioUnitario" step="0.01">
          </div>
          <div class="col-md-3">
            <button type="submit" class="btn btn-info w-100">Agregar al Comprobante</button>
          </div>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-header fw-bold">3. Detalle del Comprobante</div>
      <div class="card-body">
        <div v-if="detalles.length === 0" class="text-center text-muted">Aún no se han agregado artículos.</div>
        <table v-else class="table table-striped">
          <thead>
          <tr>
            <th>Artículo</th>
            <th class="text-end">Cantidad</th>
            <th class="text-end">Precio/Costo Unit.</th>
            <th class="text-end">Subtotal</th>
            <th></th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="(detalle, index) in detalles" :key="index">
            <td>{{ getArticuloNombre(detalle.articuloId) }}</td>
            <td class="text-end">{{ detalle.cantidad }}</td>
            <td class="text-end">${{ detalle.precioUnitario.toFixed(2) }}</td>
            <td class="text-end fw-bold">${{ (detalle.cantidad * detalle.precioUnitario).toFixed(2) }}</td>
            <td class="text-center">
              <button class="btn btn-sm btn-outline-danger" @click="quitarDetalle(index)">Quitar</button>
            </td>
          </tr>
          </tbody>
          <tfoot>
          <tr>
            <td colspan="3" class="text-end fs-4">Total Comprobante:</td>
            <td class="text-end fs-4 fw-bold">${{ totalComprobante.toFixed(2) }}</td>
            <td></td>
          </tr>
          </tfoot>
        </table>
      </div>
    </div>

    <div class="mt-4 text-end">
      <button class="btn btn-success btn-lg" @click="guardarComprobante" :disabled="!sePuedeGuardar">
        <span v-if="guardando" class="spinner-border spinner-border-sm"></span>
        {{ guardando ? 'Procesando...' : 'Finalizar y Guardar Comprobante' }}
      </button>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';

const API_BASE_URL = 'http://localhost:5074/api';

// CORRECCIÓN: Se añade 'observaciones' al estado inicial de la cabecera
const cabecera = ref({ tipoMovimientoId: '', fecha: new Date().toISOString().slice(0, 10), observaciones: '' });
const detalles = ref([]);
const detalleActual = ref({ articuloId: '', cantidad: 1, precioUnitario: 0 });

const tiposMovimiento = ref([]);
const articulos = ref([]);

const cargando = ref(false);
const guardando = ref(false);
const userMessage = ref('');
const messageType = ref('');

const cargarDatosIniciales = async () => {
  cargando.value = true;
  userMessage.value = '';
  try {
    const [resTipos, resArticulos] = await Promise.all([
      fetch(`${API_BASE_URL}/Inventarios/tipos-movimiento`),
      fetch(`${API_BASE_URL}/Inventarios/articulos`)
    ]);
    if (!resTipos.ok || !resArticulos.ok) throw new Error('No se pudieron cargar los datos maestros.');
    tiposMovimiento.value = await resTipos.json();
    articulos.value = await resArticulos.json();
  } catch (err) {
    userMessage.value = err.message;
    messageType.value = 'error';
  } finally {
    cargando.value = false;
  }
};

const actualizarPrecioArticulo = () => {
  const articuloSeleccionado = articulos.value.find(a => a.codigoArticulo === detalleActual.value.articuloId);
  if (articuloSeleccionado) {
    detalleActual.value.precioUnitario = articuloSeleccionado.precio;
  }
};

const agregarDetalle = () => {
  userMessage.value = '';
  const articuloSeleccionado = articulos.value.find(a => a.codigoArticulo === detalleActual.value.articuloId);
  
  if (!articuloSeleccionado || detalleActual.value.cantidad <= 0 || !detalleActual.value.articuloId) {
    userMessage.value = 'Por favor, seleccione un artículo y una cantidad válida.';
    messageType.value = 'error';
    return;
  }

  const tipoMovimientoSel = tiposMovimiento.value.find(t => t.codigo_tipo === cabecera.value.tipoMovimientoId);
  if (tipoMovimientoSel?.signo === -1 && articuloSeleccionado.saldoActual < detalleActual.value.cantidad) {
    userMessage.value = `Stock insuficiente para "${articuloSeleccionado.nombre}". Saldo actual: ${articuloSeleccionado.saldoActual}.`;
    messageType.value = 'error';
    return;
  }
  
  const existe = detalles.value.find(d => d.articuloId === detalleActual.value.articuloId);
  if (existe) {
    userMessage.value = 'El artículo ya ha sido agregado al detalle.';
    messageType.value = 'error';
    return;
  }

  detalles.value.push({ ...detalleActual.value });
  detalleActual.value = { articuloId: '', cantidad: 1, precioUnitario: 0 };
};

const quitarDetalle = (index) => {
  detalles.value.splice(index, 1);
};

const resetearFormulario = () => {
  cabecera.value = { tipoMovimientoId: '', fecha: new Date().toISOString().slice(0, 10), observaciones: '' };
  detalles.value = [];
  detalleActual.value = { articuloId: '', cantidad: 1, precioUnitario: 0 };
  cargarDatosIniciales();
}

const guardarComprobante = async () => {
  guardando.value = true;
  userMessage.value = '';

  const comprobanteParaEnviar = {
    TipoMovimiento: cabecera.value.tipoMovimientoId,
    Fecha: cabecera.value.fecha,
    // CORRECCIÓN: Se envían las observaciones
    Observaciones: cabecera.value.observaciones,
    Detalles: detalles.value.map(d => ({
      CodigoArticulo: d.articuloId,
      Cantidad: d.cantidad,
      PrecioUnitario: d.precioUnitario
    }))
  };

  try {
    const response = await fetch(`${API_BASE_URL}/Inventarios/comprobantes`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(comprobanteParaEnviar)
    });

    const resultado = await response.json();

    if (!response.ok) {
      throw new Error(resultado.message || 'Ocurrió un error al guardar el comprobante.');
    }
    
    messageType.value = 'success';
    userMessage.value = resultado.message;
    resetearFormulario();

  } catch (err) {
    messageType.value = 'error';
    userMessage.value = err.message;
  } finally {
    guardando.value = false;
  }
};

const totalComprobante = computed(() => {
  return detalles.value.reduce((total, item) => total + (item.cantidad * item.precioUnitario), 0);
});

const sePuedeGuardar = computed(() => {
  return cabecera.value.tipoMovimientoId && detalles.value.length > 0 && !guardando.value;
});

const getArticuloNombre = (id) => {
  return articulos.value.find(a => a.codigoArticulo === id)?.nombre || 'Artículo no encontrado';
};

onMounted(cargarDatosIniciales);
</script>