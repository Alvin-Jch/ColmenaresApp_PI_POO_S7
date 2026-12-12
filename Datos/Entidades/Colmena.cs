using System;
using System.Collections.Generic;
using System.Text;

namespace ColmenaresApp_PI.Datos.Entidades
{
    /// <summary>
    /// Representa la tabla colmenas.
    /// Almacena la información de cada colmena en el apiario.
    /// </summary>
    public class Colmena
    {
        public int IdColmena { get; set; }
        public string CodigoColmena { get; set; } = string.Empty;
        public string TipoFloracionPredominante { get; set; } = string.Empty;
        // Valores permitidos: ACTIVA, EN_TRATAMIENTO,
        // ENJAMBRADA e INACTIVA.
        public string EstadoOperativo { get; set; } = "ACTIVA";
        // Clave foránea que identifica el lote al que pertenece.
        public int IdLoteApiario { get; set; }
        // Propiedad de navegación hacia el lote correspondiente.
        public LoteApiario LoteApiario { get; set; } = null!;
    }
}