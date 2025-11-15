namespace Backend.DTO.Comun
{
    public class BaseFilterDTO
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
        public string SearchTerm { get; set; }
        public bool? Estado { get; set; }
    }

    public class ArticuloFilterDTO : BaseFilterDTO
    {
        public decimal? PrecioMin { get; set; }
        public decimal? PrecioMax { get; set; }
        public decimal? SaldoMin { get; set; }
        public decimal? SaldoMax { get; set; }
        public DateTime? FechaCreacionDesde { get; set; }
        public DateTime? FechaCreacionHasta { get; set; }
    }

    public class ComprobanteInventarioFilterDTO : BaseFilterDTO
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public int? TipoMovimiento { get; set; }
        public decimal? TotalMin { get; set; }
        public decimal? TotalMax { get; set; }
    }

    public class FacturaFilterDTO : BaseFilterDTO
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string RucCliente { get; set; }
        public int? CodigoCiudad { get; set; }
        public decimal? TotalMin { get; set; }
        public decimal? TotalMax { get; set; }
    }

    public class CuentasPorCobrarFilterDTO : BaseFilterDTO
    {
        public DateTime? FechaFacturaDesde { get; set; }
        public DateTime? FechaFacturaHasta { get; set; }
        public string RucCliente { get; set; }
        public string EstadoCuenta { get; set; }
        public decimal? SaldoMin { get; set; }
        public decimal? SaldoMax { get; set; }
    }

    public class ComprobanteContableFilterDTO : BaseFilterDTO
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public string Origen { get; set; }
        public int? NumeroDocumentoOrigen { get; set; }
        public bool? Cuadrado { get; set; }
        public decimal? TotalMin { get; set; }
        public decimal? TotalMax { get; set; }
    }
}
