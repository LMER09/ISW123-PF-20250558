using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // IComparable: permite ordenar los boletos por fecha de venta
    public class Boleto : IComparable<Boleto>
    {
        public int Id { get; set; }
        public int FuncionId { get; set; }
        public int AsientoId { get; set; }
        public TipoCliente TipoCliente { get; set; }
        public decimal Precio {  get; set; }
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
        public int CompareTo (Boleto otroBoleto)
        {
         return FechaVenta.CompareTo(otroBoleto.FechaVenta);
        }
    }
}
