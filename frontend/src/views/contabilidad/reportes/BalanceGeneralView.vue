<template>
  <div>
    <h2 class="mb-4">Reporte de Balance General</h2>

    <!-- Filtros -->
    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">Filtros</h5>
        <div class="row g-3 align-items-end">
          <div class="col-md-4">
            <label for="fechaInicio" class="form-label">Fecha de Inicio</label>
            <input type="date" class="form-control" id="fechaInicio" v-model="fechaInicio">
          </div>
          <div class="col-md-4">
            <label for="fechaFin" class="form-label">Fecha de Fin</label>
            <input type="date" class="form-control" id="fechaFin" v-model="fechaFin">
          </div>
          <div class="col-md-4">
            <button class="btn btn-primary w-100" @click="generarReporte" :disabled="cargando">
              <span v-if="cargando" class="spinner-border spinner-border-sm me-2"></span>
              {{ cargando ? 'Generando...' : 'Generar Reporte' }}
            </button>
          </div>
        </div>
      </div>
    </div>

    <!-- Reporte -->
    <div v-if="reporteData" class="card border-0 shadow-sm">
      <div class="card-header bg-primary text-white">
        <div class="d-flex justify-content-between align-items-center">
          <h4 class="mb-0">Balance General</h4>
          <button class="btn btn-light btn-sm" @click="imprimirReporte">
            <i class="bi bi-printer"></i> Imprimir
          </button>
        </div>
        <div class="mt-2">
          <small>Del {{ formatDate(fechaInicio) }} al {{ formatDate(fechaFin) }}</small>
        </div>
      </div>
      
      <div class="card-body">
        <!-- Activos -->
        <div class="mb-5">
          <h5 class="text-primary border-bottom pb-2">ACTIVOS</h5>
          <div v-for="grupo in reporteData.activos" :key="grupo.Codigo">
            <CuentaBalance :cuenta="grupo" />
          </div>
          <div class="d-flex justify-content-between border-top pt-2 fw-bold fs-5">
            <span>TOTAL ACTIVOS</span>
            <span>${{ reporteData.totalActivos.toFixed(2) }}</span>
          </div>
        </div>

        <!-- Pasivos y Patrimonio -->
        <div class="row">
          <div class="col-md-6">
            <h5 class="text-success border-bottom pb-2">PASIVOS</h5>
            <div v-for="grupo in reporteData.pasivos" :key="grupo.Codigo">
              <CuentaBalance :cuenta="grupo" />
            </div>
            <div class="d-flex justify-content-between border-top pt-2 fw-bold">
              <span>TOTAL PASIVOS</span>
              <span>${{ reporteData.totalPasivos.toFixed(2) }}</span>
            </div>
          </div>
          
          <div class="col-md-6">
            <h5 class="text-info border-bottom pb-2">PATRIMONIO</h5>
            <div v-for="grupo in reporteData.patrimonio" :key="grupo.Codigo">
              <CuentaBalance :cuenta="grupo" />
            </div>
            <div class="d-flex justify-content-between border-top pt-2 fw-bold">
              <span>TOTAL PATRIMONIO</span>
              <span>${{ reporteData.totalPatrimonio.toFixed(2) }}</span>
            </div>
          </div>
        </div>

        <!-- Totales -->
        <div class="mt-4 pt-3 border-top">
          <div class="d-flex justify-content-between mb-2">
            <span class="fw-bold">TOTAL PASIVOS + PATRIMONIO</span>
            <span class="fw-bold">${{ reporteData.totalPasivoYPatrimonio.toFixed(2) }}</span>
          </div>
          <div class="d-flex justify-content-between">
            <span class="fw-bold">TOTAL ACTIVOS</span>
            <span class="fw-bold">${{ reporteData.totalActivos.toFixed(2) }}</span>
          </div>
          
          <div class="mt-3 text-center">
            <span v-if="reporteData.cuadrado" class="badge bg-success fs-6 p-2">
              <i class="bi bi-check-circle me-2"></i>BALANCE CUADRADO
            </span>
            <span v-else class="badge bg-danger fs-6 p-2">
              <i class="bi bi-exclamation-triangle me-2"></i>BALANCE DESCUADRADO
            </span>
          </div>
        </div>
      </div>
      
      <div class="card-footer text-muted text-center">
        Generado el {{ new Date().toLocaleDateString() }}
      </div>
    </div>

    <!-- Estado vacío -->
    <div v-else-if="!cargando" class="card">
      <div class="card-body text-center py-5">
        <i class="bi bi-graph-up fs-1 text-muted mb-3"></i>
        <p class="text-muted">Utilice los filtros para generar un reporte de Balance General</p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue';
import CuentaBalance from '@/components/CuentaBalance.vue';

const fechaInicio = ref(new Date().toISOString().slice(0, 10));
const fechaFin = ref(new Date().toISOString().slice(0, 10));
const reporteData = ref(null);
const cargando = ref(false);
const error = ref(null);
const API_URL = 'http://localhost:5074/api/Contabilidad/reportes';

const formatDate = (dateString) => {
  return new Date(dateString).toLocaleDateString();
};

const generarReporte = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/balance-general`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ 
        fechaInicio: fechaInicio.value,
        fechaFin: fechaFin.value
      })
    });
    
    if (!response.ok) throw new Error('Error al generar el reporte');
    reporteData.value = await response.json();
  } catch (err) {
    error.value = err.message;
    alert(`Error: ${err.message}`);
  } finally {
    cargando.value = false;
  }
};

const imprimirReporte = () => {
  window.print();
};
</script>

<style scoped>
@media print {
  .card-header, .card-footer {
    background-color: white !important;
    color: black !important;
    border-bottom: 2px solid #333;
  }
  
  .btn {
    display: none;
  }
}
</style>