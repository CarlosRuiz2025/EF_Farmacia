namespace Farmacia.AppWeb.Models
{
    public class MedicamentoVM
    {
        public int ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int CategoriaID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? ImagenRuta {  get; set; }
        public IFormFile? ImagenURL { get; set; }
    }
}
