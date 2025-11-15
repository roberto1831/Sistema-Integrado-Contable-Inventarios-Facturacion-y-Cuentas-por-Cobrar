namespace Backend.DTO.Comun
{
    public class ReporteInventarioDTO
    {
        public int CodigoArticulo { get; set; }
        public string NombreArticulo { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal SaldoActual { get; set; }
        public decimal ValorInventario { get; set; }
        public string Estado { get; set; }
        public DateTime FechaUltimoMovimiento { get; set; }
    }

    public class ReporteVentasDTO
    {
        public int NumeroFactura { get; set; }
        public DateTime FechaFactura { get; set; }
        public string RucCliente { get; set; }
        public string NombreCliente { get; set; }
        public string CiudadEntrega { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
    }

    public class ReporteCuentasPorCobrarDTO
    {
        public int IdCuenta { get; set; }
        public int NumeroFactura { get; set; }
        public DateTime FechaFactura { get; set; }
        public string RucCliente { get; set; }
        public string NombreCliente { get; set; }
        public decimal ValorFactura { get; set; }
        public decimal SaldoPendiente { get; set; }
        public decimal TotalPagado { get; set; }
        public int DiasVencimiento { get; set; }
        public string EstadoCuenta { get; set; }
    }

    public class ReporteBalanceDTO
    {
        public string CodigoCuenta { get; set; }
        public string NombreCuenta { get; set; }
        public string TipoCuenta { get; set; }
        public char Naturaleza { get; set; }
        public int Nivel { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal MovimientoDebe { get; set; }
        public decimal MovimientoHaber { get; set; }
        public decimal SaldoActual { get; set; }
    }

    public class ReporteEstadoResultadosDTO
    {
        public string CodigoCuenta { get; set; }
        public string NombreCuenta { get; set; }
        public string TipoCuenta { get; set; }
        public decimal Saldo { get; set; }
        public decimal PorcentajeVentas { get; set; }
    }

    public class ReporteRequestDTO
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }

    public class CuentaBalanceDTO
    {
        /*
        public string CodigoCuenta { get; set; }
        public string Nombre { get; set; }
        public int Nivel { get; set; }
        public decimal Saldo { get; set; }
        public List<CuentaBalanceDTO> SubCuentas { get; set; }

        public CuentaBalanceDTO()
        {
            SubCuentas = new List<CuentaBalanceDTO>();
        }
        */
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Saldo { get; set; }
        public int Nivel { get; set; }
        public List<CuentaBalanceDTO> SubCuentas { get; set; } = new List<CuentaBalanceDTO>();
    }

    public class BalanceGeneralDTO
    {
        /*
        public List<CuentaBalanceDTO> Activos { get; set; }
        public List<CuentaBalanceDTO> Pasivos { get; set; }
        public List<CuentaBalanceDTO> Patrimonio { get; set; }
        public decimal TotalActivo { get; set; }
        public decimal TotalPasivoYPatrimonio { get; set; }
        public bool Cuadrado { get; set; }
        */

        public List<CuentaBalanceDTO> Activos { get; set; } = new List<CuentaBalanceDTO>();
        public List<CuentaBalanceDTO> Pasivos { get; set; } = new List<CuentaBalanceDTO>();
        public List<CuentaBalanceDTO> Patrimonio { get; set; } = new List<CuentaBalanceDTO>();
        public decimal TotalActivos { get; set; }
        public decimal TotalPasivos { get; set; }
        public decimal TotalPatrimonio { get; set; }
        public decimal TotalPasivoYPatrimonio => TotalPasivos + TotalPatrimonio;
        public bool Cuadrado => TotalActivos == TotalPasivoYPatrimonio;
    }

    public class EstadoResultadosDTO
    {
        public EstadoResultadosDTO()
        {
            Ingresos = new List<CuentaBalanceDTO>();
            Egresos = new List<CuentaBalanceDTO>();
        }

        public List<CuentaBalanceDTO> Ingresos { get; set; }
        public List<CuentaBalanceDTO> Egresos { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal TotalEgresos { get; set; }
        public decimal UtilidadOPerdida { get; set; }
    }
}
