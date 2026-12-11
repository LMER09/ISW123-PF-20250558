using System;

namespace Cine_Centro_Comercial_Negocio.Servicios
{
    // Requisito: Excepcion propia, el asiento ya esta vendido
    public class AsientoOcupadoException : Exception
    {
        public int AsientoId { get; set; }

        public AsientoOcupadoException(int asientoId)
            : base("El asiento " + asientoId + " ya esta ocupado en esta funcion.")
        {
            this.AsientoId = asientoId;
        }
    }
}
