import { createRouter, createWebHistory } from 'vue-router'

// Crea componentes de vista placeholder para cada ruta

import HomeView from '../views/HomeView.vue'
import AdminUsuariosView from '../views/AdminUsuariosView.vue'


import ClientesView from '../views/facturacion/ClientesView.vue';
import CiudadesView from '../views/facturacion/CiudadesView.vue';
import FacturaView from '../views/facturacion/FacturaView.vue';
import VentasPorCiudadView from '../views/facturacion/reportes/VentasPorCiudadView.vue';
import VentasClienteArticuloView from '../views/facturacion/reportes/VentasClienteArticuloView.vue';

import ArticulosView from '../views/inventarios/ArticulosView.vue';
import TiposMovimientoView from '../views/inventarios/TiposMovimientoView.vue';
import ComprobanteInventarioView from '../views/inventarios/ComprobanteInventarioView.vue';
import SaldosPorArticuloView from '../views/inventarios/reportes/SaldosPorArticuloView.vue';
import MovimientosCruzadosView from '../views/inventarios/reportes/MovimientosCruzadosView.vue';


import CobradoresView from '../views/cxc/CobradoresView.vue';
import FormasPagoView from '../views/cxc/FormasPagoView.vue';
import FacturasPorCobrarView from '../views/cxc/FacturasPorCobrarView.vue';
import EstadoCuentaView from '../views/cxc/reportes/EstadoCuentaView.vue';
import ValoresRecaudadosView from '../views/cxc/reportes/ValoresRecaudadosView.vue';

import TiposCuentaView from '../views/contabilidad/TiposCuentaView.vue';
import CuentasView from '../views/contabilidad/CuentasView.vue';
import ComprobanteContableView from '../views/contabilidad/ComprobanteContableView.vue';
import BalanceGeneralView from '../views/contabilidad/reportes/BalanceGeneralView.vue';
import EstadoResultadosView from '../views/contabilidad/reportes/EstadoResultadosView.vue';

import AuthCallbackView from '../views/AuthCallbackView.vue';

const router = createRouter({
    history: createWebHistory(import.meta.env.BASE_URL),
    routes: [
        { path: '/', name: 'home', component: HomeView },
        { path: '/auth/callback', name: 'auth-callback', component: AuthCallbackView },
        {
            path: '/facturacion/clientes',
            name: 'facturacion-clientes',
            component: ClientesView
        },
        {
            path: '/facturacion/ciudades',
            name: 'facturacion-ciudades',
            component: CiudadesView
        },
        {
            path: '/facturacion/factura',
            name: 'facturacion-factura',
            component: FacturaView
        },
        {
            path: '/facturacion/reporte-ventas-ciudad',
            name: 'reporte-ventas-ciudad',
            component: VentasPorCiudadView
        },
        {
            path: '/facturacion/reporte-cliente-articulo',
            name: 'reporte-cliente-articulo',
            component: VentasClienteArticuloView
        },
        // --- Rutas de Inventarios ---
        {
            path: '/inventarios/articulo',
            name: 'inventarios-articulo',
            component: ArticulosView
        },
        {
            path: '/inventarios/tipo-movimiento',
            name: 'inventarios-tipo-movimiento',
            component: TiposMovimientoView
        },
        {
            path: '/inventarios/comprobante', 
            name: 'inventarios-comprobante',
            component: ComprobanteInventarioView
        },
        {
            path: '/inventarios/reporte-saldos',
            name: 'reporte-saldos',
            component: SaldosPorArticuloView
        },
        {
            path: '/inventarios/reporte-movimientos',
            name: 'reporte-movimientos',
            component: MovimientosCruzadosView
        },
        // --- Rutas de Cuentas por Cobrar ---
        {
            path: '/cxc/cobrador',
            name: 'cxc-cobrador',
            component: CobradoresView
        },
        {
            path: '/cxc/forma-pago',
            name: 'cxc-forma-pago',
            component: FormasPagoView
        },
        {
            path: '/cxc/facturas',
            name: 'cxc-facturas',
            component: FacturasPorCobrarView
        },
        {
            path: '/cxc/reporte-estado-cuenta',
            name: 'reporte-estado-cuenta',
            component: EstadoCuentaView
        },
        {
            path: '/cxc/reporte-recaudado',
            name: 'reporte-recaudado',
            component: ValoresRecaudadosView
        },

        // --- Rutas de Contabilidad ---
        {
            path: '/contabilidad/tipo-cuenta',
            name: 'contabilidad-tipo-cuenta',
            component: TiposCuentaView
        },
        {
            path: '/contabilidad/cuenta',
            name: 'contabilidad-cuenta',
            component: CuentasView
        },
        {
            path: '/contabilidad/comprobante',
            name: 'contabilidad-comprobante',
            component: ComprobanteContableView
        },
        {
            path: '/contabilidad/reporte-balance',
            name: 'reporte-balance',
            component: BalanceGeneralView
        },
        {
            path: '/contabilidad/reporte-resultados',
            name: 'reporte-resultados',
            component: EstadoResultadosView
        },

        // Ruta de Administración
        { path: '/admin/usuarios', component: AdminUsuariosView },

        // ruta para páginas no encontradas
        { path: '/:pathMatch(.*)*', redirect: '/' }
    ]
})

// Guarda de navegación: protege las rutas
router.beforeEach((to, from, next) => {
    const publicPages = ['/auth/callback'];
    const authRequired = !publicPages.includes(to.path);
    const isAuthenticated = !!localStorage.getItem('authToken');

    // Si la ruta requiere autenticación y no hay token, redirige a login.html
    if (authRequired && !isAuthenticated && window.location.pathname !== '/login.html') {
        return window.location.href = '/login.html';
    } else {
        next(); // Permite el acceso
    }
});

export default router