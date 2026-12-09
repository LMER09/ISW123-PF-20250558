using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    public class PeliculaBLL
    {
        private PeliculaDAL dal = new PeliculaDAL();

        // Guarda una pelicula nueva
        public string Registrar(Pelicula p)
        {
            try
            {
                // El titulo y la clasificacion no pueden estar vacios
                if (string.IsNullOrWhiteSpace(p.Titulo) ||
                    string.IsNullOrWhiteSpace(p.Clasificacion))
                    return "ERROR: El titulo y la clasificacion son obligatorios.";

                // La duracion debe ser positiva
                if (p.DuracionMin <= 0)
                    return "ERROR: La duracion debe ser mayor que 0.";

                bool ok = dal.Insertar(p);
                return ok
                    ? "OK: Pelicula registrada exitosamente."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Devuelve todas las peliculas
        public List<Pelicula> ObtenerTodos()
        {
            return dal.ObtenerTodos();
        }

        // Cambia los datos de una pelicula
        public string Actualizar(Pelicula p)
        {
            try
            {
                // El titulo y la clasificacion no pueden estar vacios
                if (string.IsNullOrWhiteSpace(p.Titulo) ||
                    string.IsNullOrWhiteSpace(p.Clasificacion))
                    return "ERROR: El titulo y la clasificacion son obligatorios.";

                // La duracion debe ser positiva
                if (p.DuracionMin <= 0)
                    return "ERROR: La duracion debe ser mayor que 0.";

                bool ok = dal.Actualizar(p);
                return ok
                    ? "OK: Pelicula actualizada exitosamente."
                    : "ERROR: No se pudo actualizar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Borra una pelicula (no si tiene funciones)
        public string Eliminar(int id)
        {
            try
            {
                bool ok = dal.Eliminar(id);
                return ok
                    ? "OK: Pelicula eliminada exitosamente."
                    : "ERROR: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}