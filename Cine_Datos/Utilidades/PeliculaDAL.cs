using Microsoft.Data.SqlClient;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Datos.Utilidades
{
    // Tabla Pelicula
    public class PeliculaDAL
    {
        // Guarda una pelicula nueva
        public bool Insertar(Pelicula p)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Pelicula (Titulo, DuracionMin, Clasificacion)
                    VALUES (@Titulo, @DuracionMin, @Clasificacion)", con))
                {
                    cmd.Parameters.AddWithValue("@Titulo", p.Titulo);
                    cmd.Parameters.AddWithValue("@DuracionMin", p.DuracionMin);
                    cmd.Parameters.AddWithValue("@Clasificacion", p.Clasificacion);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar pelicula: " + ex.Message);
            }
        }

        // Devuelve todas las peliculas
        public List<Pelicula> ObtenerTodos()
        {
            var lista = new List<Pelicula>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, Titulo, DuracionMin, Clasificacion FROM Pelicula", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Pelicula(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetInt32(2),
                            reader.GetString(3)));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener peliculas: " + ex.Message);
            }
            return lista;
        }

        // Cambia los datos de una pelicula
        public bool Actualizar(Pelicula p)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    UPDATE Pelicula SET Titulo=@Titulo, DuracionMin=@DuracionMin,
                    Clasificacion=@Clasificacion WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Titulo", p.Titulo);
                    cmd.Parameters.AddWithValue("@DuracionMin", p.DuracionMin);
                    cmd.Parameters.AddWithValue("@Clasificacion", p.Clasificacion);
                    cmd.Parameters.AddWithValue("@Id", p.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar pelicula: " + ex.Message);
            }
        }

        // Borra una pelicula por su id
        public bool Eliminar(int id)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand("DELETE FROM Pelicula WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new Exception("No se puede eliminar: la pelicula tiene funciones registradas.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar pelicula: " + ex.Message);
            }
        }
    }
}