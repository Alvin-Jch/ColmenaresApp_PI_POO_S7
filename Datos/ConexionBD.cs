using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ColmenaresApp_PI.Datos
{
    /// <summary>
    /// Esta clase se encarga de manejar la conexión a la base de datos
    /// MySQL utilizando Entity Framework Core. Proporciona métodos para 
    /// crear un contexto 
    /// de base de datos y probar la conexión a la base de datos.
    /// </summary>
    public class ConexionBD
    {
        public const string cn = "Server=localhost;Port=3306;Database=db_colmenares_la_perla;User=colmenares_app;Password=Administrador32@JuniOr;";
        public static ColmenaresBDContext CrearContexto()
        {
            var opciones = new DbContextOptionsBuilder<ColmenaresBDContext>();
            // Configura la cadena de conexión y el proveedor de base de datos MySQL
            opciones.UseMySql(cn, ServerVersion.AutoDetect(cn));

            return new ColmenaresBDContext(opciones.Options);
        }
        // devuelve true si se puede conectar a la base de datos, false en caso contrario
        public static bool ProbarConexion()
        {
            using (var contexto = CrearContexto())
            {
                return contexto.Database.CanConnect();
            }
        }
    }
}