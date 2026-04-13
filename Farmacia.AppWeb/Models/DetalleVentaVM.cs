namespace Farmacia.AppWeb.Models
{
    public class DetalleVentaVM
    {
        public int ID { get; set; }
        public string Venta { get; set; } = string.Empty;
        public int VentaID { get; set; }
        public string Medicamento { get; set; } = string.Empty;
        public int MedicamentoID { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
