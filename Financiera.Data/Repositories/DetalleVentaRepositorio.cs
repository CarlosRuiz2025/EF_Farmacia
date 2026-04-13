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
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("EliminarDetalleVenta", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            int filasAfectadas = comando.ExecuteNonQuery();
            return filasAfectadas > 0;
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
            var exito = false;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ModificarDetalleVenta", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", entity.ID);
            comando.Parameters.AddWithValue("@VentaID", entity.VentaID);
            comando.Parameters.AddWithValue("@MedicamentoID", entity.MedicamentoID);
            comando.Parameters.AddWithValue("@Cantidad", entity.Cantidad);
            comando.Parameters.AddWithValue("@PrecioUnitario", entity.PrecioUnitario);
            conexion.Open();
            exito = comando.ExecuteNonQuery() > 0;
            return exito;
        }

        public DetalleVenta ObtenerPorId(int id)
        {
            DetalleVenta detalleVenta = null;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ObtenerDetalleVentaPorID", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            using var reader = comando.ExecuteReader();
            reader.Read();
            detalleVenta = ConvertirReaderEnObjeto(reader);
            return detalleVenta;
        }

        public int Registrar(DetalleVenta entity)
        {
            int nuevoID = -1;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("RegistrarDetalleVenta", conexion);
            comando.Parameters.AddWithValue("@VentaID", entity.VentaID);
            comando.Parameters.AddWithValue("@MedicamentoID", entity.MedicamentoID);
            comando.Parameters.AddWithValue("@Cantidad", entity.Cantidad);
            comando.Parameters.AddWithValue("@PrecioUnitario", entity.PrecioUnitario);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            nuevoID = Convert.ToInt32(comando.ExecuteScalar());
            return nuevoID;
        }

        #region . PRIVATE METHODS .

        private DetalleVenta ConvertirReaderEnObjeto(SqlDataReader reader)
        {
            return new DetalleVenta
            {
                ID = reader.GetInt32(0),
                VentaID = reader.GetInt32(1),
                MedicamentoID = reader.GetInt32(2),
                Cantidad = reader.GetInt32(3),
                PrecioUnitario = reader.GetDecimal(4),
            };
        }

        #endregion
    }
}
