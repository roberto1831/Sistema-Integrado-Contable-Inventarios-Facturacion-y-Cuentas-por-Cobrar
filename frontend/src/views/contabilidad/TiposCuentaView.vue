<template>
  <div>
    <h2>Gestión de Tipos de Cuenta</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Tipo de Cuenta' : 'Nuevo Tipo de Cuenta' }}</h5>

        <div v-if="error" class="alert alert-danger">{{ error }}</div>

        <form @submit.prevent="guardarTipoCuenta">
          <div class="row align-items-end">
            <div class="col-md-6">
              <label for="nombre" class="form-label">Nombre del Tipo de Cuenta</label>
              <input type="text" class="form-control" id="nombre" v-model="tipoCuentaActual.nombre" required>
            </div>

            <div class="col-md-3">
              <label for="naturaleza" class="form-label">Naturaleza</label>
              <select id="naturaleza" class="form-select" v-model="tipoCuentaActual.naturaleza" required>
                <option value="D">Deudora (D)</option>
                <option value="C">Acreedora (C)</option>
              </select>
            </div>

            <div class="col-md-3">
              <button type="submit" class="btn btn-primary">{{ esEdicion ? 'Actualizar' : 'Guardar' }}</button>
              <button v-if="esEdicion" type="button" class="btn btn-secondary ms-2" @click="cancelarEdicion">Cancelar</button>
            </div>
          </div>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h5 class="card-title">Listado de Tipos de Cuenta</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar tipos de cuenta..." 
                v-model="terminoBusqueda"
                @input="filtrarTiposCuenta"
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
            <th>Naturaleza</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="tipo in tiposDeCuentaFiltrados" :key="tipo.codigoTipo">
            <td>{{ tipo.codigoTipo }}</td>
            <td>{{ tipo.nombre }}</td>
            <td>
                <span :class="['badge', tipo.naturaleza === 'D' ? 'bg-primary' : 'bg-warning']">
                  {{ tipo.naturaleza === 'D' ? 'Deudora' : 'Acreedora' }}
                </span>
            </td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarTipoCuenta(tipo)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarTipoCuenta(tipo.codigoTipo)">Eliminar</button>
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

const API_URL = 'http://localhost:5074/api/Contabilidad';

const tiposDeCuenta = ref([]);
const tiposDeCuentaFiltrados = ref([]);
const terminoBusqueda = ref('');

const estadoInicial = {
  codigoTipo: null,
  nombre: '',
  naturaleza: 'D' // Valor por defecto
};
const tipoCuentaActual = ref({ ...estadoInicial });
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);

const cargarTiposDeCuenta = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/tipos-cuenta`);
    if (!response.ok) throw new Error('Error al cargar los tipos de cuenta.');
    tiposDeCuenta.value = await response.json();
    tiposDeCuentaFiltrados.value = [...tiposDeCuenta.value]; // Inicializar lista filtrada
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const filtrarTiposCuenta = () => {
  if (!terminoBusqueda.value) {
    tiposDeCuentaFiltrados.value = [...tiposDeCuenta.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  tiposDeCuentaFiltrados.value = tiposDeCuenta.value.filter(tipo => 
    tipo.codigoTipo.toString().includes(termino) ||
    tipo.nombre.toLowerCase().includes(termino) ||
    (tipo.naturaleza === 'D' ? 'deudora' : 'acreedora').includes(termino) ||
    tipo.naturaleza.toLowerCase().includes(termino)
  );
};

const editarTipoCuenta = (tipo) => {
  esEdicion.value = true;
  tipoCuentaActual.value = { ...tipo };
};

const cancelarEdicion = () => {
  esEdicion.value = false;
  error.value = null;
  tipoCuentaActual.value = { ...estadoInicial };
};

const guardarTipoCuenta = async () => {
  error.value = null;
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/tipos-cuenta/${tipoCuentaActual.value.codigoTipo}`
      : `${API_URL}/tipos-cuenta`;

  const body = {
    Nombre: tipoCuentaActual.value.nombre,
    Naturaleza: tipoCuentaActual.value.naturaleza
  };

  try {
    const response = await fetch(url, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });

    if (!response.ok) {
      const errorData = await response.json();
      const errorMessage = errorData.errors ? Object.values(errorData.errors).flat().join(' ') : (errorData.message || errorData.title || 'La operación falló.');
      throw new Error(errorMessage);
    }

    await cargarTiposDeCuenta();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

const eliminarTipoCuenta = async (id) => {
  if (!confirm(`¿Seguro que deseas eliminar el tipo de cuenta con código ${id}?`)) return;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/tipos-cuenta/${id}`, { method: 'DELETE' });
    if (!response.ok) {
      const errorData = await response.json();
      throw new Error(errorData.message || 'No se pudo eliminar.');
    }
    await cargarTiposDeCuenta();
  } catch (err) {
    error.value = err.message;
  }
};

onMounted(cargarTiposDeCuenta);
</script>