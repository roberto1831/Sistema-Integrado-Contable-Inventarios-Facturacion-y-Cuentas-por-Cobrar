<template>
  <div>
    <h2>Nueva Factura</h2>

    <div v-if="userMessage" :class="`alert ${messageType === 'success' ? 'alert-success' : 'alert-danger'}`" role="alert">
      {{ userMessage }}
    </div>

    <div class="card mb-4">
      <div class="card-header fw-bold">1. Datos de la Cabecera</div>
      <div class="card-body">
        <div v-if="cargando" class="text-center">Cargando datos maestros...</div>
        <div v-else class="row">
          <!-- CAMBIO: Selector de fecha añadido -->
          <div class="col-md-4 mb-3">
            <label for="fecha" class="form-label">Fecha de Factura</label>
            <input type="date" class="form-control" id="fecha" v-model="cabecera.fecha" required>
          </div>
          <!-- CAMBIO: Lista de clientes mejorada -->
          <div class="col-md-4 mb-3">
            <label for="cliente" class="form-label">Cliente</label>
            <select id="cliente" class="form-select" v-model="cabecera.rucCliente" required>
              <option disabled value="">Seleccione un cliente</option>
              <option v-for="cliente in clientes" :key="cliente.ruc" :value="cliente.ruc">
                {{ cliente.ruc }} - {{ cliente.nombre }}
              </option>
            </select>
          </div>
          <div class="col-md-4 mb-3">
            <label for="ciudad" class="form-label">Ciudad de Entrega</label>
            <select id="ciudad" class="form-select" v-model="cabecera.codigoCiudad" required>
              <option disabled value="">Seleccione una ciudad</option>
              <option v-for="ciudad in ciudades" :key="ciudad.codigo_ciudad" :value="ciudad.codigo_ciudad">
                {{ ciudad.nombre }}
              </option>
            </select>
          </div>
        </div>
      </div>
    </div>

    <div class="card mb-4">
      <div class="card-header fw-bold">2. Agregar Artículos al Detalle</div>
      <div class="card-body">
        <form @submit.prevent="agregarDetalle" class="row g-3 align-items-end">
          <div class="col-md-6">
            <label for="articulo-detalle" class="form-label">Artículo</label>
            <select id="articulo-detalle" class="form-select" v-model="detalleActual.codigoArticulo" @change="actualizarPrecioArticulo">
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
            <label for="precio-detalle" class="form-label">Precio Unit.</label>
            <!-- CAMBIO: Precio es de solo lectura -->
            <input type="number" id="precio-detalle" class="form-control" v-model.number="detalleActual.precioUnitario" step="0.01" readonly>
          </div>
          <div class="col-md-2">
            <button type="submit" class="btn btn-info w-100">Agregar</button>
          </div>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-header fw-bold">3. Detalle de la Factura</div>
      <div class="card-body">
        <div v-if="detalles.length === 0" class="text-center text-muted">Aún no se han agregado artículos.</div>
        <table v-else class="table">
          <thead>
          <tr>
            <th>Artículo</th>
            <th class="text-end">Cantidad</th>
            <th class="text-end">Precio Unit.</th>
            <th class="text-end">Subtotal</th>
            <th></th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="(detalle, index) in detalles" :key="detalle.codigoArticulo">
            <td>{{ getArticuloNombre(detalle.codigoArticulo) }}</td>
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
              <td colspan="3" class="text-end">Subtotal:</td>
              <td class="text-end fw-bold">${{ subtotalFactura.toFixed(2) }}</td>
              <td></td>
            </tr>
            <tr>
              <td colspan="3" class="text-end">IVA (12%):</td>
              <td class="text-end fw-bold">${{ ivaFactura.toFixed(2) }}</td>
              <td></td>
            </tr>
            <tr>
              <td colspan="3" class="text-end fs-5">Total Factura:</td>
              <td class="text-end fs-5 fw-bold">${{ totalFactura.toFixed(2) }}</td>
              <td></td>
            </tr>
          </tfoot>
        </table>
      </div>
    </div>

    <div class="mt-4 text-end">
      <button class="btn btn-success btn-lg" @click="guardarFactura" :disabled="!sePuedeGuardar">
        <span v-if="guardando" class="spinner-border spinner-border-sm"></span>
        {{ guardando ? 'Guardando...' : 'Finalizar y Guardar Factura' }}
      </button>
    </div>

  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';

