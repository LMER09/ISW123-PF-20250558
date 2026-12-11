using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.DAL;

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
        // Total de la compra, cada boleto segun su tipo de cliente
        public decimal CalcularTotal(TipoSala tipoSala, DateTime fecha, List<TipoCliente> clientes)
        {
            decimal total = 0;
            foreach (TipoCliente cliente in clientes)
            {
                total += calculadora.CalcularPrecio(tipoSala, cliente, fecha);
            }
            return total;
        }

        // Cuanto se ahorra el cliente con los descuentos
        public decimal CalcularDescuento(TipoSala tipoSala, DateTime fecha, List<TipoCliente> clientes)
        {
            decimal sinDescuento = calculadora.PrecioBase(tipoSala) * clientes.Count;
            return sinDescuento - CalcularTotal(tipoSala, fecha, clientes);
        }

        // Vende uno o varios boletos de una misma compra
        public List<Boleto> VenderBoletos(Funcion funcion, Pelicula pelicula, TipoSala tipoSala, List<int> asientosIds, List<TipoCliente> clientes)
        {
            // Debe elegir al menos un asiento
            if (asientosIds.Count == 0)
            {
                throw new ArgumentException("Debe elegir al menos un asiento.");
            }
            // Debe haber un tipo de cliente por cada asiento
            if (clientes.Count != asientosIds.Count)
            {
                throw new ArgumentException("La cantidad de clientes debe ser igual a la de asientos.");
            }

            // No se vende si la funcion esta agotada
            if (EstaAgotada(funcion))
            {
                throw new InvalidOperationException("La funcion esta agotada.");
            }

            // Los menores no pueden comprar para peliculas de adultos
            foreach (TipoCliente cliente in clientes)
            {
                if (cliente == TipoCliente.Menores && pelicula.Clasificacion == "18+")
                {
                    throw new InvalidOperationException("Los menores no pueden comprar para esta pelicula.");
                }
            }

            // El asiento debe ser de la sala de la funcion
            List<Asiento> asientosSala = asientoDAL.ObtenerPorSala(funcion.SalaId);
            foreach (int asientoId in asientosIds)
            {
                bool pertenece = false;
                foreach (Asiento asiento in asientosSala)
                {
                    if (asiento.Id == asientoId)
                    {
                        pertenece = true;
                    }
                }
                if (!pertenece)
                {
                    throw new InvalidOperationException("El asiento " + asientoId + " no pertenece a la sala de esta funcion.");
                }
            }

            // Un asiento no se vende dos veces en la misma funcion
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
            var lista = new List<Boleto>();
            for (int i = 0; i < asientosIds.Count; i++)
            {
                decimal precio = calculadora.CalcularPrecio(tipoSala, clientes[i], funcion.FechaHora);
                var boleto = new Boleto(funcion.Id, asientosIds[i], clientes[i], precio);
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