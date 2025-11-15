<template>
  <div>
    <h2>Nuevo Comprobante Contable (Asiento Manual)</h2>

    <div class="card mb-4">
      <div class="card-header fw-bold">1. Datos de la Cabecera</div>
      <div class="card-body">
        <div class="row">
          <div class="col-md-4 mb-3">
            <label for="fecha" class="form-label">Fecha del Comprobante</label>
            <input type="date" class="form-control" id="fecha" v-model="cabecera.fecha" required>
          </div>
          <div class="col-md-8 mb-3">
            <label for="observaciones" class="form-label">Observaciones / Concepto</label>
            <input type="text" class="form-control" id="observaciones" v-model="cabecera.observaciones" placeholder="Ej: Asiento de apertura, pago de servicios básicos, etc." required>
          </div>
        </div>
      </div>
    </div>

    <div class="card mb-4">
      <div class="card-header fw-bold">2. Agregar Líneas al Asiento</div>
      <div class="card-body">
        <form @submit.prevent="agregarDetalle" class="row g-3 align-items-end">
          <div class="col-md-5">
            <label class="form-label">Cuenta Contable</label>
            <select class="form-select" v-model="detalleActual.codigoCuenta">
              <option disabled value="">Seleccione una cuenta</option>
              <option v-for="cuenta in cuentasContables" :key="cuenta.codigoCuenta" :value="cuenta.codigoCuenta">
                {{ cuenta.codigoCuenta }} - {{ cuenta.nombre }}
              </option>
            </select>
          </div>
          <div class="col-md-3">
            <label class="form-label">Débito ($)</label>
            <input type="number" class="form-control" v-model.number="detalleActual.debito" @focus="detalleActual.haber = 0" step="0.01" min="0">
          </div>
          <div class="col-md-3">
            <label class="form-label">Haber ($)</label>
            <input type="number" class="form-control" v-model.number="detalleActual.haber" @focus="detalleActual.debito = 0" step="0.01" min="0">
          </div>
          <div class="col-md-1">
            <button type="submit" class="btn btn-info w-100" title="Agregar Línea">+</button>
          </div>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-header fw-bold">3. Detalle del Asiento</div>
      <div class="card-body">
        <div v-if="detalles.length === 0" class="text-center text-muted">El asiento está vacío.</div>
        <table v-else class="table">
          <thead>
          <tr>
            <th>Cuenta</th>
            <th class="text-end">Debe</th>
            <th class="text-end">Haber</th>
            <th></th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="(detalle, index) in detalles" :key="index">
            <td>{{ getCuentaNombre(detalle.codigoCuenta) }}</td>
            <td class="text-end">${{ detalle.debito.toFixed(2) }}</td>
            <td class="text-end">${{ detalle.haber.toFixed(2) }}</td>
            <td class="text-center">
              <button class="btn btn-sm btn-outline-danger" @click="quitarDetalle(index)">X</button>
            </td>
          </tr>
          </tbody>
          <tfoot class="fw-bold fs-5">
          <tr>
            <td>Totales:</td>
            <td class="text-end" :class="esBalanceado ? 'text-success' : 'text-danger'">${{ totalDebito.toFixed(2) }}</td>
            <td class="text-end" :class="esBalanceado ? 'text-success' : 'text-danger'">${{ totalHaber.toFixed(2) }}</td>
            <td>
              <span v-if="esBalanceado" class="badge bg-success">Balanceado</span>
              <span v-else class="badge bg-danger">Descuadrado</span>
            </td>
          </tr>
          </tfoot>
        </table>
      </div>
    </div>

    <div class="mt-4 text-end">
      <button class="btn btn-success btn-lg" @click="guardarComprobante" :disabled="!sePuedeGuardar">
        <span v-if="guardando" class="spinner-border spinner-border-sm"></span>
        {{ guardando ? 'Guardando...' : 'Finalizar y Guardar Comprobante' }}
      </button>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';

// --- Estado Reactivo ---
const cabecera = ref({
  fecha: new Date().toISOString().slice(0, 10),
  observaciones: ''
});
const detalles = ref([]);
const detalleActual = ref({ codigoCuenta: '', debito: 0, haber: 0 });

const cuentasContables = ref([]);
const cargando = ref(false);
const guardando = ref(false);
const error = ref(null);

const API_URL = 'http://localhost:5074/api/Contabilidad';

// --- Lógica ---
const cargarCuentas = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/cuentas`);
    if (!response.ok) throw new Error('No se pudieron cargar las cuentas contables.');
    cuentasContables.value = await response.json();
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const agregarDetalle = () => {
  if (!detalleActual.value.codigoCuenta) {
    alert('Debe seleccionar una cuenta contable.');
    return;
  }
  if (detalleActual.value.debito === 0 && detalleActual.value.haber === 0) {
    alert('Debe ingresar un valor para el débito o el haber.');
    return;
  }

  detalles.value.push({ ...detalleActual.value });

  // Resetear formulario de detalle
  detalleActual.value = { codigoCuenta: '', debito: 0, haber: 0 };
};

const quitarDetalle = (index) => {
  detalles.value.splice(index, 1);
};

const guardarComprobante = async () => {
  guardando.value = true;
  error.value = null;

  const comprobanteParaEnviar = {
    fecha: cabecera.value.fecha,
    observaciones: cabecera.value.observaciones,
    //detalles: detalles.value
    detalles: detalles.value.map(d => ({
      codigoCuenta: d.codigoCuenta,
      debe: d.debito,
      haber: d.haber,
      descripcion: cabecera.value.observaciones
    })

    )
  };

  console.log('Datos a enviar al servidor:', {
    URL: `${API_URL}/comprobantes`,
    Method: 'POST',
    Headers: { 'Content-Type': 'application/json' },
    Body: comprobanteParaEnviar
  });

  console.log('JSON stringificado:', JSON.stringify(comprobanteParaEnviar));

  try {
    const response = await fetch(`${API_URL}/comprobantes`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(comprobanteParaEnviar)
    });
    if (!response.ok) {
      const errData = await response.json();
      throw new Error(errData.message || 'Error al guardar el comprobante.');
    }
    alert('¡Comprobante contable guardado con éxito!');

    // Limpiar formulario
    cabecera.value = { fecha: new Date().toISOString().slice(0, 10), observaciones: '' };
    detalles.value = [];
  } catch (err) {
    console.error('Error al guardar comprobante:', err); 
    error.value = err.message;
    alert(`Error: ${err.message}`);
  } finally {
    guardando.value = false;
  }
};

// --- Propiedades Computadas ---
const totalDebito = computed(() => detalles.value.reduce((sum, item) => sum + item.debito, 0));
const totalHaber = computed(() => detalles.value.reduce((sum, item) => sum + item.haber, 0));

const esBalanceado = computed(() => {
  // Usamos una pequeña tolerancia para evitar problemas con decimales de punto flotante
  return Math.abs(totalDebito.value - totalHaber.value) < 0.001;
});

const sePuedeGuardar = computed(() => {
  return esBalanceado.value &&
      detalles.value.length >= 2 && // Un asiento debe tener al menos 2 líneas
      totalDebito.value > 0 && // El total no puede ser cero
      cabecera.value.observaciones.trim() !== '' &&
      !guardando.value;
});

const getCuentaNombre = (id) => {
  const cuenta = cuentasContables.value.find(c => c.codigoCuenta === id);
  return cuenta ? `${cuenta.codigoCuenta} - ${cuenta.nombre}` : 'Cuenta no encontrada';
};

// --- Ciclo de Vida ---
onMounted(cargarCuentas);
</script>