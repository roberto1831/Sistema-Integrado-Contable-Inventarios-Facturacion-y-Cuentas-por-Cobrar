<template>
  <nav class="navbar navbar-expand-lg navbar-dark bg-dark sticky-top">
    <div class="container-fluid">
      <a class="navbar-brand" href="#">
        <svg xmlns="http://www.w3.org/2000/svg" width="30" height="24" fill="currentColor" class="bi bi-robot" viewBox="0 0 16 16">
          <path d="M6 12.5a.5.5 0 0 1 .5-.5h3a.5.5 0 0 1 0 1h-3a.5.5 0 0 1-.5-.5M3 8.062C3 6.76 4.235 5.765 5.53 5.886a26.6 26.6 0 0 0 4.94 0C11.765 5.765 13 6.76 13 8.062v1.157a.93.93 0 0 1-.765.935c-.845.147-2.34.346-4.235.346s-3.39-.2-4.235-.346A.93.93 0 0 1 3 9.219z"/>
          <path d="M4 1.754a.5.5 0 0 1 .5-.5h7a.5.5 0 0 1 .5.5v1.292A1.5 1.5 0 0 1 11.5 4.5h-7A1.5 1.5 0 0 1 3 3.046zM12 1a2 2 0 0 0-2-2H6a2 2 0 0 0-2 2v1.5a2.5 2.5 0 0 0 2.5 2.5h7A2.5 2.5 0 0 0 14 3.5V1z"/>
        </svg>
      </a>
      <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#mainNavbar">
        <span class="navbar-toggler-icon"></span>
      </button>

      <div class="collapse navbar-collapse" id="mainNavbar">
        <ul class="navbar-nav me-auto mb-2 mb-lg-0">

          <li class="nav-item dropdown">
            <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown">Inventarios</a>
            <ul class="dropdown-menu">
              <li><router-link class="dropdown-item" to="/inventarios/articulo">Artículo</router-link></li>
              <li><router-link class="dropdown-item" to="/inventarios/tipo-movimiento">Tipo de Movimiento</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/inventarios/comprobante">Comprobante de Inventario</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/inventarios/reporte-saldos">Reporte Saldo por Artículo</router-link></li>
              <li><router-link class="dropdown-item" to="/inventarios/reporte-movimientos">Reporte por Tipo de Movimiento</router-link></li>
            </ul>
          </li>

          <li class="nav-item dropdown">
            <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown">Facturación</a>
            <ul class="dropdown-menu">
              <li><router-link class="dropdown-item" to="/facturacion/clientes">Cliente</router-link></li>
              <li><router-link class="dropdown-item" to="/facturacion/ciudades">Ciudad de Entrega</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/facturacion/factura">Factura</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/facturacion/reporte-ventas-ciudad">Reporte Ventas por Ciudad</router-link></li>
              <li><router-link class="dropdown-item" to="/facturacion/reporte-cliente-articulo">Reporte por Cliente y Artículo</router-link></li>
            </ul>
          </li>

          <li class="nav-item dropdown">
            <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown">Cuentas por Cobrar</a>
            <ul class="dropdown-menu">
              <li><router-link class="dropdown-item" to="/cxc/cobrador">Cobrador</router-link></li>
              <li><router-link class="dropdown-item" to="/cxc/forma-pago">Forma de Pago</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/cxc/facturas">Facturas</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/cxc/reporte-estado-cuenta">Reporte Estado de Cuentas</router-link></li>
              <li><router-link class="dropdown-item" to="/cxc/reporte-recaudado">Reporte Valores Recaudados</router-link></li>
            </ul>
          </li>

          <li class="nav-item dropdown">
            <a class="nav-link dropdown-toggle" href="#" role="button" data-bs-toggle="dropdown">Contabilidad</a>
            <ul class="dropdown-menu">
              <li><router-link class="dropdown-item" to="/contabilidad/tipo-cuenta">Tipo de Cuenta</router-link></li>
              <li><router-link class="dropdown-item" to="/contabilidad/cuenta">Cuenta</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/contabilidad/comprobante">Comprobante</router-link></li>
              <li><hr class="dropdown-divider"></li>
              <li><router-link class="dropdown-item" to="/contabilidad/reporte-balance">Reporte Balance General</router-link></li>
              <li><router-link class="dropdown-item" to="/contabilidad/reporte-resultados">Reporte Estado de Resultados</router-link></li>
            </ul>
          </li>
        </ul>

        <ul class="navbar-nav ms-auto">
          <li class="nav-item">
            <router-link class="nav-link" to="/admin/usuarios">Administrar Usuarios</router-link>
          </li>
          <li class="nav-item">
            <a class="nav-link" href="#" @click="logout">Salir</a>
          </li>
        </ul>
      </div>
    </div>
  </nav>
</template>

<script setup>
import { useRouter } from 'vue-router';

const router = useRouter();

const logout = () => {
  localStorage.removeItem('authToken');
  window.location.href = '/login.html'; // Redirige a la página de login
};
</script>

<style scoped>
/* Estilos para que los dropdowns se vean bien */
.dropdown-menu {
  background-color: #343a40;
}
.dropdown-item {
  color: #f8f9fa;
}
.dropdown-item:hover {
  background-color: #495057;
}
</style>