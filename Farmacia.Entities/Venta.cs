using System;
using System.Collections.Generic;
using System.Text;

namespace Farmacia.Entities
{
    public class Venta
    {
        public int ID { get; set; }
        public DateTime Fecha { get; set; }      
        public int UsuarioID { get; set; }
        public decimal Total {  get; set; }
        public string Estado { get; set; }

        public Venta()
        {
            Fecha = DateTime.Now;
            Estado = "A";
        }
    }
}
