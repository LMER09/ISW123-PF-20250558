using Microsoft.Data.SqlClient;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Datos.Utilidades
{
    // Tabla Asiento
    public class AsientoDAL
    {
        // Guarda un asiento nuevo
        public bool Insertar(Asiento a)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Asiento (SalaId, Fila, Numero)
                    VALUES (@SalaId, @Fila, @Numero)", con))
                {
                    cmd.Parameters.AddWithValue("@SalaId", a.SalaId);
                    cmd.Parameters.AddWithValue("@Fila", a.Fila.ToString());
                    cmd.Parameters.AddWithValue("@Numero", a.Numero);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ese asiento ya existe en la sala.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar asiento: " + ex.Message);
            }
        }

        // Devuelve todos los asientos
        public List<Asiento> ObtenerTodos()
        {
            var lista = new List<Asiento>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, SalaId, Fila, Numero FROM Asiento", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Asiento(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetString(2)[0],
                            reader.GetInt32(3),
                            EstadoAsiento.Libre));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener asientos: " + ex.Message);
            }
            return lista;
        }

        // Devuelve los asientos de una sala
        public List<Asiento> ObtenerPorSala(int salaId)
        {
            var lista = new List<Asiento>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, SalaId, Fila, Numero FROM Asiento WHERE SalaId=@SalaId ORDER BY Fila, Numero", con))
                {
                    cmd.Parameters.AddWithValue("@SalaId", salaId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Asiento(
                                reader.GetInt32(0),
                                reader.GetInt32(1),
                                reader.GetString(2)[0],
                                reader.GetInt32(3),
                                EstadoAsiento.Libre));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener asientos de la sala: " + ex.Message);
            }
            return lista;
        }

        // Cambia los datos de un asiento
        public bool Actualizar(Asiento a)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    UPDATE Asiento SET SalaId=@SalaId, Fila=@Fila, Numero=@Numero
                    WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@SalaId", a.SalaId);
                    cmd.Parameters.AddWithValue("@Fila", a.Fila.ToString());
                    cmd.Parameters.AddWithValue("@Numero", a.Numero);
                    cmd.Parameters.AddWithValue("@Id", a.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ese asiento ya existe en la sala.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar asiento: " + ex.Message);
            }
        }

        // Borra un asiento por su id
        public bool Eliminar(int id)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand("DELETE FROM Asiento WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0; 
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new Exception("No se puede eliminar: el asiento tiene boletos vendidos.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar asiento: " + ex.Message);
            }
        }
    }
}