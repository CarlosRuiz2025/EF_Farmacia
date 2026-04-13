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

        public List<Usuario> ListarUsuarios()
        {
            return usuarioDB.Listar();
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

        public Usuario ObtenerUsuarioPorID(int id)
        {
            return usuarioDB.ObtenerPorId((int)id);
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

        public Venta CrearVenta(Venta nuevoVenta)
        {
            int nuevoID = ventaDB.Registrar(nuevoVenta);
            return ventaDB.ObtenerPorId(nuevoID);
        }

        public DetalleVenta CrearDetalleVenta(DetalleVenta nuevoDetalleVenta)
        {
            int nuevoID = detalleVentaDB.Registrar(nuevoDetalleVenta);
            return detalleVentaDB.ObtenerPorId(nuevoID);
        }

        public bool ModificarMedicamento(Medicamento medicamentoModificado)
        {
            return medicamentoDB.Modificar(medicamentoModificado);
        }

        public bool ModificarVenta(Venta ventaModificado)
        {
            return ventaDB.Modificar(ventaModificado);
        }

        public bool ModificarDetalleVenta(DetalleVenta detalleVentaModificado)
        {
            return detalleVentaDB.Modificar(detalleVentaModificado);
        }

        public bool EliminarMedicamento(int id)
        {
            return medicamentoDB.Eliminar(id);
        }

        public bool EliminarVenta(int id)
        {
            return ventaDB.Eliminar(id);
        }

        public bool EliminarDetalleVenta(int id)
        {
            return detalleVentaDB.Eliminar(id);
        }
    }
}
