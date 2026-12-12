using System;
using System.Collections.Generic;
using System.Text;

namespace ColmenaresApp_PI.Datos.Entidades
{
    /// <summary>
    /// Representa la tabla lotes_apiario.
    /// Almacena los sectores y la cantidad de colmenas
    /// que pertenecen a cada lote.
    /// </summary>
    public class LoteApiario
    {
        public int IdLoteApiario { get; set; }

        public string CodigoSector { get; set; } = string.Empty;

        public string ZonaReferencia { get; set; } = string.Empty;

        public int CantidadColmenas { get; set; }

        // Un lote puede tener varias colmenas asociadas.
        public ICollection<Colmena> Colmenas { get; set; } = new List<Colmena>();
    }
}
