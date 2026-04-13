using Farmacia.Data.Infraestructure;
using Farmacia.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Farmacia.Data.Repositories
{
    public class VentaRepositorio : IVenta
    {
        private readonly string cadenaConexion;
        public VentaRepositorio(IConfiguration config)
        {
            cadenaConexion = config["ConnectionStrings:DB"] ?? string.Empty;
        }
        public bool Eliminar(int id)
        {
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("EliminarVenta", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            int filasAfectadas = comando.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public List<Venta> Listar()
        {
            List<Venta> listado = new List<Venta>();
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ListarVentas", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                listado.Add(ConvertirReaderEnObjeto(reader));
            }
            return listado;
        }

        public bool Modificar(Venta entity)
        {
            var exito = false;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ModificarVenta", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Fecha", entity.Fecha);
            comando.Parameters.AddWithValue("@UsuarioID", entity.UsuarioID);
            comando.Parameters.AddWithValue("@Total", entity.Total);
            conexion.Open();
            exito = comando.ExecuteNonQuery() > 0;
            return exito;
        }

        public Venta ObtenerPorId(int id)
        {
            Venta venta = null;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ObtenerVentaPorID", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            using var reader = comando.ExecuteReader();
            reader.Read();
            venta = ConvertirReaderEnObjeto(reader);
            return venta;
        }

        public int Registrar(Venta entity)
        {
            int nuevoID = -1;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("RegistrarVenta", conexion);
            comando.Parameters.AddWithValue("@Fecha", entity.Fecha);
            comando.Parameters.AddWithValue("@UsuarioID", entity.UsuarioID);
            comando.Parameters.AddWithValue("@Total", entity.Total);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            nuevoID = Convert.ToInt32(comando.ExecuteScalar());
            return nuevoID;
        }

        #region . PRIVATE METHODS .

        private Venta ConvertirReaderEnObjeto(SqlDataReader reader)
        {
            return new Venta
            {
                ID = reader.GetInt32(0),
                Fecha = reader.GetDateTime(1),
                UsuarioID = reader.GetInt32(2),
                Total = reader.GetInt32(3),
                Estado = reader.GetString(4)
            };
        }

        #endregion
    }
}
