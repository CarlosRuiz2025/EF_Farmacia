namespace Farmacia.AppWeb.Models
{
    public class VentaVM
    {
        public int ID { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public int UsuarioID { get; set; }
        public decimal Total { get; set; }
    }
}
