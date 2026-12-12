using ColmenaresApp_PI.Datos.Entidades;

namespace ColmenaresApp_PI.Negocio
{
    /// <summary>
    /// Guarda en memoria el usuario autenticado y su rol
    /// para que la capa de presentación pueda consultarlos.
    /// </summary>
    public static class SesionActual
    {
        // Usuario que inició sesión. Es null si nadie se ha autenticado.
        public static Usuario? Usuario { get; private set; }

        // Código corto del rol del usuario (CAMPO, INVENTARIO, ENVASADO).
        public static string? CodigoRol => Usuario?.Rol?.CodigoRol;

        // Registra el usuario autenticado como sesión activa.
        public static void Iniciar(Usuario usuario)
        {
            Usuario = usuario;
        }

        // Elimina la sesión activa.
        public static void Cerrar()
        {
            Usuario = null;
        }
    }
}
