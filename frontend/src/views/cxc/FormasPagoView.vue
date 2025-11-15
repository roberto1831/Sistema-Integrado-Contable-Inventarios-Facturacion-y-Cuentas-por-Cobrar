<template>
  <div>
    <h2>Gestión de Formas de Pago</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Forma de Pago' : 'Nueva Forma de Pago' }}</h5>

        <div v-if="error" class="alert alert-danger">{{ error }}</div>

        <form @submit.prevent="guardarFormaPago">
          <div class="row align-items-end">
            <div class="col-md-7">
              <label for="nombre" class="form-label">Nombre de la Forma de Pago</label>
              <input type="text" class="form-control" id="nombre" v-model="formaPagoActual.nombre" required>
            </div>

            <div class="col-md-2 d-flex align-items-center">
              <div class="form-check">
                <input class="form-check-input" type="checkbox" id="requiereReferencia" v-model="formaPagoActual.requiereReferencia">
                <label class="form-check-label" for="requiereReferencia">
                  ¿Requiere Referencia?
                </label>
              </div>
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
        <h5 class="card-title">Listado de Formas de Pago</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar formas de pago..." 
                v-model="terminoBusqueda"
                @input="filtrarFormasPago"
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
            <th>Requiere Referencia</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="forma in formasDePagoFiltradas" :key="forma.codigoForma">
            <td>{{ forma.codigoForma }}</td>
            <td>{{ forma.nombre }}</td>
            <td>
                <span :class="['badge', forma.requiereReferencia ? 'bg-info' : 'bg-secondary']">
                  {{ forma.requiereReferencia ? 'Sí' : 'No' }}
                </span>
            </td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarFormaPago(forma)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarFormaPago(forma.codigoForma)">Eliminar</button>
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

const formasDePago = ref([]);
const formasDePagoFiltradas = ref([]);
const terminoBusqueda = ref('');
const estadoInicial = {
  codigoForma: null,
  nombre: '',
  requiereReferencia: false
};
const formaPagoActual = ref({ ...estadoInicial });
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);

const cargarFormasDePago = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/formas-pago`);
    if (!response.ok) throw new Error('Error al cargar las formas de pago.');
    formasDePago.value = await response.json();
    formasDePagoFiltradas.value = [...formasDePago.value]; // Inicializar lista filtrada
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const filtrarFormasPago = () => {
  if (!terminoBusqueda.value) {
    formasDePagoFiltradas.value = [...formasDePago.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  formasDePagoFiltradas.value = formasDePago.value.filter(forma => 
    forma.codigoForma.toString().includes(termino) ||
    forma.nombre.toLowerCase().includes(termino) ||
    (forma.requiereReferencia ? 'sí' : 'no').includes(termino)
  );
};

const editarFormaPago = (forma) => {
  esEdicion.value = true;
  formaPagoActual.value = { ...forma };
};

const cancelarEdicion = () => {
  esEdicion.value = false;
  error.value = null;
  formaPagoActual.value = { ...estadoInicial };
};

const guardarFormaPago = async () => {
  error.value = null;
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/formas-pago/${formaPagoActual.value.codigoForma}`
      : `${API_URL}/formas-pago`;

  const body = {
    Nombre: formaPagoActual.value.nombre,
    RequiereReferencia: formaPagoActual.value.requiereReferencia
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

    await cargarFormasDePago();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

const eliminarFormaPago = async (id) => {
  if (!confirm(`¿Seguro que deseas eliminar la forma de pago con código ${id}?`)) return;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/formas-pago/${id}`, { method: 'DELETE' });
    if (!response.ok) {
      const errorData = await response.json();
      throw new Error(errorData.message || 'No se pudo eliminar.');
    }
    await cargarFormasDePago();
  } catch (err) {
    error.value = err.message;
  }
};

onMounted(cargarFormasDePago);
</script>