using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    public class BoletoBLL
    {
        private BoletoDAL dal = new BoletoDAL();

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