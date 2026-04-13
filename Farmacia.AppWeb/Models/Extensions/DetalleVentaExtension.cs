using Farmacia.Data.Infraestructure;
using Farmacia.Entities;

namespace Farmacia.AppWeb.Models.Extensions
{
    public static class DetalleVentaExtension
    {
        public static DetalleVentaVM ToViewModel(this DetalleVenta detalleVenta)
        {
            if (detalleVenta == null) return new DetalleVentaVM();

            return new DetalleVentaVM
            {
                ID = detalleVenta.ID,
                VentaID = detalleVenta.VentaID,
                MedicamentoID = detalleVenta.MedicamentoID,
                Cantidad = detalleVenta.Cantidad,
                PrecioUnitario = detalleVenta.PrecioUnitario
            };
        }

        public static DetalleVenta ToEntity(this DetalleVentaVM detalleVentaVM)
        {
            return new DetalleVenta
            {
                ID = detalleVentaVM.ID,
                VentaID = detalleVentaVM.VentaID,
                MedicamentoID = detalleVentaVM.MedicamentoID,
                Cantidad = detalleVentaVM.Cantidad,
                PrecioUnitario = detalleVentaVM.PrecioUnitario
            };
        }
    }
}
