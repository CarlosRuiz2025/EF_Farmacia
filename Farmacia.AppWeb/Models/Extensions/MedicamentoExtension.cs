using Farmacia.Data.Infraestructure;
using Farmacia.Entities;

namespace Farmacia.AppWeb.Models.Extensions
{
    public static class MedicamentoExtension
    {
        public static MedicamentoVM ToViewModel(this Medicamento medicamento)
        {
            if (medicamento == null) return new MedicamentoVM();

            return new MedicamentoVM
            {
                ID = medicamento.ID,
                Nombre = medicamento.Nombre,
                CategoriaID = medicamento.CategoriaID,
                Descripcion = medicamento.Descripcion,
                Precio = medicamento.Precio,
                Stock = medicamento.Stock,
                ImagenRuta = medicamento.ImagenURL                
            };
        }

        public static Medicamento ToEntity(this MedicamentoVM medicamentoVM)
        {
            return new Medicamento
            {
                ID = medicamentoVM.ID,
                Nombre = medicamentoVM.Nombre,
                CategoriaID = medicamentoVM.CategoriaID,
                Descripcion = medicamentoVM.Descripcion,
                Precio = medicamentoVM.Precio,
                Stock = medicamentoVM.Stock,

            };
        }
    }
}
