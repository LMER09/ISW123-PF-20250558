using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.DAL;
using Cine_Centro_Comercial_Negocio.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    public class EmpleadoBLL
    {
        private EmpleadoDAL dal = new EmpleadoDAL();

        // Guarda un empleado nuevo
        public string Registrar(Empleado e)
        {
            try
            {
                // Nombre, usuario y clave son obligatorios
                if (string.IsNullOrWhiteSpace(e.Nombre) ||
                    string.IsNullOrWhiteSpace(e.Usuario) ||
                    string.IsNullOrWhiteSpace(e.Clave))
                    return "ERROR: El nombre, el usuario y la clave son obligatorios.";

                // La clave debe tener al menos 4 caracteres
                if (e.Clave.Length < 4)
                    return "ERROR: La clave debe tener al menos 4 caracteres.";

                bool ok = dal.Insertar(e);
                return ok
                    ? "OK: Empleado registrado exitosamente."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Devuelve todos los empleados
        public List<Empleado> ObtenerTodos()
        {
            return dal.ObtenerTodos();
        }

        // Cambia los datos de un empleado
        public string Actualizar(Empleado e)
        {
            try
            {
                // Nombre, usuario y clave son obligatorios
                if (string.IsNullOrWhiteSpace(e.Nombre) ||
                    string.IsNullOrWhiteSpace(e.Usuario) ||
                    string.IsNullOrWhiteSpace(e.Clave))
                    return "ERROR: El nombre, el usuario y la clave son obligatorios.";

                // La clave debe tener al menos 4 caracteres
                if (e.Clave.Length < 4)
                    return "ERROR: La clave debe tener al menos 4 caracteres.";

                bool ok = dal.Actualizar(e);
                return ok
                    ? "OK: Empleado actualizado exitosamente."
                    : "ERROR: No se pudo actualizar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Borra un empleado (no al unico administrador)
        public string Eliminar(int id)
        {
            try
            {
                // Cuenta los administradores y mira si el que se borra es uno
                int administradores = 0;
                bool esAdministrador = false;

                foreach (Empleado e in dal.ObtenerTodos())
                {
                    if (e.Rol == RolEmpleado.Administrador)
                    {
                        administradores++;
                        if (e.Id == id)
                        {
                            esAdministrador = true;
                        }
                    }
                }

                if (esAdministrador && administradores == 1)
                    return "ERROR: No se puede eliminar al unico administrador.";

                bool ok = dal.Eliminar(id);
                return ok
                    ? "OK: Empleado eliminado exitosamente."
                    : "ERROR: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Verifica el usuario y la clave; si estan bien devuelve el empleado
        public Resultado<Empleado> IniciarSesion(string usuario, string clave)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
                    return new Resultado<Empleado>(false, "Escriba el usuario y la clave.", null);

                Empleado? empleado = dal.ObtenerPorUsuario(usuario);

                // El usuario no existe o la clave no coincide
                if (empleado == null || empleado.Clave != clave)
                    return new Resultado<Empleado>(false, "Usuario o clave incorrectos.", null);

                return new Resultado<Empleado>(true, "Bienvenido, " + empleado.Nombre, empleado);
            }
            catch (Exception ex)
            {
                return new Resultado<Empleado>(false, "ERROR: " + ex.Message, null);
            }
        }
    }
}