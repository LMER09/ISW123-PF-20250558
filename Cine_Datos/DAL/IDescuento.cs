using Cine_Centro_Comercial_Datos.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cine_Centro_Comercial_Datos.DAL
{
    // Requisito: interfaz propia.
    // Contracto para recibir un descuento
    public interface IDescuento
    {
        decimal PorcentajeDescuento(TipoCliente tipo);
    }
}
