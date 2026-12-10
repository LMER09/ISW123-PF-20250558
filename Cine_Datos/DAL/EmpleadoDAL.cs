using Microsoft.Data.SqlClient;
using Cine_Centro_Comercial_Datos.Modelos;

namespace Cine_Centro_Comercial_Datos.DAL
{
    // Tabla Empleado
    public class EmpleadoDAL
    {
        // Guarda un empleado nuevo
        public bool Insertar(Empleado e)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Empleado (Nombre, Usuario, Clave, Rol)
                    VALUES (@Nombre, @Usuario, @Clave, @Rol)", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
                    cmd.Parameters.AddWithValue("@Usuario", e.Usuario);
                    cmd.Parameters.AddWithValue("@Clave", e.Clave);
                    cmd.Parameters.AddWithValue("@Rol", (int)e.Rol);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ese usuario ya existe.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar empleado: " + ex.Message);
            }
        }

        // Devuelve todos los empleados
        public List<Empleado> ObtenerTodos()
        {
            var lista = new List<Empleado>();
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, Nombre, Usuario, Clave, Rol FROM Empleado", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Empleado(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            (RolEmpleado)reader.GetInt32(4)));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener empleados: " + ex.Message);
            }
            return lista;
        }

        // Busca un empleado por su usuario; si no existe devuelve null
        public Empleado? ObtenerPorUsuario(string usuario)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(
                    "SELECT Id, Nombre, Usuario, Clave, Rol FROM Empleado WHERE Usuario = @Usuario", con))
                {
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Empleado(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                (RolEmpleado)reader.GetInt32(4));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al buscar empleado: " + ex.Message);
            }
            return null;
        }

        // Cambia los datos de un empleado
        public bool Actualizar(Empleado e)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand(@"
                    UPDATE Empleado SET Nombre=@Nombre, Usuario=@Usuario,
                    Clave=@Clave, Rol=@Rol WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
                    cmd.Parameters.AddWithValue("@Usuario", e.Usuario);
                    cmd.Parameters.AddWithValue("@Clave", e.Clave);
                    cmd.Parameters.AddWithValue("@Rol", (int)e.Rol);
                    cmd.Parameters.AddWithValue("@Id", e.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                throw new Exception("Ese usuario ya existe.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar empleado: " + ex.Message);
            }
        }

        // Borra un empleado por su id
        public bool Eliminar(int id)
        {
            try
            {
                using (var con = ConexionDB.ObtenerConexion())
                using (var cmd = new SqlCommand("DELETE FROM Empleado WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar empleado: " + ex.Message);
            }
        }
    }
}