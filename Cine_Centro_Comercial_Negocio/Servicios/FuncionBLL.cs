using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.DAL;
using Cine_Centro_Comercial_Negocio.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    // Reglas de las funciones
    public class FuncionBLL
    {
        // Minutos de limpieza entre una funcion y otra
        private const int MinutosLimpieza = 15;

        private FuncionDAL dal = new FuncionDAL();
        private PeliculaDAL peliculaDAL = new PeliculaDAL();
        private BoletoDAL boletoDAL = new BoletoDAL();
        private SalaDAL salaDAL = new SalaDAL();

        // Programa una funcion nueva
        public string Registrar(Funcion f)
        {
            try
            {
                // No se programa en una fecha pasada
                if (f.FechaHora <= DateTime.Now)
                    return "ERROR: No se puede programar una funcion en una fecha pasada.";

                // Duracion de la pelicula de la funcion nueva
                List<Pelicula> peliculas = peliculaDAL.ObtenerTodos();
                int duracionNueva = 0;
                foreach (Pelicula p in peliculas)
                {
                    if (p.Id == f.PeliculaId)
                    {
                        duracionNueva = p.DuracionMin;
                    }
                }
                if (duracionNueva == 0)
                    return "ERROR: Debe elegir una pelicula valida.";

                DateTime inicioNueva = f.FechaHora;
                DateTime finNueva = inicioNueva.AddMinutes(duracionNueva + MinutosLimpieza);

                // No puede chocar con otra funcion de la misma sala
                List<Funcion> funciones = dal.ObtenerTodos();
                foreach (Funcion otra in funciones)
                {
                    if (otra.SalaId == f.SalaId)
                    {
                        int duracionOtra = 0;
                        foreach (Pelicula p in peliculas)
                        {
                            if (p.Id == otra.PeliculaId)
                            {
                                duracionOtra = p.DuracionMin;
                            }
                        }
                        DateTime finOtra = otra.FechaHora.AddMinutes(duracionOtra + MinutosLimpieza);

                        if (inicioNueva < finOtra && otra.FechaHora < finNueva)
                            return "ERROR: La sala ya tiene una funcion en ese horario.";
                    }
                }

                bool ok = dal.Insertar(f);
                return ok
                    ? "OK: Funcion programada exitosamente."
                    : "ERROR: No se pudo guardar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Devuelve todas las funciones
        public List<Funcion> ObtenerTodos()
        {
            return dal.ObtenerTodos();
        }
        // Devuelve las funciones con los nombres, filtradas por pelicula
        public List<FuncionLista> ObtenerLista(string buscar)
        {
            List<FuncionLista> lista = new List<FuncionLista>();
            List<Pelicula> peliculas = peliculaDAL.ObtenerTodos();
            List<Sala> salas = salaDAL.ObtenerTodos();

            foreach (Funcion f in dal.ObtenerTodos())
            {
                FuncionLista item = new FuncionLista();
                item.Id = f.Id;
                item.PeliculaId = f.PeliculaId;
                item.SalaId = f.SalaId;
                item.FechaHora = f.FechaHora;

                foreach (Pelicula p in peliculas)
                {
                    if (p.Id == f.PeliculaId)
                    {
                        item.Pelicula = p.Titulo;
                    }
                }
                foreach (Sala s in salas)
                {
                    if (s.Id == f.SalaId)
                    {
                        item.Sala = s.Nombre;
                        item.TipoSala = s.Tipo;
                    }
                }

                if (item.Pelicula.NoImportanMayusculas(buscar))
                {
                    lista.Add(item);
                }
            }

            return lista;
        }
        // Devuelve las funciones que todavia no han empezado
        public List<FuncionLista> ObtenerDisponibles()
        {
            // Requisito: se arma una Cartelera con las funciones que no han empezado
            Cartelera cartelera = new Cartelera();
            foreach (Funcion f in dal.ObtenerTodos())
            {
                if (f.FechaHora > DateTime.Now)
                {
                    cartelera.Agregar(f);
                }
            }

            // Se recorre la Cartelera con foreach (IEnumerable)
            List<FuncionLista> disponibles = new List<FuncionLista>();
            foreach (FuncionLista fl in ObtenerLista(""))
            {
                foreach (Funcion f in cartelera)
                {
                    if (f.Id == fl.Id)
                    {
                        disponibles.Add(fl);
                    }
                }
            }

            return disponibles;
        }

        // Cambia los datos de una funcion
        public string Actualizar(Funcion f)
        {
            try
            {
                // Si ya vendio boletos, no se puede modificar
                List<Boleto> vendidos = boletoDAL.ObtenerPorFuncion(f.Id);
                if (vendidos.Count > 0)
                    return "ERROR: No se puede modificar: la funcion ya tiene boletos vendidos.";

                // No se programa en una fecha pasada
                if (f.FechaHora <= DateTime.Now)
                    return "ERROR: No se puede programar una funcion en una fecha pasada.";

                // Duracion de la pelicula de la funcion
                List<Pelicula> peliculas = peliculaDAL.ObtenerTodos();
                int duracionNueva = 0;
                foreach (Pelicula p in peliculas)
                {
                    if (p.Id == f.PeliculaId)
                    {
                        duracionNueva = p.DuracionMin;
                    }
                }
                if (duracionNueva == 0)
                    return "ERROR: Debe elegir una pelicula valida.";

                DateTime inicioNueva = f.FechaHora;
                DateTime finNueva = inicioNueva.AddMinutes(duracionNueva + MinutosLimpieza);

                // No puede chocar con otra funcion de la misma sala
                List<Funcion> funciones = dal.ObtenerTodos();
                foreach (Funcion otra in funciones)
                {
                    if (otra.SalaId == f.SalaId && otra.Id != f.Id)
                    {
                        int duracionOtra = 0;
                        foreach (Pelicula p in peliculas)
                        {
                            if (p.Id == otra.PeliculaId)
                            {
                                duracionOtra = p.DuracionMin;
                            }
                        }
                        DateTime finOtra = otra.FechaHora.AddMinutes(duracionOtra + MinutosLimpieza);

                        if (inicioNueva < finOtra && otra.FechaHora < finNueva)
                            return "ERROR: La sala ya tiene una funcion en ese horario.";
                    }
                }

                bool ok = dal.Actualizar(f);
                return ok
                    ? "OK: Funcion actualizada exitosamente."
                    : "ERROR: No se pudo actualizar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }

        // Borra una funcion
        public string Eliminar(int id)
        {
            try
            {
                // Si ya vendio boletos, no se puede eliminar
                List<Boleto> vendidos = boletoDAL.ObtenerPorFuncion(id);
                if (vendidos.Count > 0)
                    return "ERROR: No se puede eliminar: la funcion ya tiene boletos vendidos.";

                bool ok = dal.Eliminar(id);
                return ok
                    ? "OK: Funcion eliminada exitosamente."
                    : "ERROR: No se pudo eliminar.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}