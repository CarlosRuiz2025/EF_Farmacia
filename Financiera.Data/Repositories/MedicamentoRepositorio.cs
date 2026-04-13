using Farmacia.Data.Infraestructure;
using Farmacia.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Farmacia.Data.Repositories
{
    public class MedicamentoRepositorio : IMedicamento
    {
        private readonly string cadenaConexion;
        public MedicamentoRepositorio(IConfiguration config)
        {
            cadenaConexion = config["ConnectionStrings:DB"] ?? string.Empty;
        }
        public bool Eliminar(int id)
        {
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("EliminarMedicamento", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            int filasAfectadas = comando.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public List<Medicamento> Listar()
        {
            List<Medicamento> listado = new List<Medicamento>();
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ListarMedicamentos", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                listado.Add(ConvertirReaderEnObjeto(reader));
            }
            return listado;
        }

        public bool Modificar(Medicamento entity)
        {
            var exito = false;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ModificarMedicamento", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", entity.ID);
            comando.Parameters.AddWithValue("@Nombre", entity.Nombre);
            comando.Parameters.AddWithValue("@CategoriaID", entity.CategoriaID);
            comando.Parameters.AddWithValue("@Descripcion", entity.Descripcion);
            comando.Parameters.AddWithValue("@Precio", entity.Precio);
            comando.Parameters.AddWithValue("@Stock", entity.Stock);
            conexion.Open();
            exito = comando.ExecuteNonQuery() > 0;
            return exito;
        }

        public Medicamento ObtenerPorId(int id)
        {
            Medicamento medicamento = null;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ObtenerMedicamentoPorID", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            using var reader = comando.ExecuteReader();
            if (reader.Read())
            { 
            medicamento = ConvertirReaderEnObjeto(reader);
            }
            return medicamento;
        }

        public int Registrar(Medicamento entity)
        {
            int nuevoID = -1;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("RegistrarMedicamento", conexion);
            comando.Parameters.AddWithValue("@Nombre", entity.Nombre);
            comando.Parameters.AddWithValue("@CategoriaID", entity.CategoriaID);
            comando.Parameters.AddWithValue("@Descripcion", entity.Descripcion);
            comando.Parameters.AddWithValue("@Precio", entity.Precio);
            comando.Parameters.AddWithValue("@Stock", entity.Stock);
            comando.Parameters.AddWithValue("@ImagenURL", entity.ImagenURL);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            nuevoID = Convert.ToInt32(comando.ExecuteScalar());
            return nuevoID;
        }

        #region . PRIVATE METHODS .

        private Medicamento ConvertirReaderEnObjeto(SqlDataReader reader)
        {
            return new Medicamento
            {
                ID = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                CategoriaID = reader.GetInt32(2),
                Descripcion = reader.GetString(3),
                Precio = reader.GetDecimal(4),
                Stock = reader.GetInt32(5),
                ImagenURL = reader.GetString(6),
            };
        }

        #endregion
    }
}
