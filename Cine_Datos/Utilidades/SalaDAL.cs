using Microsoft.Data.SqlClient;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Datos.Utilidades
{
    // Tabla Sala
    public class SalaDAL
    {
        // Guarda una sala nueva
        public bool Insertar(Sala s)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Sala (Nombre, Tipo, Filas, AsientosPorFila)
                    VALUES (@Nombre, @Tipo, @Filas, @AsientosPorFila)", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", s.Nombre);
                    cmd.Parameters.AddWithValue("@Tipo", (int)s.Tipo);
                    cmd.Parameters.AddWithValue("@Filas", s.Filas);
                    cmd.Parameters.AddWithValue("@AsientosPorFila", s.AsientosPorFila);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ya existe una sala con ese nombre.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar sala: " + ex.Message);
            }
        }

        // Devuelve todas las salas
        public List<Sala> ObtenerTodos()
        {
            var lista = new List<Sala>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, Nombre, Tipo, Filas, AsientosPorFila FROM Sala", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nombre = reader.GetString(1);
                        TipoSala tipo = (TipoSala)reader.GetInt32(2);
                        int filas = reader.GetInt32(3);
                        int asientosPorFila = reader.GetInt32(4);

                        if (tipo == TipoSala.VIP)
                        {
                            lista.Add(new SalaVIP(id, nombre, filas, asientosPorFila));
                        }
                        else
                        {
                            lista.Add(new SalaNormal(id, nombre, tipo, filas, asientosPorFila));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener salas: " + ex.Message);
            }
            return lista;
        }

        // Cambia los datos de una sala
        public bool Actualizar(Sala s)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    UPDATE Sala SET Nombre=@Nombre, Tipo=@Tipo, Filas=@Filas,
                    AsientosPorFila=@AsientosPorFila WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", s.Nombre);
                    cmd.Parameters.AddWithValue("@Tipo", (int)s.Tipo);
                    cmd.Parameters.AddWithValue("@Filas", s.Filas);
                    cmd.Parameters.AddWithValue("@AsientosPorFila", s.AsientosPorFila);
                    cmd.Parameters.AddWithValue("@Id", s.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ya existe una sala con ese nombre.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar sala: " + ex.Message);
            }
        }

        // Borra una sala por su id
        public bool Eliminar(int id)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand("DELETE FROM Sala WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new Exception("No se puede eliminar: la sala tiene asientos o funciones registradas.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar sala: " + ex.Message);
            }
        }
    }
}