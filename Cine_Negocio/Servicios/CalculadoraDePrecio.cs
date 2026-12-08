using System;
using Cine_Centro_Comercial_Datos.Modelos;
using Cine_Centro_Comercial_Datos.Utilidades;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    // Precio del boleto, esta clase implementa la interfaz IDescuento
    public class CalculadoraDePrecio : IDescuento
    {
        // El precio base depende del tipo de sala
        public decimal PrecioBase(TipoSala tipo)
        {
            switch (tipo)
            {
                case TipoSala.TresD:
                    return 450m;
                case TipoSala.VIP:
                    return 700m;
                default:
                    return 300m;
            }
        }
        // Menores y tercera edad tienen 30%
        public decimal PorcentajeDescuento(TipoCliente tipo)
        {
            decimal porcentaje = 0;

            if (tipo == TipoCliente.Menores || tipo == TipoCliente.TerceraEdad)
            {
                porcentaje = 0.30m;
            }

            return porcentaje;
        }
        // Los martes hay 20% de descuento
        public decimal PorcentajeMartes(DateTime fechaFuncion)
        {
            decimal porcentaje = 0;

            if (fechaFuncion.DayOfWeek == DayOfWeek.Tuesday)
            {
                porcentaje = 0.20m;
            }

            return porcentaje;
        }

        // Los descuentos no se acumulan, se aplica el mayor
        public decimal CalcularPrecio(TipoSala sala, TipoCliente cliente, DateTime fechaFuncion)
        {
            decimal precio = PrecioBase(sala);
            decimal descuento = PorcentajeDescuento(cliente);
            decimal descuentoMartes = PorcentajeMartes(fechaFuncion);

            if (descuentoMartes > descuento)
            {
                descuento = descuentoMartes;
            }

            return precio - (precio * descuento);
        }


    }
}
