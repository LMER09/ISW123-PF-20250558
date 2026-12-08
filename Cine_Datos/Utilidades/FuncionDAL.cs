using Microsoft.Data.SqlClient;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Datos.Utilidades
{
    // Tabla Funcion
    public class FuncionDAL
    {
        // Guarda una funcion nueva
        public bool Insertar(Funcion f)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Funcion (PeliculaId, SalaId, FechaHora)
                    VALUES (@PeliculaId, @SalaId, @FechaHora)", con))
                {
                    cmd.Parameters.AddWithValue("@PeliculaId", f.PeliculaId);
                    cmd.Parameters.AddWithValue("@SalaId", f.SalaId);
                    cmd.Parameters.AddWithValue("@FechaHora", f.FechaHora);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar funcion: " + ex.Message);
            }
        }

        // Devuelve todas las funciones
        public List<Funcion> ObtenerTodos()
        {
            var lista = new List<Funcion>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, PeliculaId, SalaId, FechaHora FROM Funcion", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Funcion
                        {
                            Id = reader.GetInt32(0),
                            PeliculaId = reader.GetInt32(1),
                            SalaId = reader.GetInt32(2),
                            FechaHora = reader.GetDateTime(3)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener funciones: " + ex.Message);
            }
            return lista;
        }

        // Cambia los datos de una funcion
        public bool Actualizar(Funcion f)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    UPDATE Funcion SET PeliculaId=@PeliculaId, SalaId=@SalaId,
                    FechaHora=@FechaHora WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@PeliculaId", f.PeliculaId);
                    cmd.Parameters.AddWithValue("@SalaId", f.SalaId);
                    cmd.Parameters.AddWithValue("@FechaHora", f.FechaHora);
                    cmd.Parameters.AddWithValue("@Id", f.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar funcion: " + ex.Message);
            }
        }

        // Borra una funcion por su id
        public bool Eliminar(int id)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand("DELETE FROM Funcion WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new Exception("No se puede eliminar: la funcion tiene boletos vendidos.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar funcion: " + ex.Message);
            }
        }
    }
}