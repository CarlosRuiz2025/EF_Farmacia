namespace Farmacia.Entities
{
    public class Medicamento
    {
        public int ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int CategoriaID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string ImagenURL { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }
}
