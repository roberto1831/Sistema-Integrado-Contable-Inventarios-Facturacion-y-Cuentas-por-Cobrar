<template>
  <div>
    <h2>Gestión de Pagos y Cuentas por Cobrar</h2>
    
    <div v-if="userMessage" :class="`alert ${messageType === 'success' ? 'alert-success' : 'alert-danger'}`" role="alert">
      {{ userMessage }}
    </div>

    <div class="card">
      <div class="card-header fw-bold">Facturas con Saldo Pendiente</div>
      <div class="card-body">
        <div v-if="cargando" class="text-center">Cargando facturas...</div>
        <div v-else-if="error" class="alert alert-danger">{{ error }}</div>
        <div v-else-if="facturasPendientes.length === 0" class="text-center text-muted">No hay facturas pendientes de pago.</div>
        <table v-else class="table table-hover">
          <thead>
          <tr>
            <th># Factura</th>
            <th>Cliente</th>
            <th>Fecha Factura</th>
            <th class="text-end">Valor Total</th>
            <th class="text-end">Saldo Pendiente</th>
            <th class="text-center">Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="factura in facturasPendientes" :key="factura.id_cuenta">
            <td>{{ factura.numero_factura }}</td>
            <td>{{ factura.cliente?.nombre || 'N/A' }}</td>
            <td>{{ new Date(factura.fecha_factura).toLocaleDateString() }}</td>
            <td class="text-end">${{ factura.valor_factura.toFixed(2) }}</td>
            <td class="text-end fw-bold text-danger">${{ factura.saldo_pendiente.toFixed(2) }}</td>
            <td class="text-center">
              <button class="btn btn-sm btn-success" @click="abrirModalPago(factura)">Registrar Pago</button>
            </td>
          </tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Modal para Registrar Pago -->
    <div class="modal fade" id="pagoModal" tabindex="-1" ref="pagoModalRef" aria-labelledby="pagoModalLabel" aria-hidden="true">
      <div class="modal-dialog">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title" id="pagoModalLabel">Registrar Pago para Factura #{{ facturaSeleccionada?.numero_factura }}</h5>
            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
          </div>
          <div class="modal-body">
            <form @submit.prevent="registrarPago">
              <div class="mb-3">
                <label for="valorPago" class="form-label">Valor del Pago</label>
                <input type="number" class="form-control" id="valorPago" v-model.number="pagoActual.valorPago" step="0.01" :max="facturaSeleccionada?.saldo_pendiente" required>
              </div>
              <div class="mb-3">
                <label for="formaPago" class="form-label">Forma de Pago</label>
                <select id="formaPago" class="form-select" v-model="pagoActual.codigoForma" required>
                  <option disabled value="">Seleccione...</option>
                  <option v-for="forma in formasDePago" :key="forma.codigoForma" :value="forma.codigoForma">{{ forma.nombre }}</option>
                </select>
              </div>
              <div class="mb-3">
                <label for="cobrador" class="form-label">Cobrador</label>
                <select id="cobrador" class="form-select" v-model="pagoActual.cedulaCobrador" required>
                  <option disabled value="">Seleccione...</option>
                  <option v-for="cobrador in cobradores" :key="cobrador.cedula" :value="cobrador.cedula">{{ cobrador.nombre }}</option>
                </select>
              </div>
              <div class="mb-3">
                <label for="fechaPago" class="form-label">Fecha del Pago</label>
                <input type="date" class="form-control" id="fechaPago" v-model="pagoActual.fechaPago" required>
              </div>
              <div class="d-flex justify-content-end">
                <button type="button" class="btn btn-secondary me-2" data-bs-dismiss="modal">Cancelar</button>
                <button type="submit" class="btn btn-primary" :disabled="guardando">
                  <span v-if="guardando" class="spinner-border spinner-border-sm"></span>
                  {{ guardando ? 'Registrando...' : 'Confirmar Pago' }}
                </button>
              </div>
            </form>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue';
import { Modal } from 'bootstrap';

const facturasPendientes = ref([]);
const facturaSeleccionada = ref(null);
const formasDePago = ref([]);
const cobradores = ref([]);
const pagoActual = ref({});

const pagoModalRef = ref(null);
let pagoModalInstance = null;

const cargando = ref(false);
const guardando = ref(false);
const error = ref(null);
const userMessage = ref('');
const messageType = ref('');

const API_URL = 'http://localhost:5074/api/CuentasPorCobrar';

const cargarDatos = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const [resFacturas, resFormas, resCobradores] = await Promise.all([
      fetch(`${API_URL}/facturas-pendientes`),
      fetch(`${API_URL}/formas-pago`),
      fetch(`${API_URL}/cobradores`)
    ]);
    if (!resFacturas.ok || !resFormas.ok || !resCobradores.ok) throw new Error('Error al cargar datos maestros.');
    facturasPendientes.value = await resFacturas.json();
    formasDePago.value = await resFormas.json();
    cobradores.value = await resCobradores.json();
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const abrirModalPago = (factura) => {
  facturaSeleccionada.value = factura;
  pagoActual.value = {
    idCuenta: factura.id_cuenta,
    valorPago: factura.saldo_pendiente,
    // CORRECCIÓN: La propiedad ahora se llama 'codigoForma' para coincidir con el DTO del backend
    codigoForma: '', 
    cedulaCobrador: '', // También es buena práctica iniciarlo vacío
    fechaPago: new Date().toISOString().slice(0, 10),
    referencia: '',
    observaciones: ''
    
    /*
    codigoForma: formasDePago.value[0]?.codigo_forma || '',
    cedulaCobrador: cobradores.value[0]?.cedula || '',
    fechaPago: new Date().toISOString().slice(0, 10),
    referencia: '',
    observaciones: ''
    */
    /*
    codigoForma: formasDePago.value[0]?.codigo_forma || '',
    cedulaCobrador: cobradores.value[0]?.cedula || '',
    fechaPago: new Date().toISOString().slice(0, 10),
    */
    
  };
  pagoModalInstance?.show();
};

const registrarPago = async () => {
  guardando.value = true;
  userMessage.value = '';
  try {
    const response = await fetch(`${API_URL}/pagos`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(pagoActual.value)
    });
    const resultado = await response.json();
    if (!response.ok) {
      throw new Error(resultado.message || 'Error al registrar el pago.');
    }
    messageType.value = 'success';
    userMessage.value = resultado.message;
    pagoModalInstance?.hide();
    await cargarDatos(); // Recargar la lista de facturas
  } catch (err) {
    messageType.value = 'error';
    userMessage.value = err.message;
  } finally {
    guardando.value = false;
  }
};

onMounted(() => {
  cargarDatos();
  if (pagoModalRef.value) {
    pagoModalInstance = new Modal(pagoModalRef.value);
  }
});

onUnmounted(() => {
  pagoModalInstance?.dispose();
});
</script>