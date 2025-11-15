<template>
  <div>
    <h2>Administración de Usuarios</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Usuario' : 'Nuevo Usuario' }}</h5>
        
        <!-- Mensaje de error centralizado -->
        <div v-if="error" class="alert alert-danger">{{ error }}</div>

        <form @submit.prevent="guardarUsuario">
          <div class="row">
            <div class="col-md-6 mb-3">
              <label for="nombreUsuario" class="form-label">Nombre de Usuario</label>
              <input type="text" class="form-control" id="nombreUsuario" v-model="usuarioActual.nombreUsuario" :disabled="esEdicion" required>
            </div>
            <div class="col-md-6 mb-3">
              <label for="nombreCompleto" class="form-label">Nombre Completo</label>
              <input type="text" class="form-control" id="nombreCompleto" v-model="usuarioActual.nombreCompleto" required>
            </div>
            <div class="col-md-6 mb-3">
              <label for="contrasena" class="form-label">Contraseña</label>
              <input type="password" class="form-control" id="contrasena" v-model="usuarioActual.contrasena" :placeholder="esEdicion ? 'Dejar en blanco para no cambiar' : ''" :required="!esEdicion" autocomplete="new-password">
              <div class="form-text">La contraseña se almacenará de forma segura (hash).</div>
            </div>
            <div v-if="esEdicion" class="col-md-6 mb-3">
              <label for="estado" class="form-label">Estado</label>
              <select id="estado" class="form-select" v-model="usuarioActual.estado">
                <option :value="true">Activo</option>
                <option :value="false">Inactivo</option>
              </select>
            </div>
          </div>
          <button type="submit" class="btn btn-primary">{{ esEdicion ? 'Actualizar' : 'Guardar' }}</button>
          <button type="button" class="btn btn-secondary ms-2" @click="cancelarEdicion">Cancelar</button>
        </form>
      </div>
    </div>

    <div class="card">
      <div class="card-body">
        <h5 class="card-title">Listado de Usuarios</h5>
        <div v-if="cargando" class="text-center">Cargando...</div>
        <table class="table table-hover">
          <thead>
          <tr>
            <th>ID</th>
            <th>Nombre de Usuario</th>
            <th>Nombre Completo</th>
            <th>Estado</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="usuario in usuarios" :key="usuario.idUsuario">
            <td>{{ usuario.idUsuario }}</td>
            <td>{{ usuario.nombreUsuario }}</td>
            <td>{{ usuario.nombreCompleto }}</td>
            <td>
                <span class="badge" :class="usuario.estado ? 'bg-success' : 'bg-danger'">
                  {{ usuario.estado ? 'Activo' : 'Inactivo' }}
                </span>
            </td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarUsuario(usuario)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarUsuario(usuario.idUsuario)">Eliminar</button>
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
const API_URL = 'http://localhost:5074/api/Usuarios';

const usuarios = ref([]);
// CORREGIDO: Nombres de propiedades consistentes (camelCase)
const estadoInicial = {
  idUsuario: null,
  nombreUsuario: '',
  nombreCompleto: '',
  contrasena: null,
  estado: true
};

const usuarioActual = ref({ ...estadoInicial});
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);

// Cargar todos los usuarios
const cargarUsuarios = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const token = localStorage.getItem('authToken');
    if (!token) {
      throw new Error('No estás autenticado.');
    }
    //const response = await fetch(API_URL);
    const response = await fetch(API_URL, {
      headers: {
        'Authorization': `Bearer ${token}`
      }
    });
    if (!response.ok) {
      if (response.status === 401) {
        // Si el token expiró o es inválido, redirigir al login
        window.location.href = '/login.html';
        return;
      }
      throw new Error('Error al cargar los usuarios.');
    }
    //if (!response.ok) throw new Error('Error al cargar los usuarios.');
    usuarios.value = await response.json();
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

// Preparar formulario para edición
const editarUsuario = (usuario) => {
  esEdicion.value = true;
  // Clonamos y omitimos la contraseña para la edición
  usuarioActual.value = { ...usuario, contrasena: '' };
};

// Limpiar formulario
const cancelarEdicion = () => {
  esEdicion.value = false;
  usuarioActual.value = { ...estadoInicial };
  error.value = null; // Limpiar errores al cancelar
};

// Guardar (Crear o Actualizar)
const guardarUsuario = async () => {
  error.value = null; // Limpiar error antes de intentar guardar
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  
  // La URL ahora se construye correctamente para PUT y POST
  const url = esEdicion.value
      ? `${API_URL}/${usuarioActual.value.idUsuario}` // Ruta para PUT: /api/Usuarios/{id}
      : API_URL;                                    // Ruta para POST: /api/Usuarios

  // No enviar la contraseña si está vacía en modo edición
  const body = { ...usuarioActual.value };
  if (esEdicion.value && !body.contrasena) {
    delete body.contrasena;
  }
  // No es necesario enviar el id en el cuerpo para la actualización
  if (esEdicion.value) {
    delete body.idUsuario;
  }

  try {
    const token = localStorage.getItem('authToken'); // Obtener el token guardado
    if (!token) {
        throw new Error('No estás autenticado.');
    }
    const response = await fetch(url, {
      method: metodo,
      headers: { 
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify(body)
    });

    // Si la respuesta no es OK, intentamos leer el error
    if (!response.ok) {
      if (response.status === 401) {
            // Si el token expiró o es inválido, redirigir al login
            window.location.href = '/login.html';
            return;
        }
      // Si la respuesta es 404, el cuerpo puede estar vacío
      if (response.status === 404) {
          throw new Error(`No se encontró el recurso en la URL: ${url}`);
      }
      const errorData = await response.json().catch(() => {
          // Si falla el .json(), usamos el texto de estado
          throw new Error(`Error ${response.status}: ${response.statusText}`);
      });
      
      // Si el backend envía un objeto de error con detalles
      if (errorData && errorData.errors) {
        const mensajesError = Object.values(errorData.errors).flat().join(' ');
        throw new Error(mensajesError);
      }
      
      // Si hay un mensaje o título general
      throw new Error(errorData.title || errorData.message || 'La operación falló.');
    }

    // Si la respuesta es 204 (No Content) para PUT, no hay cuerpo JSON
    if (response.status !== 204) {
        await response.json(); // Solo intentamos parsear si hay contenido
    }

    await cargarUsuarios();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

const eliminarUsuario = async (id) => {
    if (!confirm(`¿Seguro que deseas eliminar al usuario con ID ${id}?`)) return;
    error.value = null;
    try {
        const token = localStorage.getItem('authToken');
        const response = await fetch(`${API_URL}/${id}`, { 
          method: 'DELETE',
          headers: {
                'Authorization': `Bearer ${token}`
            }
        });
        if (!response.ok) {
            throw new Error('No se pudo eliminar el usuario.');
        }
        await cargarUsuarios();
    } catch (err) {
        error.value = err.message;
    }
};

// Cargar datos al iniciar el componente
onMounted(cargarUsuarios);
</script>