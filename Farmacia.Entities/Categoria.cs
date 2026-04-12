using System;
using System.Collections.Generic;
using System.Text;

namespace Farmacia.Entities
{
    public class Categoria
    {
        public int ID {  get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string ImagenURL { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }
}
