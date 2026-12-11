using System;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // // Requisito: IComparable ordena por fecha de venta
    public class Boleto : IComparable<Boleto>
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
        public int CompareTo(Boleto? otroBoleto)
        {
            if (otroBoleto == null)
            {
                return 1;
            }
            return FechaVenta.CompareTo(otroBoleto.FechaVenta);
        }
    }
}
