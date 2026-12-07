using System;
namespace Cine_Centro_Comercial_Datos.Modelos
{
    // Hija de Sala: cubre las salas Normal y 3D
    public class SalaNormal : Sala
    {
        public SalaNormal()
        {
            Tipo = TipoSala.Normal;
        }

        public SalaNormal (int id, string nombre, TipoSala tipo, int filas, int asientosPorfilas)
            : base(id, nombre, tipo, filas, asientosPorfilas) { }

        public override string Descripcion()
        {
            if (Tipo == TipoSala.TresD)
            {
                return "Sala 3D con lentes incluidos";
            }
            return "Sala Estandar";
        }

    }
}
