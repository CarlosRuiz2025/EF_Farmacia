using Farmacia.Data.Infraestructure;
using Farmacia.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Farmacia.Data.Repositories
{
    public class CategoriaRepositorio : ICategoria
    {
        private readonly string cadenaConexion;
        public CategoriaRepositorio(IConfiguration config)
        {
            cadenaConexion = config["ConnectionStrings:DB"] ?? string.Empty;
        }
        public bool Eliminar(int id)
        {
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("EliminarCategoria", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            int filasAfectadas = comando.ExecuteNonQuery();
            return filasAfectadas > 0;
        }

        public List<Categoria> Listar()
        {
            List<Categoria> listado = new List<Categoria>();
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ListarCategorias", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            using var reader = comando.ExecuteReader();
            while (reader.Read())
            {
                listado.Add(ConvertirReaderEnObjeto(reader));
            }
            return listado;

        }

        public bool Modificar(Categoria entity)
        {
            var exito = false;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ModificarCategoria", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", entity.Nombre);
            conexion.Open();
            exito = comando.ExecuteNonQuery() > 0;
            return exito;
        }

        public Categoria ObtenerPorId(int id)
        {
            Categoria categoria = null;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("ObtenerCategoriaPorID", conexion);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@Id", id);
            conexion.Open();
            using var reader = comando.ExecuteReader();
            reader.Read();
            categoria = ConvertirReaderEnObjeto(reader);
            return categoria;
        }

        public int Registrar(Categoria entity)
        {
            int nuevoID = -1;
            using var conexion = new SqlConnection(cadenaConexion);
            using var comando = new SqlCommand("RegistrarCategoria", conexion);
            comando.Parameters.AddWithValue("@Id", entity.Nombre);
            comando.CommandType = System.Data.CommandType.StoredProcedure;
            conexion.Open();
            nuevoID = Convert.ToInt32(comando.ExecuteScalar());
            return nuevoID;
        }

        #region . PRIVATE METHODS .

        private Categoria ConvertirReaderEnObjeto(SqlDataReader reader)
        {
            return new Categoria
            {
                ID = reader.GetInt32(0),
                Nombre = reader.GetString(1),
            };
        }

        #endregion
    }
}
