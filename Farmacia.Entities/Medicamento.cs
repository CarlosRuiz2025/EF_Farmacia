using System;
using System.Collections.Generic;
using System.Text;

namespace Farmacia.Entities
{
    public class Medicamento
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public int CategoriaID { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string ImagenURL { get; set; }
        public string Estado { get; set; }
    }
}
