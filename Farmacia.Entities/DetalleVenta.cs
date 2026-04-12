using System;
using System.Collections.Generic;
using System.Text;

namespace Farmacia.Entities
{
    public class DetalleVenta
    {
        public int ID { get; set; }
        public int VentaID { get; set; }
        public int MedicamentoID { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public string Estado { get; set; }

        public DetalleVenta()
        {
            Estado = "A";
        }
    }
}
