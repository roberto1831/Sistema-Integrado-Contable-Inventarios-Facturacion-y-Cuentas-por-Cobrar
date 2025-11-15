<template>
  <div>
    <h2>Tipos de Movimiento de Inventario</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Tipo de Movimiento' : 'Nuevo Tipo de Movimiento' }}</h5>

        <div v-if="error" class="alert alert-danger">{{ error }}</div>

        <form @submit.prevent="guardarTipoMovimiento">
          <div class="row align-items-end">
            <div class="col-md-6 mb-3">
              <label for="nombre" class="form-label">Nombre del Movimiento</label>
              <input type="text" class="form-control" id="nombre" v-model="movimientoActual.nombre" required>
            </div>
            <div class="col-md-3 mb-3">
              <label for="signo" class="form-label">Signo</label>
              <select id="signo" class="form-select" v-model.number="movimientoActual.signo" required>
                <option :value="1">Ingreso (+1)</option>
                <option :value="-1">Egreso (-1)</option>
              </select>
            </div>
            <div class="col-md-3 mb-3">
              <button type="submit" class="btn btn-primary">{{ esEdicion ? 'Actualizar' : 'Guardar' }}</button>
              <button v-if="esEdicion" type="button" class="btn btn-secondary ms-2" @click="cancelarEdicion">Cancelar</button>
            </div>
          </div>
          <input type="hidden" v-model="movimientoActual.codigo_tipo">
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h5 class="card-title">Listado de Tipos de Movimiento</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar tipos de movimiento..." 
                v-model="terminoBusqueda"
                @input="filtrarTiposMovimiento"
              >
            </div>
          </div>
        </div>
        <div v-if="cargando" class="text-center">Cargando...</div>
        <table class="table table-hover">
          <thead>
          <tr>
            <th>Código</th>
            <th>Nombre</th>
            <th>Signo</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="movimiento in tiposMovimientoFiltrados" :key="movimiento.codigo_tipo">
            <td>{{ movimiento.codigo_tipo }}</td>
            <td>{{ movimiento.nombre }}</td>
            <td>
                <span :class="['badge', movimiento.signo > 0 ? 'bg-success' : 'bg-danger']">
                  {{ movimiento.signo > 0 ? 'Ingreso' : 'Egreso' }} ({{ movimiento.signo }})
                </span>
            </td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarTipoMovimiento(movimiento)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarTipoMovimiento(movimiento.codigo_tipo)">Eliminar</button>
            </td>
          </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue';

const API_URL = 'http://localhost:5074/api/Inventarios';

// --- Estado Reactivo ---
const tiposMovimiento = ref([]);
const tiposMovimientoFiltrados = ref([]);
const terminoBusqueda = ref('');
const estadoInicial = {
  codigo_tipo: null,
  nombre: '',
  signo: 1
};
const movimientoActual = ref({ ...estadoInicial });
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);

// --- Cargar los datos ---
const cargarTiposMovimiento = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/tipos-movimiento`);
    if (!response.ok) throw new Error('Error al cargar los tipos de movimiento.');
    tiposMovimiento.value = await response.json();
    tiposMovimientoFiltrados.value = [...tiposMovimiento.value]; // Inicializar los datos filtrados
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

// --- Filtrar tipos de movimiento ---
const filtrarTiposMovimiento = () => {
  if (!terminoBusqueda.value) {
    tiposMovimientoFiltrados.value = [...tiposMovimiento.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  tiposMovimientoFiltrados.value = tiposMovimiento.value.filter(movimiento => 
    movimiento.nombre.toLowerCase().includes(termino) ||
    movimiento.codigo_tipo.toString().includes(termino) ||
    movimiento.signo.toString().includes(termino) ||
    (movimiento.signo > 0 ? 'ingreso' : 'egreso').includes(termino)
  );
};

// --- Preparar edición ---
const editarTipoMovimiento = (movimiento) => {
  esEdicion.value = true;
  movimientoActual.value = { ...movimiento };
};

// --- Cancelar edición ---
const cancelarEdicion = () => {
  esEdicion.value = false;
  error.value = null;
  movimientoActual.value = { ...estadoInicial };
};

// --- Guardar (Crear o Actualizar) ---
const guardarTipoMovimiento = async () => {
  error.value = null;
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/tipos-movimiento/${movimientoActual.value.codigo_tipo}`
      : `${API_URL}/tipos-movimiento`;

  const body = {
    Nombre: movimientoActual.value.nombre,
    Signo: movimientoActual.value.signo,
  };

  try {
    const response = await fetch(url, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    if (!response.ok) {
      const errData = await response.json();
      throw new Error(errData.message || errData.title || 'La operación falló.');
    }
    await cargarTiposMovimiento();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

// --- Eliminar ---
const eliminarTipoMovimiento = async (id) => {
  if (!confirm(`¿Seguro que deseas eliminar el tipo de movimiento con código ${id}?`)) return;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/tipos-movimiento/${id}`, { method: 'DELETE' });
    if (!response.ok) {
      const errData = await response.json();
      throw new Error(errData.message || 'No se pudo eliminar.');
    }
    await cargarTiposMovimiento();
  } catch (err) {
    error.value = err.message;
  }
};

onMounted(cargarTiposMovimiento);
</script>