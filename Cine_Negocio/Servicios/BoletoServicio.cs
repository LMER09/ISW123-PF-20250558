using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    // Reglas de la venta de boletos
    public class BoletoServicio
    {
        private BoletoDAL boletoDAL = new BoletoDAL();
        private AsientoDAL asientoDAL = new AsientoDAL();
        private CalculadoraDePrecio calculadora = new CalculadoraDePrecio();

        // Evento propio: se dispara cuando se vende el ultimo asiento de una funcion
        public event EventHandler<Funcion>? FuncionAgotada;

        // Agotada si todos los asientos de la sala estan vendidos
        public bool EstaAgotada(Funcion funcion)
        {
            List<Asiento> asientos = asientoDAL.ObtenerPorSala(funcion.SalaId);
            List<Boleto> vendidos = boletoDAL.ObtenerPorFuncion(funcion.Id);
            return asientos.Count > 0 && vendidos.Count >= asientos.Count;
        }

        // Vende uno o varios boletos de una misma compra
        public List<Boleto> VenderBoletos(Funcion funcion, TipoSala tipoSala, List<int> asientosIds, TipoCliente cliente)
        {
            // Regla 7: debe elegir al menos un asiento
            if (asientosIds.Count == 0)
            {
                throw new ArgumentException("Debe elegir al menos un asiento.");
            }

            // Regla 6: un asiento no se vende dos veces en la misma funcion
            List<Boleto> yaVendidos = boletoDAL.ObtenerPorFuncion(funcion.Id);
            foreach (int asientoId in asientosIds)
            {
                foreach (Boleto vendido in yaVendidos)
                {
                    if (vendido.AsientoId == asientoId)
                    {
                        throw new AsientoOcupadoException(asientoId);
                    }
                }
            }

            decimal precio = calculadora.CalcularPrecio(tipoSala, cliente, funcion.FechaHora);

            var lista = new List<Boleto>();
            foreach (int asientoId in asientosIds)
            {
                var boleto = new Boleto(funcion.Id, asientoId, cliente, precio);
                boletoDAL.Insertar(boleto);
                lista.Add(boleto);
            }

            // Con esta compra se vendio el ultimo asiento - Avisa
            if (EstaAgotada(funcion))
            {
                if (FuncionAgotada != null)
                {
                    FuncionAgotada(this, funcion);
                }
            }
            return lista;
        }
    }
}