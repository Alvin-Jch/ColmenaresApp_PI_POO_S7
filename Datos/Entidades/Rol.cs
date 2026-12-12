using System;
using System.Collections.Generic;
using System.Text;

namespace ColmenaresApp_PI.Datos.Entidades
{
    public class Rol
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; } = string.Empty;
        // es nullable por que codigo_rol permite NULL
        public string? CodigoRol { get; set; }
        public string DescripcionRol { get; set; } = string.Empty;
        // un rol puede tener muchos usuarios.
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}

