<template>
  <div>
    <h2>Reporte Cruzado: Valores Recaudados por Cobrador</h2>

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
            <button class="btn btn-secondary" @click="imprimirReporte" :disabled="!matriz.cobradores.length">
              Imprimir
            </button>
          </div>
        </div>
      </div>
    </div>

    <div id="areaImprimible" class="card">
      <div class="card-body">
        <h5 class="card-title text-center mb-4">Reporte Cruzado de Valores Recaudados</h5>
        <p class="text-center text-muted" v-if="fechasReporte">
          Período del {{ new Date(fechasReporte.inicio).toLocaleDateString() }} al {{ new Date(fechasReporte.fin).toLocaleDateString() }}
        </p>

        <div v-if="cargando" class="text-center">Cargando datos...</div>
        <div v-else-if="error" class="alert alert-danger">{{ error }}</div>
        <div v-else-if="!matriz.cobradores.length && fechasReporte" class="text-center text-muted">No se encontraron pagos en el rango de fechas especificado.</div>
        <div v-else-if="!matriz.cobradores.length" class="text-center text-muted">Genere un reporte para ver los datos.</div>
        <div v-else class="table-responsive">
          <table class="table table-bordered table-sm">
            <thead class="table-dark">
            <tr>
              <th style="min-width: 180px;">Cobrador</th>
              <th v-for="forma in matriz.formasDePago" :key="forma" class="text-center">{{ forma }}</th>
            </tr>
            </thead>
            <tbody>
            <tr v-for="cobrador in matriz.cobradores" :key="cobrador">
              <td class="fw-bold">{{ cobrador }}</td>
              <td v-for="forma in matriz.formasDePago" :key="forma" class="text-end">
                ${{ (matriz.datos[cobrador]?.[forma] || 0).toFixed(2) }}
              </td>
            </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';

// --- Estado Reactivo ---
const fechaInicio = ref(new Date(new Date().getFullYear(), new Date().getMonth(), 1).toISOString().slice(0, 10)); // Primer día del mes
const fechaFin = ref(new Date().toISOString().slice(0, 10)); // Hoy
const fechasReporte = ref(null);

const matriz = ref({ cobradores: [], formasDePago: [], datos: {} });
const cargando = ref(false);
const error = ref(null);
const API_URL = 'http://localhost:5074/api/CuentasPorCobrar/reportes/recaudado-por-cobrador';

const generarReporte = async () => {
  cargando.value = true;
  error.value = null;
  matriz.value = { cobradores: [], formasDePago: [], datos: {} };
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
    const dataPlana = await response.json();

    procesarDatosParaMatriz(dataPlana);
    fechasReporte.value = { inicio: fechaInicio.value, fin: fechaFin.value };

  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const procesarDatosParaMatriz = (data) => {
  if (!data || data.length === 0) return;
  const cobradoresUnicos = [...new Set(data.map(item => item.cobrador))].sort();
  const formasDePagoUnicas = [...new Set(data.map(item => item.formaDePago))].sort();
  const datosMatriz = {};

  for (const cobrador of cobradoresUnicos) {
    datosMatriz[cobrador] = {};
    for (const forma of formasDePagoUnicas) {
      datosMatriz[cobrador][forma] = 0;
    }
  }

  for (const item of data) {
    datosMatriz[item.cobrador][item.formaDePago] = item.valorRecaudado;
  }

  matriz.value = {
    cobradores: cobradoresUnicos,
    formasDePago: formasDePagoUnicas,
    datos: datosMatriz
  };
};

const imprimirReporte = () => {
  const areaImprimible = document.getElementById('areaImprimible').innerHTML;
  const ventanaImpresion = window.open('', '_blank', 'height=600,width=800');
  ventanaImpresion.document.write('<html><head><title>Reporte de Recaudación</title>');
  ventanaImpresion.document.write('<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css">');
  ventanaImpresion.document.write('<style>body { padding: 2rem; } .table-responsive { overflow-x: visible !important; }</style>');
  ventanaImpresion.document.write('</head><body>');
  ventanaImpresion.document.write(areaImprimible);
  ventanaImpresion.document.write('</body></html>');
  ventanaImpresion.document.close();
  ventanaImpresion.print();
};
</script>