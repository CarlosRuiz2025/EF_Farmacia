using System;
using System.Collections.Generic;
using System.Text;

namespace Farmacia.Entities
{
    public class Usuario
    {
        public int ID {  get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Username {  get; set; }
        public string Contrasena { get; set; }
        public string Estado { get; set; }
    }
}
