<template>
  <div>
    <h2>Gestión de Clientes</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Cliente' : 'Nuevo Cliente' }}</h5>

        <div v-if="error" class="alert alert-danger">
          <strong>Error:</strong> {{ error }}
        </div>

        <form @submit.prevent="guardarCliente">
          <div class="row">
            <div class="col-md-4 mb-3">
              <label for="ruc" class="form-label">RUC / Cédula</label>
              <input type="text" class="form-control" id="ruc" v-model="clienteActual.ruc" :disabled="esEdicion" required>
            </div>
            <div class="col-md-8 mb-3">
              <label for="nombre" class="form-label">Nombre Completo</label>
              <input type="text" class="form-control" id="nombre" v-model="clienteActual.nombre" required>
            </div>

            <div class="col-md-12 mb-3">
              <label for="direccion" class="form-label">Dirección</label>
              <input type="text" class="form-control" id="direccion" v-model="clienteActual.direccion">
            </div>

            <div class="col-md-6 mb-3">
              <label for="telefono" class="form-label">Teléfono</label>
              <input type="tel" class="form-control" id="telefono" v-model="clienteActual.telefono">
            </div>
            <div class="col-md-6 mb-3">
              <label for="email" class="form-label">Email</label>
              <input type="email" class="form-control" id="email" v-model="clienteActual.email">
            </div>
          </div>
          <button type="submit" class="btn btn-primary">{{ esEdicion ? 'Actualizar' : 'Guardar' }}</button>
          <button type="button" class="btn btn-secondary ms-2" @click="cancelarEdicion">Cancelar</button>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h5 class="card-title">Listado de Clientes</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar clientes..." 
                v-model="terminoBusqueda"
                @input="filtrarClientes"
              >
            </div>
          </div>
        </div>
        <div v-if="cargando" class="text-center">Cargando...</div>
        <table class="table table-hover">
          <thead>
          <tr>
            <th>RUC</th>
            <th>Nombre</th>
            <th>Dirección</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="cliente in clientesFiltrados" :key="cliente.ruc">
            <td>{{ cliente.ruc }}</td>
            <td>{{ cliente.nombre }}</td>
            <td>{{ cliente.direccion }}</td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarCliente(cliente)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarCliente(cliente.ruc)">Eliminar</button>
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

const API_URL = 'http://localhost:5074/api/Facturacion';

// --- Estado Reactivo ---
const clientes = ref([]);
const clientesFiltrados = ref([]);
const terminoBusqueda = ref('');
const estadoInicial = {
  ruc: '',
  nombre: '',
  direccion: '',
  telefono: '',
  email: ''
};
const clienteActual = ref({ ...estadoInicial });
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);

// --- Métodos ---

// Cargar todos los clientes
const cargarClientes = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/clientes`);
    if (!response.ok) throw new Error('Error al cargar los clientes.');
    clientes.value = await response.json();
    clientesFiltrados.value = [...clientes.value]; // Inicializar lista filtrada
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

// Filtrar clientes
const filtrarClientes = () => {
  if (!terminoBusqueda.value) {
    clientesFiltrados.value = [...clientes.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  clientesFiltrados.value = clientes.value.filter(cliente => 
    cliente.ruc.toLowerCase().includes(termino) ||
    cliente.nombre.toLowerCase().includes(termino) ||
    (cliente.direccion && cliente.direccion.toLowerCase().includes(termino)) ||
    (cliente.telefono && cliente.telefono.includes(termino)) ||
    (cliente.email && cliente.email.toLowerCase().includes(termino))
  );
};

// Preparar el formulario para editar
const editarCliente = (cliente) => {
  esEdicion.value = true;
  clienteActual.value = { ...cliente };
};

// Limpiar el formulario y cancelar la edición
const cancelarEdicion = () => {
  esEdicion.value = false;
  error.value = null;
  clienteActual.value = { ...estadoInicial };
};

// Guardar cliente
const guardarCliente = async () => {
  error.value = null;

  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/clientes/${clienteActual.value.ruc}`
      : `${API_URL}/clientes`;

  const body = {
    Ruc: clienteActual.value.ruc,
    Nombre: clienteActual.value.nombre,
    Direccion: clienteActual.value.direccion,
    Telefono: clienteActual.value.telefono,
    Email: clienteActual.value.email
  };

  try {
    const response = await fetch(url, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });

    if (!response.ok) {
      const errorData = await response.json();
      if (errorData.errors) {
        const mensajesError = Object.values(errorData.errors).flat().join(' ');
        throw new Error(mensajesError);
      }
      throw new Error(errorData.title || 'La operación falló.');
    }

    await cargarClientes();
    cancelarEdicion();

  } catch (err) {
    error.value = err.message;
  }
};

// Eliminar un cliente
const eliminarCliente = async (ruc) => {
  if (!confirm(`¿Estás seguro de que deseas eliminar al cliente con RUC ${ruc}?`)) return;
  try {
    const response = await fetch(`${API_URL}/clientes/${ruc}`, { method: 'DELETE' });
    if (!response.ok) throw new Error('No se pudo eliminar el cliente.');
    await cargarClientes();
  } catch (err) {
    error.value = err.message;
  }
};

// Cargar datos al iniciar
onMounted(cargarClientes);
</script>