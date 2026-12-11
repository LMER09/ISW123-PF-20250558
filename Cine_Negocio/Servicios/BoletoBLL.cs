using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.DAL;
using Cine_Centro_Comercial_Negocio.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    public class BoletoBLL
    {
        private BoletoDAL dal = new BoletoDAL();
        private FuncionDAL funcionDAL = new FuncionDAL();
        private PeliculaDAL peliculaDAL = new PeliculaDAL();
        private SalaDAL salaDAL = new SalaDAL();
        private AsientoDAL asientoDAL = new AsientoDAL();

        // Devuelve todos los boletos
        public List<Boleto> ObtenerTodos()
        {
            return dal.ObtenerTodos();
        }

        // Devuelve los boletos de una funcion
        public List<Boleto> ObtenerPorFuncion(int funcionId)
        {
            return dal.ObtenerPorFuncion(funcionId);
        }

        // Cambia los datos de un boleto
        public string Actualizar(Boleto b)
        {
            try
            {
                // El precio debe ser positivo
                if (b.Precio <= 0)
                    return "ERROR: El precio debe ser mayor que 0.";

                bool ok = dal.Actualizar(b);
                return ok
                    ? "OK: Boleto actualizado exitosamente."
                    : "ERROR: No se pudo actualizar en la base de datos.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
        // Convierte los boletos en una lista con nombres para la tabla
        public List<BoletoLista> ObtenerLista(List<Boleto> boletos)
        {
            List<BoletoLista> lista = new List<BoletoLista>();
            List<Funcion> funciones = funcionDAL.ObtenerTodos();
            List<Pelicula> peliculas = peliculaDAL.ObtenerTodos();
            List<Sala> salas = salaDAL.ObtenerTodos();
            List<Asiento> asientos = asientoDAL.ObtenerTodos();

            foreach (Boleto b in boletos)
            {
                BoletoLista item = new BoletoLista();
                item.Id = b.Id;
                item.Cliente = b.TipoCliente.ToString();
                item.Precio = b.Precio;
                item.Fecha = b.FechaVenta;

                foreach (Asiento a in asientos)
                {
                    if (a.Id == b.AsientoId)
                    {
                        item.Asiento = a.ToString();
                    }
                }

                foreach (Funcion f in funciones)
                {
                    if (f.Id == b.FuncionId)
                    {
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
                            }
                        }
                    }
                }

                lista.Add(item);
            }

            return lista;
        }

        // Anula un boleto
        public string Eliminar(int id)
        {
            try
            {
                bool ok = dal.Eliminar(id);
                return ok
                    ? "OK: Boleto anulado exitosamente."
                    : "ERROR: No se pudo anular.";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}