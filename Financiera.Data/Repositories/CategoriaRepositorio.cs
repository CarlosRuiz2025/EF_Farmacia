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
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public Categoria ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }

        public int Registrar(Categoria entity)
        {
            throw new NotImplementedException();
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
