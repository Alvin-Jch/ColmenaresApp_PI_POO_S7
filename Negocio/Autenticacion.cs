using ColmenaresApp_PI.Datos;
using ColmenaresApp_PI.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ColmenaresApp_PI.Negocio
{
    public class Autenticacion
    {
        public Usuario? Autenticar(string usuariologin, string clave)
        {
            using (var contexto = ConexionBD.CrearContexto())
            {
                // Busca al usuario e incluye la información de su rol.
                var usuario = contexto.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefault(u => u.UsuarioLogin == usuariologin);

                // Rechaza usuarios inexistentes o cuentas inactivas.
                if (usuario == null || usuario.Estado != "ACTIVO")
                {
                    return null;
                }

                // Calcula el hash SHA-256 de la contraseña ingresada.
                byte[] claveBytes = Encoding.UTF8.GetBytes(clave);
                byte[] hashCalculado = SHA256.HashData(claveBytes);

                try
                {
                    // Convierte el hash almacenado desde formato hexadecimal.
                    byte[] hashAlmacenado = Convert.FromHexString(usuario.ClaveHash);

                    // Compara ambos hashes de forma segura.
                    if (!CryptographicOperations.FixedTimeEquals(
                        hashCalculado, hashAlmacenado))
                    {
                        return null;
                    }
                }
                catch (FormatException)
                {
                    // Rechaza registros cuyo hash tenga un formato invalido.
                    return null;
                }

                // Guarda el usuario y su rol como sesion activa.
                SesionActual.Iniciar(usuario);

                return usuario;
            }
        }
    }
}