<template>
  <div>
    <h2>Gestión de Ciudades de Entrega</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Ciudad' : 'Nueva Ciudad' }}</h5>
        <form @submit.prevent="guardarCiudad" class="d-flex align-items-end">
          <div class="flex-grow-1 me-3">
            <label for="nombre" class="form-label">Nombre de la Ciudad</label>
            <input type="text" class="form-control" id="nombre" v-model="ciudadActual.nombre" required>
            <input type="hidden" v-model="ciudadActual.codigo_ciudad">
          </div>
          <div>
            <button type="submit" class="btn btn-primary">{{ esEdicion ? 'Actualizar' : 'Guardar' }}</button>
            <button v-if="esEdicion" type="button" class="btn btn-secondary ms-2" @click="cancelarEdicion">Cancelar</button>
          </div>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h5 class="card-title">Listado de Ciudades</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar ciudades..." 
                v-model="terminoBusqueda"
                @input="filtrarCiudades"
              >
            </div>
          </div>
        </div>
        <div v-if="cargando" class="text-center">Cargando...</div>
        <div v-if="error" class="alert alert-danger">{{ error }}</div>
        <table class="table table-hover">
          <thead>
          <tr>
            <th>Código</th>
            <th>Nombre</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="ciudad in ciudadesFiltradas" :key="ciudad.codigo_ciudad">
            <td>{{ ciudad.codigo_ciudad }}</td>
            <td>{{ ciudad.nombre }}</td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarCiudad(ciudad)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarCiudad(ciudad.codigo_ciudad)">Eliminar</button>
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

const ciudades = ref([]);
const ciudadesFiltradas = ref([]);
const terminoBusqueda = ref('');
const ciudadActual = ref({
  codigo_ciudad: null,
  nombre: ''
});
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);
const API_URL = 'http://localhost:5074/api/Facturacion';

const cargarCiudades = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/ciudades`);
    if (!response.ok) throw new Error('Error al cargar ciudades.');
    ciudades.value = await response.json();
    ciudadesFiltradas.value = [...ciudades.value]; // Inicializar ciudades filtradas
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const filtrarCiudades = () => {
  if (!terminoBusqueda.value) {
    ciudadesFiltradas.value = [...ciudades.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  ciudadesFiltradas.value = ciudades.value.filter(ciudad => 
    ciudad.nombre.toLowerCase().includes(termino) ||
    ciudad.codigo_ciudad.toString().includes(termino)
  );
};

const editarCiudad = (ciudad) => {
  esEdicion.value = true;
  ciudadActual.value = { ...ciudad };
};

const cancelarEdicion = () => {
  esEdicion.value = false;
  ciudadActual.value = { codigo_ciudad: null, nombre: '' };
};

const guardarCiudad = async () => {
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/ciudades/${ciudadActual.value.codigo_ciudad}`
      : `${API_URL}/ciudades`;

  // El DTO para crear solo necesita el nombre
  const body = esEdicion.value ? ciudadActual.value : { nombre: ciudadActual.value.nombre };

  try {
    const response = await fetch(url, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    if (!response.ok) throw new Error('La operación falló.');
    await cargarCiudades();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

const eliminarCiudad = async (id) => {
  if (!confirm(`¿Seguro que deseas eliminar la ciudad con código ${id}?`)) return;

  try {
    const response = await fetch(`${API_URL}/ciudades/${id}`, { method: 'DELETE' });
    if (!response.ok) throw new Error('No se pudo eliminar la ciudad.');
    await cargarCiudades();
  } catch (err) {
    error.value = err.message;
  }
};

onMounted(cargarCiudades);
</script>