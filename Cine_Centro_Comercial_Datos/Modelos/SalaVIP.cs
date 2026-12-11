using System;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    // Hija de Sala: sala VIP
    public class SalaVIP : Sala
    {
        public SalaVIP()
        {
            Tipo = TipoSala.VIP;
        }
        public SalaVIP (int id, string nombre, int filas, int asientosPorfilas)
            : base(id,nombre,TipoSala.VIP, filas, asientosPorfilas) { }

        public override string Descripcion()
        {
            return "Sala VIP con sillas reclinables";
        }

    }
}
