using System;

namespace Cine_Centro_Comercial_Datos.Modelos
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public RolEmpleado Rol { get; set; }

        public Empleado() { }

        public Empleado(int id, string nombre, string usuario, string clave, RolEmpleado rol)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Usuario = usuario;
            this.Clave = clave;
            this.Rol = rol;
        }
    }
}