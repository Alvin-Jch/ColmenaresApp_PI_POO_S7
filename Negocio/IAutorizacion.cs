namespace ColmenaresApp_PI.Negocio
{
    /// <summary>
    /// Define las operaciones de autorización del sistema.
    /// Centraliza la validación de roles para no repetirla en los formularios.
    /// </summary>
    public interface IAutorizacion
    {
        // Indica si el rol de la sesión actual está en la lista de roles permitidos.
        bool TieneAcceso(string? rolesPermitidos);

        // Guarda en el log un intento de acceso que fue denegado.
        void RegistrarAccesoDenegado(string recurso, string detalle);
    }
}
