using System;
using System.Collections.Generic;
using System.Text;

namespace ColmenaresApp_PI.Datos.Entidades
{
    /// <summary>
    /// Representa a un usuario de la tabla usuarios de la base de datos.   
    /// tiene la informacion de acceso y rol asignado al usuario.
    /// </summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string UsuarioLogin { get; set; } = string.Empty;
        // Almacena el hash SHA-256 de la contraseña, no la clave original.
        public string ClaveHash { get; set; } = string.Empty;
        // VARBINARY(255): almacena el teléfono cifrado mediante AES.
        public byte[]? TelefonoEncriptado { get; set; }
        public int IdRol { get; set; }
        // La base de datos utiliza los valores ACTIVO e INACTIVO.
        public string Estado { get; set; } = "ACTIVO";
        // Propiedad de navegación hacia el rol asignado al usuario.
        public Rol Rol { get; set; } = null!;
    }
}