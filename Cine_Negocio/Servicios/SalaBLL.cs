using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    public class SalaBLL
    {
        private SalaDAL dal = new SalaDAL();
        private AsientoDAL asientoDAL = new AsientoDAL();
        private FuncionDAL funcionDAL = new FuncionDAL();

        // Guarda una sala nueva y crea sus asientos
        public string Registrar(Sala s)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(s.Nombre))
                    return "ERROR: El nombre de la sala es obligatorio.";

                if (s.AsientosPorFila <= 0)
                    return "ERROR: Los asientos por fila deben ser mayor que 0.";

                if (s.Filas > 26)
                    return "ERROR: Maximo 26 filas.";

                bool ok = dal.Insertar(s);
                if (!ok)
                    return "ERROR: No se pudo guardar en la base de datos.";

                // Busca el Id de la sala guardada
                int salaId = 0;
                foreach (Sala sala in dal.ObtenerTodos())
                {
                    if (sala.Nombre == s.Nombre)
                    {
                        salaId = sala.Id;
                    }
                }

                // Crea los asientos: una letra por fila y un numero por asiento
                char fila = 'A';
                for (int f = 0; f < s.Filas; f++)
                {
                    for (int numero = 1; numero <= s.AsientosPorFila; numero++)
                    {
                        var asiento = new Asiento(0, salaId, fila, numero, EstadoAsiento.Libre);
                        asientoDAL.Insertar(asiento);
                    }
                    fila++;
                }

                return "OK: Sala registrada con " + (s.Filas * s.AsientosPorFila) + " asientos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Devuelve todas las salas
        public List<Sala> ObtenerTodos()
        {
            return dal.ObtenerTodos();
        }

        // Cambia el nombre o el tipo de una sala
        public string Actualizar(Sala s)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(s.Nombre))
                    return "ERROR: El nombre de la sala es obligatorio.";

                if (s.AsientosPorFila <= 0)
                    return "ERROR: Los asientos por fila deben ser mayor que 0.";

                // Los asientos ya estan creados: no se puede cambiar el tamano
                foreach (Sala sala in dal.ObtenerTodos())
                {
                    if (sala.Id == s.Id)
                    {
                        if (sala.Filas != s.Filas || sala.AsientosPorFila != s.AsientosPorFila)
                            return "ERROR: No se pueden cambiar las filas ni los asientos. Elimine la sala y creela de nuevo.";
                    }
                }

                bool ok = dal.Actualizar(s);
                return ok
                    ? "OK: Sala actualizada exitosamente."
                    : "ERROR: No se pudo actualizar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Borra una sala y sus asientos
        public string Eliminar(int id)
        {
            try
            {
                // Si tiene funciones, no se borra nada
                foreach (Funcion f in funcionDAL.ObtenerTodos())
                {
                    if (f.SalaId == id)
                        return "ERROR: No se puede eliminar: la sala tiene funciones registradas.";
                }

                // Primero los asientos, despues la sala
                foreach (Asiento a in asientoDAL.ObtenerPorSala(id))
                {
                    asientoDAL.Eliminar(a.Id);
                }

                bool ok = dal.Eliminar(id);
                return ok
                    ? "OK: Sala eliminada exitosamente."
                    : "ERROR: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}