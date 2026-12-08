using Cine_Centro_Comercial_Datos.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // IComparable ordena por fecha de venta;
    // IDescuento da el descuento del cliente.
    public class Boleto : IComparable<Boleto>, IDescuento
    {
        [ColumnaAtributo("Boleto")]
        public int Id { get; set; }

        [ColumnaAtributo("Funcion")]
        public int FuncionId { get; set; }

        [ColumnaAtributo("Asiento")]
        public int AsientoId { get; set; }

        [ColumnaAtributo("Cliente")]
        public TipoCliente TipoCliente { get; set; }

        [ColumnaAtributo("Precio")]
        public decimal Precio {  get; set; }

        [ColumnaAtributo("Fecha")]
        public DateTime FechaVenta { get; set; }

        public Boleto()
        {
            FechaVenta = DateTime.Now;
        }
        public Boleto (int funcionId, int asientoId, TipoCliente tipoCliente, decimal precio)
        {
            this.FuncionId = funcionId;
            this.AsientoId = asientoId;
            this.TipoCliente = tipoCliente;
            this.Precio = precio;
            this.FechaVenta = DateTime.Now;
        }
        // Compara este boleto con otro por la fecha de venta
        public int CompareTo (Boleto? otroBoleto)
        {
         return FechaVenta.CompareTo(otroBoleto.FechaVenta);
        }

        // Menores y tercera edad tienen 30%, los adultos no tienen descuento
        public decimal PorcentajeDescuento()
        {
            decimal porcentaje = 0;
            if (TipoCliente == TipoCliente.Menores || TipoCliente == TipoCliente.TerceraEdad)
            {
                porcentaje = 0.30m;
            }
            return porcentaje;
        }
    }
}
