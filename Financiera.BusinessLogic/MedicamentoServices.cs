using Farmacia.Data.Infraestructure;
using Farmacia.Entities;

namespace Farmacia.BusinessLogic
{
    public class MedicamentoServices
    {
        private readonly IMedicamento medicamentoDB;
        private readonly ICategoria categoriaDB;
        private readonly IVenta ventaDB;
        private readonly IDetalleVenta detalleVentaDB;
        private readonly IUsuario usuarioDB;

        public MedicamentoServices(IMedicamento medicamento, ICategoria categoria, IVenta venta, IDetalleVenta detalleVenta, IUsuario usuario)
        {
            medicamentoDB = medicamento;
            categoriaDB = categoria;
            ventaDB = venta;
            detalleVentaDB = detalleVenta;
            usuarioDB = usuario;
        }

        public Usuario ValidarUsuario(string username, string contrasena)
        {
            return usuarioDB.Validar(username, contrasena);
        }

        public List<Medicamento> ListarMedicamentos()
        {
            return medicamentoDB.Listar();
        }

        public List<Categoria> ListarCategorias()
        {
            return categoriaDB.Listar();
        }

        public List<Venta> ListarVentas()
        {
            return ventaDB.Listar();
        }

        public List<DetalleVenta> ListarDetallesVentas()
        {
            return detalleVentaDB.Listar();
        }

        public Medicamento ObtenerMedicamentoPorID(int id)
        {
            return medicamentoDB.ObtenerPorId((int)id);
        }

        public Venta ObtenerVentaPorID(int id)
        {
            return ventaDB.ObtenerPorId((int)id);
        }

        public DetalleVenta ObtenerDetalleVentaPorID(int id)
        {
            return detalleVentaDB.ObtenerPorId((int)id);
        }

        public Medicamento CrearMedicamento(Medicamento nuevoMedicamento)
        {
            int nuevoID = medicamentoDB.Registrar(nuevoMedicamento);
            return medicamentoDB.ObtenerPorId(nuevoID);
        }

        public bool ModificarMedicamento(Medicamento medicamentoModificado)
        {
            return medicamentoDB.Modificar(medicamentoModificado);
        }

        public bool EliminarMedicamento(int id)
        {
            return medicamentoDB.Eliminar(id);
        }
    }
}
