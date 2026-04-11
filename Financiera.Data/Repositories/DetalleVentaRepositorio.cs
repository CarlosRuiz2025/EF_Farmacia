using Farmacia.Data.Infraestructure;
using Farmacia.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Farmacia.Data.Repositories
{
    public class DetalleVentaRepositorio : IDetalleVenta
    {
        private readonly string cadenaConexion;
        public DetalleVentaRepositorio(IConfiguration config)
        {
            cadenaConexion = config["ConnectionStrings:DB"] ?? string.Empty;
        }
        public bool Eliminar(int id)
        {
            throw new NotImplementedException();
        }

        public List<DetalleVenta> Listar()
        {
            List<DetalleVenta> listado = new List<DetalleVenta>();
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ListarDetallesVentas", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                listado.Add(ConvertirReaderEnObjeto(reader));
            }
            return listado;
        }

        public bool Modificar(DetalleVenta entity)
        {
            throw new NotImplementedException();
        }

        public DetalleVenta ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }

        public int Registrar(DetalleVenta entity)
        {
            throw new NotImplementedException();
        }

        #region . PRIVATE METHODS .

        private DetalleVenta ConvertirReaderEnObjeto(SqlDataReader reader)
        {
            return new DetalleVenta
            {
                ID = reader.GetInt32(0),
            };
        }

        #endregion
    }
}
