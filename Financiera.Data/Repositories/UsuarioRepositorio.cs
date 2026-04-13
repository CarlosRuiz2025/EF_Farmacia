using Farmacia.Data.Infraestructure;
using Farmacia.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Farmacia.Data.Repositories
{
    public class UsuarioRepositorio: IUsuario
    {
        private readonly string cadenaConexion;
        public UsuarioRepositorio(IConfiguration config)
        {
            cadenaConexion = config["ConnectionStrings:DB"] ?? string.Empty;
        }
        public bool Eliminar(int id)
        {
            throw new NotImplementedException();
        }

        public List<Usuario> Listar()
        {
            List<Usuario> listado = new List<Usuario>();
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ListarUsuarios", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                listado.Add(ConvertirReaderEnObjeto(reader));
            }
            return listado;
        }

        public bool Modificar(Usuario entity)
        {
            throw new NotImplementedException();
        }

        public Usuario ObtenerPorId(int id)
        {
            Usuario usuario = null;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ObtenerUsuarioPorID", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            using var reader = comando.ExecuteReader();
            if (reader.Read())
            {
                usuario = ConvertirReaderEnObjeto(reader);
            }
            return usuario;
        }

        public int Registrar(Usuario entity)
        {
            throw new NotImplementedException();
        }

        public Usuario Validar(string username, string contrasena)
        {
            Usuario usuario = null;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ValidarUsuario", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Username", username);
            comando.Parameters.AddWithValue("@Contrasena", contrasena);
            conexion.Open();
            using var reader = comando.ExecuteReader();
            if (reader.Read())
            {
                usuario = ConvertirReaderEnObjeto(reader);
            }
                return usuario;
        }

        #region . PRIVATE METHODS .

        private Usuario ConvertirReaderEnObjeto(SqlDataReader reader)
        {
            return new Usuario()
            {
                ID = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Apellidos = reader.GetString(2),
                Username = reader.GetString(3),
                Estado = reader.GetString(4)
            };
        }

        #endregion
    }
}
