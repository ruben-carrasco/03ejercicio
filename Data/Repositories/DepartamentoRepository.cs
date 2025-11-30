using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Data.DataResources;
using Domain.Entities;

namespace Data.Repositories
{
    public class DepartamentoRepository : IDepartamentoRepository
    {
        #region GetDepartamentos
        // Método que devuelve una lista de objetos Departamento
        public List<Departamento> GetDepartamentos()
        {
            // Creamos la conexión a la base de datos
            SqlConnection miConexion = new SqlConnection();

            // Lista que contendrá todos los departamentos leídos de la BBDD
            List<Departamento> listadoDepartamentos = new List<Departamento>();

            // Comando SQL que se ejecutará
            SqlCommand miComando = new SqlCommand();

            // Lector para recorrer los resultados de la consulta
            SqlDataReader miLector;

            // Objeto Departamento temporal para almacenar cada fila leída
            Departamento departamento;

            // Asignamos la cadena de conexión usando la clase Connection
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos la conexión con la base de datos
                miConexion.Open();

                // Configuramos el comando SQL con la sentencia y la conexión
                miComando.CommandText = "SELECT * FROM Departamentos";
                miComando.Connection = miConexion;

                // Ejecutamos el comando y obtenemos el lector
                miLector = miComando.ExecuteReader();

                // Verificamos si el lector tiene filas
                if (miLector.HasRows)
                {
                    // Recorremos cada fila de resultados
                    while (miLector.Read())
                    {
                        // Creamos un nuevo objeto Departamento
                        departamento = new Departamento();

                        // Asignamos los valores desde la columna correspondiente
                        departamento.Id = (int)miLector["ID"];
                        departamento.Nombre = miLector["Nombre"].ToString();

                        // Añadimos el objeto a la lista final
                        listadoDepartamentos.Add(departamento);
                    }
                }

                // Cerramos el lector y la conexión
                miLector.Close();
                miConexion.Close();
            }
            catch (SqlException exSql)
            {
                // Si ocurre un error de SQL, lo lanzamos para manejarlo fuera
                throw exSql;
            }

            // Devolvemos la lista completa de departamentos
            return listadoDepartamentos;
        }
        #endregion

        #region GetDepartamento
        // Método que devuelve un departamento según su Id
        public Departamento GetDepartamento(int id)
        {
            // Creamos la conexión a la base de datos
            SqlConnection miConexion = new SqlConnection();

            // Objeto que devolveremos
            Departamento departamento = null;

            // Comando SQL que se ejecutará
            SqlCommand miComando = new SqlCommand();

            // Lector para recorrer los resultados
            SqlDataReader miLector;

            // Asignamos la cadena de conexión
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos la conexión
                miConexion.Open();

                // Configuramos el comando SQL
                miComando.CommandText = "SELECT * FROM Departamentos WHERE ID = @id";
                miComando.Parameters.AddWithValue("@id", id);
                miComando.Connection = miConexion;

                // Ejecutamos lectura
                miLector = miComando.ExecuteReader();

                if (miLector.HasRows)
                {
                    if (miLector.Read())
                    {
                        departamento = new Departamento();

                        departamento.Id = (int)miLector["ID"];
                        departamento.Nombre = miLector["Nombre"].ToString();
                    }
                }

                // Cerramos lector y conexión
                miLector.Close();
                miConexion.Close();
            }
            catch (SqlException exSql)
            {
                throw exSql;
            }

            // Devolvemos el departamento o null si no existe
            return departamento;
        }
        #endregion

        #region AddDepartamento
        // Método que añade un nuevo departamento a la base de datos
        public bool AddDepartamento(Departamento departamento)
        {
            // Creamos conexión
            SqlConnection miConexion = new SqlConnection();

            // Comando SQL
            SqlCommand miComando = new SqlCommand();

            // Cadena de conexión
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos conexión
                miConexion.Open();

                // Sentencia SQL
                miComando.CommandText = "INSERT INTO Departamentos (Nombre) VALUES (@nombre)";
                miComando.Parameters.AddWithValue("@nombre", departamento.Nombre);

                miComando.Connection = miConexion;

                // Ejecutamos
                int filasAfectadas = miComando.ExecuteNonQuery();

                miConexion.Close();

                return filasAfectadas > 0;
            }
            catch (SqlException exSql)
            {
                throw exSql;
            }
        }
        #endregion

        #region UpdateDepartamento
        // Método que actualiza un departamento según su Id
        public int UpdateDepartamento(int id, Departamento deptModificado)
        {
            SqlConnection miConexion = new SqlConnection();
            SqlCommand miComando = new SqlCommand();

            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                miConexion.Open();

                miComando.CommandText = "UPDATE Departamentos SET Nombre = @nombre WHERE ID = @id";
                miComando.Parameters.AddWithValue("@nombre", deptModificado.Nombre);
                miComando.Parameters.AddWithValue("@id", id);

                miComando.Connection = miConexion;

                int filasAfectadas = miComando.ExecuteNonQuery();

                miConexion.Close();

                return filasAfectadas;
            }
            catch (SqlException exSql)
            {
                throw exSql;
            }
        }
        #endregion

        #region DeleteDepartamento
        // Método que elimina un departamento por su Id
        public int DeleteDepartamento(int id)
        {
            SqlConnection miConexion = new SqlConnection();
            SqlCommand miComando = new SqlCommand();

            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                miConexion.Open();

                miComando.CommandText = "DELETE FROM Departamentos WHERE ID = @id";
                miComando.Parameters.AddWithValue("@id", id);
                miComando.Connection = miConexion;

                int filasAfectadas = miComando.ExecuteNonQuery();

                miConexion.Close();

                return filasAfectadas;
            }
            catch (SqlException exSql)
            {
                throw exSql;
            }
        }
        #endregion
    }

}
