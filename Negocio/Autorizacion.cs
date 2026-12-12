using ColmenaresApp_PI.Datos;

namespace ColmenaresApp_PI.Negocio
{
    /// <summary>
    /// Decide si el rol de la sesión actual puede usar un módulo
    /// y registra los accesos denegados.
    /// </summary>
    public class Autorizacion : IAutorizacion
    {
        private readonly RegistroAccesos registroAccesos = new RegistroAccesos();

        // Compara el rol actual con la lista separada por comas, por ejemplo "CAMPO,INVENTARIO".
        public bool TieneAcceso(string? rolesPermitidos)
        {
            // Un control sin etiqueta de roles es de acceso libre.
            if (string.IsNullOrWhiteSpace(rolesPermitidos))
            {
                return true;
            }

            string codigoRol = SesionActual.CodigoRol ?? string.Empty;

            string[] roles = rolesPermitidos.Split(
                ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            return Array.Exists(roles, r =>
                string.Equals(r, codigoRol, StringComparison.OrdinalIgnoreCase));
        }

        // Envía el evento denegado a la capa Datos junto con el usuario y el rol actual.
        public void RegistrarAccesoDenegado(string recurso, string detalle)
        {
            registroAccesos.RegistrarDenegado(
                SesionActual.Usuario?.UsuarioLogin,
                SesionActual.CodigoRol,
                recurso,
                detalle);
        }
    }
}
