<template>
  <div>
    <h2>Reporte de Saldos de Inventario</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">Filtros</h5>
        <div class="row align-items-end">
          <div class="col-md-4">
            <!-- CAMBIO: Se añade un campo de fecha -->
            <label for="fechaCorte" class="form-label">Saldo a la fecha:</label>
            <input type="date" class="form-control" id="fechaCorte" v-model="fechaCorte">
          </div>
          <div class="col-md-8">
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
        <h5 class="card-title text-center mb-4">Reporte de Saldos por Artículo</h5>
        <!-- CAMBIO: Muestra la fecha de corte del reporte -->
        <p class="text-center text-muted" v-if="fechaReporte">
          Saldos calculados al: {{ new Date(fechaReporte).toLocaleDateString() }}
        </p>

        <div v-if="cargando" class="text-center">Cargando datos...</div>
        <div v-else-if="error" class="alert alert-danger">{{ error }}</div>
        <div v-else-if="!reporteData.length && fechaReporte" class="text-center text-muted">No se encontraron artículos con saldo en la fecha especificada.</div>
        <div v-else-if="!reporteData.length" class="text-center text-muted">Genere un reporte para ver los datos.</div>
        <table v-else class="table table-bordered">
          <thead class="table-dark">
          <tr>
            <th>Artículo</th>
            <!-- CAMBIO: El encabezado ahora refleja la cantidad calculada -->
            <th class="text-end">Cantidad Existente (Saldo)</th>
          </tr>
          </thead>
          <tbody>
          <!-- CAMBIO: Se usan las nuevas propiedades del DTO: nombreArticulo y saldoCalculado -->
          <tr v-for="item in reporteData" :key="item.nombreArticulo">
            <td>{{ item.nombreArticulo }}</td>
            <td class="text-end fw-bold">{{ item.saldoCalculado }}</td>
          </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';

// CAMBIO: Se añade una referencia para la fecha de corte.
const fechaCorte = ref(new Date().toISOString().slice(0, 10));
const fechaReporte = ref(null); // Para saber qué fecha mostrar en el reporte impreso

const reporteData = ref([]);
const cargando = ref(false);
const error = ref(null);
// CAMBIO: La URL ahora apunta al nuevo endpoint.
const API_URL = 'http://localhost:5074/api/Inventarios/reportes/saldos-a-fecha';

const generarReporte = async () => {
  cargando.value = true;
  error.value = null;
  reporteData.value = [];
  try {
    // CAMBIO: Se usa el método POST para enviar la fecha de corte en el cuerpo.
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ fechaCorte: fechaCorte.value })
    });

    if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || 'No se pudo obtener el reporte de saldos.');
    }
    
    reporteData.value = await response.json();
    fechaReporte.value = fechaCorte.value; // Guardar la fecha para mostrarla en el título

  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const imprimirReporte = () => {
  const areaImprimible = document.getElementById('areaImprimible').innerHTML;
  const ventanaImpresion = window.open('', '_blank', 'height=600,width=800');
  ventanaImpresion.document.write('<html><head><title>Reporte de Saldos</title>');
  ventanaImpresion.document.write('<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css">');
  ventanaImpresion.document.write('<style>body { padding: 2rem; }</style>'); // Añadir algo de padding para la impresión
  ventanaImpresion.document.write('</head><body>');
  ventanaImpresion.document.write(areaImprimible);
  ventanaImpresion.document.write('</body></html>');
  ventanaImpresion.document.close();
  ventanaImpresion.print();
};
</script>