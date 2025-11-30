using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using Data.DataResources;
using Domain.Entities;
using Domain.Repositories;

namespace Data.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        #region GetPersonas
        // Método que devuelve una lista de objetos Persona
        public List<Persona> GetPersonas()
        {
            // Creamos la conexión a la base de datos
            SqlConnection miConexion = new SqlConnection();

            // Lista que contendrá todas las personas leídas de la BBDD
            List<Persona> listadoPersonas = new List<Persona>();

            // Comando SQL que se ejecutará
            SqlCommand miComando = new SqlCommand();

            // Lector para recorrer los resultados de la consulta
            SqlDataReader miLector;

            // Objeto Persona temporal para almacenar cada fila leída
            Persona persona;

            // Asignamos la cadena de conexión usando la clase Connection
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos la conexión con la base de datos
                miConexion.Open();

                // Configuramos el comando SQL con la sentencia y la conexión
                miComando.CommandText = "SELECT * FROM personas";
                miComando.Connection = miConexion;

                // Ejecutamos el comando y obtenemos el lector
                miLector = miComando.ExecuteReader();

                // Verificamos si el lector tiene filas
                if (miLector.HasRows)
                {
                    // Recorremos cada fila de resultados
                    while (miLector.Read())
                    {
                        // Creamos un nuevo objeto Persona
                        persona = new Persona();

                        // Asignamos los valores desde la columna correspondiente
                        persona.Id = (int)miLector["ID"];
                        persona.Nombre = miLector["Nombre"].ToString();
                        persona.Apellidos = miLector["Apellidos"].ToString();
                        // Asignamos dirección y teléfono
                        persona.Telefono = miLector["Telefono"].ToString();
                        persona.Direccion = miLector["Direccion"].ToString();
                        // Si existe columna foto y no es nula, la asignamos
                        if (miLector["Foto"] != DBNull.Value)
                            persona.Foto = miLector["Foto"].ToString();
                        // Si la fecha de nacimiento no es nula, la asignamos
                        if (miLector["FechaNacimiento"] != DBNull.Value)
                        {
                            DateTime fecha = (DateTime)miLector["FechaNacimiento"];
                            persona.FechaNacimiento = DateOnly.FromDateTime(fecha);
                        }
                        // Si existe columna idDepartamento y no es nula, la asignamos
                        if (miLector["IDDepartamento"] != DBNull.Value)
                            persona.IdDepartamento = (int)miLector["IDDepartamento"];

                        // Añadimos el objeto Persona a la lista final
                        listadoPersonas.Add(persona);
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

            // Devolvemos la lista completa de personas
            return listadoPersonas;
        }
        #endregion

        #region GetPersona
        // Método que devuelve una persona según su Id
        public Persona GetPersona(int id)
        {
            // Creamos la conexión a la base de datos
            SqlConnection miConexion = new SqlConnection();

            // Objeto Persona que se devolverá
            Persona persona = null;

            // Comando SQL que se ejecutará
            SqlCommand miComando = new SqlCommand();

            // Lector para recorrer los resultados de la consulta
            SqlDataReader miLector;

            // Asignamos la cadena de conexión usando la clase Connection
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos la conexión con la base de datos
                miConexion.Open();

                // Configuramos el comando SQL con la sentencia y la conexión
                miComando.CommandText = "SELECT * FROM Personas WHERE ID = @id";
                miComando.Parameters.AddWithValue("@id", id);
                miComando.Connection = miConexion;

                // Ejecutamos el comando y obtenemos el lector
                miLector = miComando.ExecuteReader();

                // Verificamos si el lector tiene filas
                if (miLector.HasRows)
                {
                    // Leemos la primera fila de resultados
                    if (miLector.Read())
                    {
                        // Creamos un nuevo objeto Persona
                        persona = new Persona();

                        // Asignamos los valores desde la columna correspondiente
                        persona.Id = (int)miLector["ID"];
                        persona.Nombre = miLector["Nombre"].ToString();
                        persona.Apellidos = miLector["Apellidos"].ToString();
                        // Asignamos dirección y teléfono
                        persona.Telefono = miLector["Telefono"].ToString();
                        persona.Direccion = miLector["Direccion"].ToString();
                        // Si existe columna foto y no es nula, la asignamos
                        if (miLector["Foto"] != DBNull.Value)
                            persona.Foto = miLector["Foto"].ToString();
                        // Si la fecha de nacimiento no es nula, la asignamos
                        if (miLector["FechaNacimiento"] != DBNull.Value)
                        {
                            DateTime fecha = (DateTime)miLector["FechaNacimiento"];
                            persona.FechaNacimiento = DateOnly.FromDateTime(fecha);
                        }
                        // Si existe columna idDepartamento y no es nula, la asignamos
                        if (miLector["IDDepartamento"] != DBNull.Value) ;
                            persona.IdDepartamento = (int)miLector["IDDepartamento"];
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
            // Devolvemos la persona encontrada o null si no existe
            return persona;
        }
        #endregion

        #region AddPersona
        // Método que añade una nueva persona a la base de datos
        public bool AddPersona(Persona persona)
        {
            // Creamos la conexión a la base de datos
            SqlConnection miConexion = new SqlConnection();

            // Comando SQL que se ejecutará
            SqlCommand miComando = new SqlCommand();

            // Asignamos la cadena de conexión usando la clase Connection
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos la conexión con la base de datos
                miConexion.Open();

                // Configuramos el comando SQL con la sentencia y la conexión
                miComando.CommandText = "INSERT INTO Personas (Nombre, Apellidos, FechaNacimiento, Telefono, Direccion, Foto, IDDepartamento) " +
                                        "VALUES (@nombre, @apellidos, @fechaNacimiento, @telefono, @direccion, @foto, @idDepartamento)";

                // Añadimos los parámetros al comando
                miComando.Parameters.AddWithValue("@nombre", persona.Nombre);
                miComando.Parameters.AddWithValue("@apellidos", persona.Apellidos);
                miComando.Parameters.AddWithValue("@fechaNacimiento", persona.FechaNacimiento.ToDateTime(new TimeOnly(0, 0)));
                miComando.Parameters.AddWithValue("@telefono", persona.Telefono);
                miComando.Parameters.AddWithValue("@direccion", persona.Direccion);
                miComando.Parameters.AddWithValue("@foto", (object)persona.Foto ?? DBNull.Value);
                miComando.Parameters.AddWithValue("@idDepartamento", persona.IdDepartamento);

                // Asignamos la conexión al comando
                miComando.Connection = miConexion;

                // Ejecutamos el comando
                int filasAfectadas = miComando.ExecuteNonQuery();

                // Cerramos la conexión
                miConexion.Close();

                // Devolvemos true si se insertó al menos una fila
                return filasAfectadas > 0;
            }
            catch (SqlException exSql)
            {
                // Si ocurre un error de SQL, lo lanzamos para manejarlo fuera
                throw exSql;
            }
        }
        #endregion

        #region UpdatePersona
        // Metodo que actualiza una persona en la base de datos
        public int UpdatePersona(int id, Persona personaModificada)
        {
            // Creamos la conexión a la base de datos
            SqlConnection miConexion = new SqlConnection();

            // Comando SQL que se ejecutará
            SqlCommand miComando = new SqlCommand();

            // Asignamos la cadena de conexión usando la clase Connection
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos la conexión con la base de datos
                miConexion.Open();

                // Configuramos el comando SQL con la sentencia y la conexión
                miComando.CommandText = "UPDATE Personas SET Nombre = @nombre, Apellidos = @apellidos, FechaNacimiento = @fechaNacimiento, " +
                                        "Telefono = @telefono, Direccion = @direccion, Foto = @foto, IDDepartamento = @idDepartamento " +
                                        "WHERE ID = @id";

                // Añadimos los parámetros al comando
                miComando.Parameters.AddWithValue("@nombre", personaModificada.Nombre);
                miComando.Parameters.AddWithValue("@apellidos", personaModificada.Apellidos);
                miComando.Parameters.AddWithValue("@fechaNacimiento", personaModificada.FechaNacimiento.ToDateTime(new TimeOnly(0, 0)));
                miComando.Parameters.AddWithValue("@telefono", personaModificada.Telefono);
                miComando.Parameters.AddWithValue("@direccion", personaModificada.Direccion);
                miComando.Parameters.AddWithValue("@foto", (object)personaModificada.Foto ?? DBNull.Value);
                miComando.Parameters.AddWithValue("@idDepartamento", personaModificada.IdDepartamento);
                miComando.Parameters.AddWithValue("@id", id);

                // Asignamos la conexión al comando
                miComando.Connection = miConexion;

                // Ejecutamos el comando
                int filasAfectadas = miComando.ExecuteNonQuery();

                // Cerramos la conexión
                miConexion.Close();

                // Devolvemos el número de filas afectadas
                return filasAfectadas;
            } catch (SqlException exSql)
            {
                // Si ocurre un error de SQL, lo lanzamos para manejarlo fuera
                throw exSql;
            }
        }
        #endregion

        #region DeletePersona
        // Método que elimina una persona de la base de datos según su Id
        public int DeletePersona(int id)
        {
            // Creamos la conexión a la base de datos
            SqlConnection miConexion = new SqlConnection();

            // Comando SQL que se ejecutará
            SqlCommand miComando = new SqlCommand();

            // Asignamos la cadena de conexión usando la clase Connection
            miConexion.ConnectionString = Connection.GetConnectionString();

            try
            {
                // Abrimos la conexión con la base de datos
                miConexion.Open();

                // Configuramos el comando SQL con la sentencia y la conexión
                miComando.CommandText = "DELETE FROM Personas WHERE ID = @id";

                // Añadimos el parámetro al comando
                miComando.Parameters.AddWithValue("@id", id);

                // Asignamos la conexión al comando
                miComando.Connection = miConexion;

                // Ejecutamos el comando
                int filasAfectadas = miComando.ExecuteNonQuery();

                // Cerramos la conexión
                miConexion.Close();

                // Devolvemos el número de filas afectadas
                return filasAfectadas;
            }
            catch (SqlException exSql)
            {
                // Si ocurre un error de SQL, lo lanzamos para manejarlo fuera
                throw exSql;
            }
        }
        #endregion
    }
}
