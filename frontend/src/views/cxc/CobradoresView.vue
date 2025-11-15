<template>
  <div>
    <h2>Gestión de Cobradores</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Cobrador' : 'Nuevo Cobrador' }}</h5>

        <div v-if="error" class="alert alert-danger">{{ error }}</div>

        <form @submit.prevent="guardarCobrador">
          <div class="row">
            <div class="col-md-4 mb-3">
              <label for="cedula" class="form-label">Cédula</label>
              <input type="text" class="form-control" id="cedula" v-model="cobradorActual.cedula" :disabled="esEdicion" required>
            </div>
            <div class="col-md-8 mb-3">
              <label for="nombre" class="form-label">Nombre Completo</label>
              <input type="text" class="form-control" id="nombre" v-model="cobradorActual.nombre" required>
            </div>

            <div class="col-md-7 mb-3">
              <label for="direccion" class="form-label">Dirección</label>
              <input type="text" class="form-control" id="direccion" v-model="cobradorActual.direccion">
            </div>
            <div class="col-md-5 mb-3">
              <label for="telefono" class="form-label">Teléfono</label>
              <input type="tel" class="form-control" id="telefono" v-model="cobradorActual.telefono" required>
            </div>
          </div>
          <button type="submit" class="btn btn-primary">{{ esEdicion ? 'Actualizar' : 'Guardar' }}</button>
          <button type="button" class="btn btn-secondary ms-2" @click="cancelarEdicion">Cancelar</button>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h5 class="card-title">Listado de Cobradores</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar cobradores..." 
                v-model="terminoBusqueda"
                @input="filtrarCobradores"
              >
            </div>
          </div>
        </div>
        <div v-if="cargando" class="text-center">Cargando...</div>
        <table class="table table-hover">
          <thead>
          <tr>
            <th>Cédula</th>
            <th>Nombre</th>
            <th>Dirección</th>
            <th>Teléfono</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="cobrador in cobradoresFiltrados" :key="cobrador.cedula">
            <td>{{ cobrador.cedula }}</td>
            <td>{{ cobrador.nombre }}</td>
            <td>{{ cobrador.direccion }}</td>
            <td>{{ cobrador.telefono }}</td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarCobrador(cobrador)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarCobrador(cobrador.cedula)">Eliminar</button>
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

const API_URL = 'http://localhost:5074/api/CuentasPorCobrar';

const cobradores = ref([]);
const cobradoresFiltrados = ref([]);
const terminoBusqueda = ref('');
const estadoInicial = {
  cedula: '',
  nombre: '',
  direccion: '',
  telefono: ''
};
const cobradorActual = ref({ ...estadoInicial });
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);

const cargarCobradores = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/cobradores`);
    if (!response.ok) throw new Error('Error al cargar cobradores.');
    cobradores.value = await response.json();
    cobradoresFiltrados.value = [...cobradores.value]; // Inicializar lista filtrada
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const filtrarCobradores = () => {
  if (!terminoBusqueda.value) {
    cobradoresFiltrados.value = [...cobradores.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  cobradoresFiltrados.value = cobradores.value.filter(cobrador => 
    cobrador.cedula.toLowerCase().includes(termino) ||
    cobrador.nombre.toLowerCase().includes(termino) ||
    (cobrador.direccion && cobrador.direccion.toLowerCase().includes(termino)) ||
    cobrador.telefono.includes(termino)
  );
};

const editarCobrador = (cobrador) => {
  esEdicion.value = true;
  cobradorActual.value = { ...cobrador };
};

const cancelarEdicion = () => {
  esEdicion.value = false;
  error.value = null;
  cobradorActual.value = { ...estadoInicial };
};

const guardarCobrador = async () => {
  error.value = null;
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/cobradores/${cobradorActual.value.cedula}`
      : `${API_URL}/cobradores`;

  const body = {
    Cedula: cobradorActual.value.cedula,
    Nombre: cobradorActual.value.nombre,
    Direccion: cobradorActual.value.direccion,
    Telefono: cobradorActual.value.telefono
  };

  const requestBody = esEdicion.value
      ? { Nombre: body.Nombre, Direccion: body.Direccion, Telefono: body.Telefono }
      : body;

  try {
    const response = await fetch(url, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(requestBody)
    });

    if (!response.ok) {
      const errorData = await response.json();
      const errorMessage = errorData.errors ? Object.values(errorData.errors).flat().join(' ') : (errorData.message || errorData.title || 'La operación falló.');
      throw new Error(errorMessage);
    }

    await cargarCobradores();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

const eliminarCobrador = async (cedula) => {
  if (!confirm(`¿Seguro que deseas eliminar al cobrador con cédula ${cedula}?`)) return;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/cobradores/${cedula}`, { method: 'DELETE' });
    if (!response.ok) {
      throw new Error('No se pudo eliminar el cobrador.');
    }
    await cargarCobradores();
  } catch (err) {
    error.value = err.message;
  }
};

onMounted(cargarCobradores);
</script>