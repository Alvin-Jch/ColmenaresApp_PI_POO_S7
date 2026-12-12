using Microsoft.EntityFrameworkCore;

namespace ColmenaresApp_PI.Datos
{
    /// <summary>
    /// Guarda los accesos denegados en un archivo de texto
    /// y en la tabla registro_accesos_denegados de MySQL.
    /// </summary>
    public class RegistroAccesos
    {
        public void RegistrarDenegado(
            string? usuarioLogin, string? codigoRol, string recurso, string detalle)
        {
            string equipo = Environment.MachineName;

            // Escribe el evento en Logs/accesos_denegados.log junto al ejecutable.
            try
            {
                string carpeta = Path.Combine(AppContext.BaseDirectory, "Logs");
                Directory.CreateDirectory(carpeta);

                string linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | usuario={usuarioLogin} | " +
                    $"rol={codigoRol} | recurso={recurso} | detalle={detalle} | equipo={equipo}";

                File.AppendAllText(
                    Path.Combine(carpeta, "accesos_denegados.log"),
                    linea + Environment.NewLine);
            }
            catch (Exception)
            {
                // El registro nunca debe interrumpir el funcionamiento de la aplicación.
            }

            // Guarda el mismo evento en la tabla de MySQL.
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    contexto.Database.ExecuteSqlInterpolated(
                        $@"INSERT INTO registro_accesos_denegados
                           (usuario_login, codigo_rol, recurso, detalle, equipo)
                           VALUES ({usuarioLogin}, {codigoRol}, {recurso}, {detalle}, {equipo})");
                }
            }
            catch (Exception)
            {
                // Si la base no responde, el archivo .log ya conserva el evento.
            }
        }
    }
}