const cabecera = ref({ rucCliente: '', codigoCiudad: '', fecha: new Date().toISOString().slice(0, 10) });
const detalles = ref([]);
const detalleActual = ref({ codigoArticulo: '', cantidad: 1, precioUnitario: 0 });

const clientes = ref([]);
const ciudades = ref([]);
const articulos = ref([]);

const cargando = ref(false);
const guardando = ref(false);
const userMessage = ref('');
const messageType = ref('');

const API_FACTURACION_URL = 'http://localhost:5074/api/Facturacion';
const API_INVENTARIOS_URL = 'http://localhost:5074/api/Inventarios';

const cargarDatosIniciales = async () => {
  cargando.value = true;
  userMessage.value = '';
  try {
    const [resClientes, resCiudades, resArticulos] = await Promise.all([
      fetch(`${API_FACTURACION_URL}/clientes`),
      fetch(`${API_FACTURACION_URL}/ciudades`),
      fetch(`${API_INVENTARIOS_URL}/articulos`)
    ]);
    if (!resClientes.ok || !resCiudades.ok || !resArticulos.ok) throw new Error('No se pudieron cargar los datos maestros.');
    clientes.value = await resClientes.json();
    ciudades.value = await resCiudades.json();
    articulos.value = await resArticulos.json();
  } catch (err) {
    userMessage.value = err.message;
    messageType.value = 'error';
  } finally {
    cargando.value = false;
  }
};

const actualizarPrecioArticulo = () => {
  const articuloSeleccionado = articulos.value.find(a => a.codigoArticulo === detalleActual.value.codigoArticulo);
  if (articuloSeleccionado) {
    detalleActual.value.precioUnitario = articuloSeleccionado.precio;
  }
};

const agregarDetalle = () => {
  userMessage.value = '';
  if (!detalleActual.value.codigoArticulo || detalleActual.value.cantidad <= 0) {
    userMessage.value = 'Por favor, seleccione un artículo y una cantidad válida.';
    messageType.value = 'error';
    return;
  }
  const existe = detalles.value.find(d => d.codigoArticulo === detalleActual.value.codigoArticulo);
  if (existe) {
    userMessage.value = 'El artículo ya ha sido agregado.';
    messageType.value = 'error';
    return;
  }
  
  const articuloSeleccionado = articulos.value.find(a => a.codigoArticulo === detalleActual.value.codigoArticulo);
  if (articuloSeleccionado.saldoActual < detalleActual.value.cantidad) {
      userMessage.value = `Stock insuficiente para "${articuloSeleccionado.nombre}". Saldo actual: ${articuloSeleccionado.saldoActual}.`;
      messageType.value = 'error';
      return;
  }

  detalles.value.push({ ...detalleActual.value });
  detalleActual.value = { codigoArticulo: '', cantidad: 1, precioUnitario: 0 };
};

const quitarDetalle = (index) => {
  detalles.value.splice(index, 1);
};

const resetearFormulario = () => {
    cabecera.value = { rucCliente: '', codigoCiudad: '', fecha: new Date().toISOString().slice(0, 10) };
    detalles.value = [];
    detalleActual.value = { codigoArticulo: '', cantidad: 1, precioUnitario: 0 };
    cargarDatosIniciales(); // Recargar datos por si cambió el stock
}

const guardarFactura = async () => {
  guardando.value = true;
  userMessage.value = '';

  const facturaParaEnviar = {
    ...cabecera.value,
    detalles: detalles.value
  };

  try {
    const response = await fetch(`${API_FACTURACION_URL}/facturas`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(facturaParaEnviar)
    });
    
    const resultado = await response.json();
    if (!response.ok) {
      throw new Error(resultado.message || 'Error al guardar la factura.');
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

const subtotalFactura = computed(() => {
  return detalles.value.reduce((total, item) => total + (item.cantidad * item.precioUnitario), 0);
});

const ivaFactura = computed(() => subtotalFactura.value * 0.12);
const totalFactura = computed(() => subtotalFactura.value + ivaFactura.value);

const sePuedeGuardar = computed(() => {
  return cabecera.value.rucCliente && cabecera.value.codigoCiudad && detalles.value.length > 0 && !guardando.value;
});

const getArticuloNombre = (id) => {
  return articulos.value.find(a => a.codigoArticulo === id)?.nombre || 'Desconocido';
};

onMounted(cargarDatosIniciales);
</script>