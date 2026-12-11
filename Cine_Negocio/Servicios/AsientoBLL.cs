using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.DAL;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    public class AsientoBLL
    {
        private AsientoDAL dal = new AsientoDAL();
        private BoletoDAL boletoDAL = new BoletoDAL();

        // Guarda un asiento nuevo
        public string Registrar(Asiento a)
        {
            try
            {
                // Debe pertenecer a una sala
                if (a.SalaId <= 0)
                    return "ERROR: Debe elegir una sala.";

                // La fila debe ser una letra
                if (!char.IsLetter(a.Fila))
                    return "ERROR: La fila debe ser una letra.";

                bool ok = dal.Insertar(a);
                return ok
                    ? "OK: Asiento registrado exitosamente."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Devuelve todos los asientos
        public List<Asiento> ObtenerTodos()
        {
            return dal.ObtenerTodos();
        }

        // Devuelve todos los asientos de una sala
        public List<Asiento> ObtenerPorSala(int salaId)
        {
            return dal.ObtenerPorSala(salaId);
        }

        // Devuelve los asientos de la funcion que todavia no se han vendido
        public List<Asiento> ObtenerLibres(Funcion funcion)
        {
            // Asientos ya vendidos en esta funcion
            Dictionary<int, bool> ocupados = new Dictionary<int, bool>();
            foreach (Boleto b in boletoDAL.ObtenerPorFuncion(funcion.Id))
            {
                ocupados[b.AsientoId] = true;
            }

            List<Asiento> libres = new List<Asiento>();
            foreach (Asiento a in dal.ObtenerPorSala(funcion.SalaId))
            {
                if (!ocupados.ContainsKey(a.Id))
                {
                    libres.Add(a);
                }
            }
            return libres;
        }
        // Devuelve todos los asientos de la sala, marcando los vendidos de esa funcion
        public List<Asiento> ObtenerMapa(int funcionId, int salaId)
        {
            List<Boleto> vendidos = boletoDAL.ObtenerPorFuncion(funcionId);
            List<Asiento> asientos = dal.ObtenerPorSala(salaId);

            foreach (Asiento a in asientos)
            {
                foreach (Boleto b in vendidos)
                {
                    if (b.AsientoId == a.Id)
                    {
                        a.Estado = EstadoAsiento.Vendido;
                    }
                }
            }

            return asientos;
        }


        // Cambia los datos de un asiento
        public string Actualizar(Asiento a)
        {
            try
            {
                // Debe pertenecer a una sala
                if (a.SalaId <= 0)
                    return "ERROR: Debe elegir una sala.";

                // La fila debe ser una letra
                if (!char.IsLetter(a.Fila))
                    return "ERROR: La fila debe ser una letra.";

                bool ok = dal.Actualizar(a);
                return ok
                    ? "OK: Asiento actualizado exitosamente."
                    : "ERROR: No se pudo actualizar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Borra un asiento (no si tiene boletos vendidos)
        public string Eliminar(int id)
        {
            try
            {
                bool ok = dal.Eliminar(id);
                return ok
                    ? "OK: Asiento eliminado exitosamente."
                    : "ERROR: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}