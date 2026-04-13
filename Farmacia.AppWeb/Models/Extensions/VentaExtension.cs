using Farmacia.Data.Infraestructure;
using Farmacia.Entities;

namespace Farmacia.AppWeb.Models.Extensions
{
    public static class VentaExtension
    {
        public static VentaVM ToViewModel(this Venta venta)
        {
            if (venta == null) return new VentaVM();

            return new VentaVM
            {
                ID = venta.ID,
                Fecha = venta.Fecha,
                UsuarioID = venta.UsuarioID,
                Total = venta.Total
            };
        }

        public static Venta ToEntity(this VentaVM ventaVM)
        {
            return new Venta
            {
                ID = ventaVM.ID,
                Fecha = ventaVM.Fecha,
                UsuarioID = ventaVM.UsuarioID,
                Total = ventaVM.Total
            };
        }
    }
}
