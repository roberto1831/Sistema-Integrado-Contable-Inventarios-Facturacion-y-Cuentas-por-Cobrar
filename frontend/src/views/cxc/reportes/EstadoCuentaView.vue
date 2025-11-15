<template>
  <div>
    <h2>Reporte de Estado de Cuentas por Factura</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">Filtros</h5>
        <div class="row align-items-end">
          <div class="col-md-4">
            <label for="fechaInicio" class="form-label">Fecha de Inicio</label>
            <input type="date" class="form-control" id="fechaInicio" v-model="fechaInicio">
          </div>
          <div class="col-md-4">
            <label for="fechaFin" class="form-label">Fecha de Fin</label>
            <input type="date" class="form-control" id="fechaFin" v-model="fechaFin">
          </div>
          <div class="col-md-4">
            <button class="btn btn-primary me-2" @click="generarReporte" :disabled="cargando">
              <span v-if="cargando" class="spinner-border spinner-border-sm"></span>
              Generar Reporte
            </button>
            <button class="btn btn-secondary" @click="imprimirReporte" :disabled="!reporteData.length">
              Imprimir
            </button>
          </div>
        </div>
      </div>
    </div>

    <div id="areaImprimible" class="card">
      <div class="card-body">
        <h5 class="card-title text-center mb-4">Estado de Cuentas por Factura</h5>
        <p class="text-center text-muted" v-if="fechasReporte">
          Período del {{ new Date(fechasReporte.inicio).toLocaleDateString() }} al {{ new Date(fechasReporte.fin).toLocaleDateString() }}
        </p>

        <div v-if="cargando" class="text-center">Cargando datos...</div>
        <div v-else-if="error" class="alert alert-danger">{{ error }}</div>
        <div v-else-if="!reporteData.length && fechasReporte" class="text-center text-muted">No se encontraron datos en el rango de fechas seleccionado.</div>
        <div v-else-if="!reporteData.length" class="text-center text-muted">Seleccione un rango de fechas y genere el reporte.</div>
        <table v-else class="table table-bordered">
          <thead class="table-dark">
          <tr>
            <th># Factura</th>
            <th>Cliente</th>
            <th class="text-end">Valor Factura</th>
            <th class="text-end">Saldo por Cobrar</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="item in reporteData" :key="item.numeroFactura">
            <td>{{ item.numeroFactura }}</td>
            <td>{{ item.cliente }}</td>
            <td class="text-end">${{ item.valorFactura.toFixed(2) }}</td>
            <td class="text-end fw-bold">${{ item.saldoPorCobrar.toFixed(2) }}</td>
          </tr>
          </tbody>
          <tfoot class="fw-bold fs-5">
          <tr>
            <td colspan="2" class="text-end">Totales:</td>
            <td class="text-end">${{ totalValorFactura.toFixed(2) }}</td>
            <td class="text-end">${{ totalSaldoPorCobrar.toFixed(2) }}</td>
          </tr>
          </tfoot>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';

// --- Estado Reactivo ---
const fechaInicio = ref(new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().slice(0, 10)); // Primer día del mes
const fechaFin = ref(new Date().toISOString().slice(0, 10)); // Hoy
const fechasReporte = ref(null); // Para mostrar el rango en el reporte generado

const reporteData = ref([]);
const cargando = ref(false);
const error = ref(null);
const API_URL = 'http://localhost:5074/api/CuentasPorCobrar/reportes/estado-cuenta';

// --- Lógica de la Vista ---
const generarReporte = async () => {
  cargando.value = true;
  error.value = null;
  reporteData.value = []; // Limpiar datos anteriores
  try {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ 
        fechaInicio: fechaInicio.value, 
        fechaFin: fechaFin.value 
      })
    });
    
    if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || 'No se pudo obtener el reporte.');
    }
    
    reporteData.value = await response.json();
    fechasReporte.value = { inicio: fechaInicio.value, fin: fechaFin.value };

  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

// --- Propiedades Computadas para los Totales ---
const totalValorFactura = computed(() => {
  return reporteData.value.reduce((sum, item) => sum + item.valorFactura, 0);
});
const totalSaldoPorCobrar = computed(() => {
  return reporteData.value.reduce((sum, item) => sum + item.saldoPorCobrar, 0);
});

// --- Funcionalidad de Impresión ---
const imprimirReporte = () => {
  const areaImprimible = document.getElementById('areaImprimible').innerHTML;
  const ventanaImpresion = window.open('', '_blank', 'height=600,width=800');
  ventanaImpresion.document.write('<html><head><title>Estado de Cuentas por Factura</title>');
  // Incluimos Bootstrap para que la impresión se vea bien
  ventanaImpresion.document.write('<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css">');
  ventanaImpresion.document.write('<style>body { padding: 2rem; }</style>');
  ventanaImpresion.document.write('</head><body>');
  ventanaImpresion.document.write(areaImprimible);
  ventanaImpresion.document.write('</body></html>');
  ventanaImpresion.document.close();
  ventanaImpresion.print();
};
</script>