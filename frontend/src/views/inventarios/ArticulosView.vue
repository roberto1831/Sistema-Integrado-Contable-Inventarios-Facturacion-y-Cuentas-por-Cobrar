<template>
  <div>
    <h2>Gestión de Artículos</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Artículo' : 'Nuevo Artículo' }}</h5>
        <form @submit.prevent="guardarArticulo">
          <div class="row">
            <div class="col-md-8 mb-3">
              <label for="nombre" class="form-label">Nombre del Artículo</label>
              <input type="text" class="form-control" id="nombre" v-model="articuloActual.nombre" required>
            </div>
            <div class="col-md-4 mb-3">
              <label for="precio" class="form-label">Precio</label>
              <input type="number" class="form-control" id="precio" v-model.number="articuloActual.precio" step="0.01" required>
            </div>
          </div>
          <input type="hidden" v-model="articuloActual.codigoArticulo">
          <button type="submit" class="btn btn-primary">{{ esEdicion ? 'Actualizar' : 'Guardar' }}</button>
          <button type="button" class="btn btn-secondary ms-2" @click="cancelarEdicion">Cancelar</button>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h5 class="card-title">Listado de Artículos</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar artículos..." 
                v-model="terminoBusqueda"
                @input="filtrarArticulos"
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
            <th>Precio</th>
            <th>Saldo Actual</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="articulo in articulosFiltrados" :key="articulo.codigoArticulo">
            <td>{{ articulo.codigoArticulo }}</td>
            <td>{{ articulo.nombre }}</td>
            <td>{{ articulo.precio.toFixed(2) }}</td>
            <td>{{ articulo.saldoActual }}</td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarArticulo(articulo)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarArticulo(articulo.codigoArticulo)">Eliminar</button>
            </td>
          </tr>
          </tbody>
        </table>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue';

const articulos = ref([]);
const articulosFiltrados = ref([]);
const terminoBusqueda = ref('');
const articuloActual = ref({
  codigoArticulo: null,
  nombre: '',
  precio: 0
});
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);
const API_URL = 'http://localhost:5074/api/Inventarios';

const cargarArticulos = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/articulos`);
    if (!response.ok) throw new Error('Error al cargar artículos.');
    articulos.value = await response.json();
    articulosFiltrados.value = [...articulos.value]; // Inicializar los artículos filtrados
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const filtrarArticulos = () => {
  if (!terminoBusqueda.value) {
    articulosFiltrados.value = [...articulos.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  articulosFiltrados.value = articulos.value.filter(articulo => 
    articulo.nombre.toLowerCase().includes(termino) ||
    articulo.codigoArticulo.toString().includes(termino) ||
    articulo.precio.toString().includes(termino) ||
    articulo.saldoActual.toString().includes(termino)
  );
};

const editarArticulo = (articulo) => {
  esEdicion.value = true;
  articuloActual.value = { ...articulo };
};

const cancelarEdicion = () => {
  esEdicion.value = false;
  articuloActual.value = { codigoArticulo: null, nombre: '', precio: 0 };
};

const guardarArticulo = async () => {
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/articulos/${articuloActual.value.codigoArticulo}`
      : `${API_URL}/articulos`;

  const body = {
    codigoArticulo: articuloActual.value.codigoArticulo,
    nombre: articuloActual.value.nombre,
    precio: articuloActual.value.precio
  };

  try {
    const response = await fetch(url, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    if (!response.ok) throw new Error('La operación falló.');
    await cargarArticulos();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

const eliminarArticulo = async (id) => {
  if (!confirm(`¿Seguro que deseas eliminar el artículo con código ${id}?`)) return;

  try {
    const response = await fetch(`${API_URL}/articulos/${id}`, { method: 'DELETE' });
    if (!response.ok) throw new Error('No se pudo eliminar el artículo.');
    await cargarArticulos();
  } catch (err) {
    error.value = err.message;
  }
};

onMounted(cargarArticulos);
</script>