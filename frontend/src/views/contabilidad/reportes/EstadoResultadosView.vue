<template>
  <div>
    <h2 class="mb-4">Reporte de Estado de Resultados</h2>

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
          <h4 class="mb-0">Estado de Resultados</h4>
          <button class="btn btn-light btn-sm" @click="imprimirReporte">
            <i class="bi bi-printer"></i> Imprimir
          </button>
        </div>
        <div class="mt-2">
          <small>Del {{ formatDate(fechaInicio) }} al {{ formatDate(fechaFin) }}</small>
        </div>
      </div>
      
      <div class="card-body">
        <!-- Ingresos -->
        <div class="mb-5">
          <h5 class="text-success border-bottom pb-2">
            <i class="bi bi-arrow-up-circle me-2"></i>INGRESOS
          </h5>
          <div v-for="grupo in reporteData.ingresos" :key="grupo.Codigo">
            <CuentaBalance :cuenta="grupo" />
          </div>
          <div class="d-flex justify-content-between border-top pt-2 fw-bold fs-5">
            <span>TOTAL INGRESOS</span>
            <span class="text-success">${{ reporteData.totalIngresos.toFixed(2) }}</span>
          </div>
        </div>

        <!-- Egresos -->
        <div class="mb-5">
          <h5 class="text-danger border-bottom pb-2">
            <i class="bi bi-arrow-down-circle me-2"></i>EGRESOS
          </h5>
          <div v-for="grupo in reporteData.egresos" :key="grupo.Codigo">
            <CuentaBalance :cuenta="grupo" />
          </div>
          <div class="d-flex justify-content-between border-top pt-2 fw-bold fs-5">
            <span>TOTAL EGRESOS</span>
            <span class="text-danger">${{ reporteData.totalEgresos.toFixed(2) }}</span>
          </div>
        </div>

        <!-- Utilidad/Perdida -->
        <div class="mt-5 pt-4 border-top">
          <div class="d-flex justify-content-between fw-bold fs-3" 
               :class="reporteData.utilidadOPerdida >= 0 ? 'text-success' : 'text-danger'">
            <span>
              <i :class="reporteData.utilidadOPerdida >= 0 ? 'bi bi-graph-up' : 'bi bi-graph-down'" class="me-2"></i>
              {{ reporteData.utilidadOPerdida >= 0 ? 'UTILIDAD' : 'PÉRDIDA' }} DEL PERÍODO
            </span>
            <span>${{ Math.abs(reporteData.utilidadOPerdida).toFixed(2) }}</span>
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
        <p class="text-muted">Utilice los filtros para generar un reporte de Estado de Resultados</p>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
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
    const response = await fetch(`${API_URL}/estado-resultados`, {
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

.border-bottom {
  border-bottom: 2px solid #dee2e6 !important;
}
</style>