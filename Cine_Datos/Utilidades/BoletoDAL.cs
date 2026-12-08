using Microsoft.Data.SqlClient;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Datos.Utilidades
{
    // Tabla Boleto
    public class BoletoDAL
    {
        // Guarda un boleto nuevo
        public bool Insertar(Boleto b)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Boleto (FuncionId, AsientoId, TipoCliente, Precio, FechaVenta)
                    VALUES (@FuncionId, @AsientoId, @TipoCliente, @Precio, @FechaVenta)", con))
                {
                    cmd.Parameters.AddWithValue("@FuncionId", b.FuncionId);
                    cmd.Parameters.AddWithValue("@AsientoId", b.AsientoId);
                    cmd.Parameters.AddWithValue("@TipoCliente", (int)b.TipoCliente);
                    cmd.Parameters.AddWithValue("@Precio", b.Precio);
                    cmd.Parameters.AddWithValue("@FechaVenta", b.FechaVenta);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ese asiento ya esta vendido para esa funcion.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar boleto: " + ex.Message);
            }
        }

        // Devuelve todos los boletos
        public List<Boleto> ObtenerTodos()
        {
            var lista = new List<Boleto>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, FuncionId, AsientoId, TipoCliente, Precio, FechaVenta FROM Boleto", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Boleto
                        {
                            Id = reader.GetInt32(0),
                            FuncionId = reader.GetInt32(1),
                            AsientoId = reader.GetInt32(2),
                            TipoCliente = (TipoCliente)reader.GetInt32(3),
                            Precio = reader.GetDecimal(4),
                            FechaVenta = reader.GetDateTime(5)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener boletos: " + ex.Message);
            }
            return lista;
        }

        // Devuelve los boletos de una funcion
        public List<Boleto> ObtenerPorFuncion(int funcionId)
        {
            var lista = new List<Boleto>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, FuncionId, AsientoId, TipoCliente, Precio, FechaVenta FROM Boleto WHERE FuncionId=@FuncionId", con))
                {
                    cmd.Parameters.AddWithValue("@FuncionId", funcionId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Boleto
                            {
                                Id = reader.GetInt32(0),
                                FuncionId = reader.GetInt32(1),
                                AsientoId = reader.GetInt32(2),
                                TipoCliente = (TipoCliente)reader.GetInt32(3),
                                Precio = reader.GetDecimal(4),
                                FechaVenta = reader.GetDateTime(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener boletos de la funcion: " + ex.Message);
            }
            return lista;
        }

        // Cambia los datos de un boleto
        public bool Actualizar(Boleto b)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    UPDATE Boleto SET FuncionId=@FuncionId, AsientoId=@AsientoId,
                    TipoCliente=@TipoCliente, Precio=@Precio WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@FuncionId", b.FuncionId);
                    cmd.Parameters.AddWithValue("@AsientoId", b.AsientoId);
                    cmd.Parameters.AddWithValue("@TipoCliente", (int)b.TipoCliente);
                    cmd.Parameters.AddWithValue("@Precio", b.Precio);
                    cmd.Parameters.AddWithValue("@Id", b.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ese asiento ya esta vendido para esa funcion.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar boleto: " + ex.Message);
            }
        }

        // Borra un boleto por su id
        public bool Eliminar(int id)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand("DELETE FROM Boleto WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar boleto: " + ex.Message);
            }
        }
    }
}