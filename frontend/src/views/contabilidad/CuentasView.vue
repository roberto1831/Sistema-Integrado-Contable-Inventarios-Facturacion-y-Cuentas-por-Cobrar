<template>
  <div>
    <h2>Gestión de Cuentas Contables</h2>

    <div class="card mb-4">
      <div class="card-body">
        <h5 class="card-title">{{ esEdicion ? 'Editar Cuenta' : 'Nueva Cuenta' }}</h5>

        <div v-if="error" class="alert alert-danger">{{ error }}</div>

        <form @submit.prevent="guardarCuenta">
          <div class="row">
            <div class="col-md-4 mb-3">
              <label for="codigo" class="form-label">Código de Cuenta</label>
              <input type="text" class="form-control" id="codigo" v-model="cuentaActual.codigoCuenta" :disabled="esEdicion" required>
            </div>
            <div class="col-md-8 mb-3">
              <label for="nombre" class="form-label">Nombre de la Cuenta</label>
              <input type="text" class="form-control" id="nombre" v-model="cuentaActual.nombre" required>
            </div>

            <div class="col-md-12 mb-3">
              <label for="tipoCuenta" class="form-label">Tipo de Cuenta</label>
              <select id="tipoCuenta" class="form-select" v-model="cuentaActual.codigoTipo" required>
                <option disabled :value="null">-- Seleccione un tipo --</option>
                <option v-for="tipo in tiposDeCuenta" :key="tipo.codigoTipo" :value="tipo.codigoTipo">
                  {{ tipo.nombre }}
                </option>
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
        <h5 class="card-title">Plan de Cuentas</h5>
        <div class="row mb-3">
          <div class="col-md-6">
            <div class="input-group">
              <span class="input-group-text">
                <i class="bi bi-search"></i>
              </span>
              <input 
                type="text" 
                class="form-control" 
                placeholder="Buscar cuentas..." 
                v-model="terminoBusqueda"
                @input="filtrarCuentas"
              >
            </div>
          </div>
        </div>
        <div v-if="cargando" class="text-center">Cargando...</div>
        <table class="table table-hover">
          <thead>
          <tr>
            <th>Código</th>
            <th>Nombre de Cuenta</th>
            <th>Tipo de Cuenta</th>
            <th>Saldo</th>
            <th>Acciones</th>
          </tr>
          </thead>
          <tbody>
          <tr v-for="cuenta in cuentasFiltradas" :key="cuenta.codigoCuenta">
            <td>{{ cuenta.codigoCuenta }}</td>
            <td>{{ cuenta.nombre }}</td>
            <td>{{ cuenta.nombreTipoCuenta }}</td>
            <td>{{ cuenta.saldoActual.toFixed(2) }}</td>
            <td>
              <button class="btn btn-sm btn-warning me-2" @click="editarCuenta(cuenta)">Editar</button>
              <button class="btn btn-sm btn-danger" @click="eliminarCuenta(cuenta.codigoCuenta)">Eliminar</button>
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

const cuentas = ref([]);
const cuentasFiltradas = ref([]);
const tiposDeCuenta = ref([]);
const terminoBusqueda = ref('');

const estadoInicial = {
  codigoCuenta: '',
  nombre: '',
  codigoTipo: null
};
const cuentaActual = ref({ ...estadoInicial });
const esEdicion = ref(false);
const cargando = ref(false);
const error = ref(null);

const cargarDatosIniciales = async () => {
  cargando.value = true;
  error.value = null;
  try {
    const [resTipos, resCuentas] = await Promise.all([
      fetch(`${API_URL}/tipos-cuenta`),
      fetch(`${API_URL}/cuentas`)
    ]);
    if (!resTipos.ok || !resCuentas.ok) throw new Error('Error al cargar los datos.');
    tiposDeCuenta.value = await resTipos.json();
    cuentas.value = await resCuentas.json();
    cuentasFiltradas.value = [...cuentas.value]; // Inicializar lista filtrada
  } catch (err) {
    error.value = err.message;
  } finally {
    cargando.value = false;
  }
};

const filtrarCuentas = () => {
  if (!terminoBusqueda.value) {
    cuentasFiltradas.value = [...cuentas.value];
    return;
  }
  
  const termino = terminoBusqueda.value.toLowerCase();
  cuentasFiltradas.value = cuentas.value.filter(cuenta => 
    cuenta.codigoCuenta.toLowerCase().includes(termino) ||
    cuenta.nombre.toLowerCase().includes(termino) ||
    (cuenta.nombreTipoCuenta && cuenta.nombreTipoCuenta.toLowerCase().includes(termino)) ||
    cuenta.saldoActual.toString().includes(termino)
  );
};

const editarCuenta = (cuenta) => {
  esEdicion.value = true;
  cuentaActual.value = { ...cuenta };
};

const cancelarEdicion = () => {
  esEdicion.value = false;
  error.value = null;
  cuentaActual.value = { ...estadoInicial };
};

const guardarCuenta = async () => {
  if (!cuentaActual.value.codigoTipo) {
    error.value = 'Por favor, selecciona un tipo de cuenta.';
    return;
  }
  error.value = null;
  const metodo = esEdicion.value ? 'PUT' : 'POST';
  const url = esEdicion.value
      ? `${API_URL}/cuentas/${cuentaActual.value.codigoCuenta}`
      : `${API_URL}/cuentas`;

  const body = {
    CodigoCuenta: cuentaActual.value.codigoCuenta,
    Nombre: cuentaActual.value.nombre,
    CodigoTipo: cuentaActual.value.codigoTipo
  };

  try {
    const response = await fetch(url, {
      method: metodo,
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    if (!response.ok) {
      const errorData = await response.json();
      const errorMessage = errorData.errors ? Object.values(errorData.errors).flat().join(' ') : (errorData.title || errorData.message || 'La operación falló.');
      throw new Error(errorMessage);
    }
    await cargarDatosIniciales();
    cancelarEdicion();
  } catch (err) {
    error.value = err.message;
  }
};

const eliminarCuenta = async (codigo) => {
  if (!confirm(`¿Seguro que deseas eliminar la cuenta contable con código ${codigo}?`)) return;
  error.value = null;
  try {
    const response = await fetch(`${API_URL}/cuentas/${codigo}`, { method: 'DELETE' });
    if (!response.ok) {
      const errorData = await response.json();
      throw new Error(errorData.message || 'No se pudo eliminar la cuenta.');
    }
    await cargarDatosIniciales();
  } catch (err) {
    error.value = err.message;
  }
};

onMounted(cargarDatosIniciales);
</script>