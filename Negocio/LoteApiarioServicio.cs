using System;
using System.Collections.Generic;
using System.Text;
using ColmenaresApp_PI.Datos.Entidades;
using Microsoft.EntityFrameworkCore;
using ColmenaresApp_PI.Datos.Repositorios;
namespace ColmenaresApp_PI.Negocio
{
    /// <summary>
    /// Contiene las reglas de negocio relacionadas
    /// con la administración de lotes de apiarios.
    /// </summary>
    public class LoteApiarioServicio
    {
        // Objeto encargado de realizar las operaciones en la base de datos.
        private readonly LoteApiarioDatos _loteDatos;
        // Inicializa el servicio y crea el acceso a datos.
        public LoteApiarioServicio()
        {
            _loteDatos = new LoteApiarioDatos();
        }
        public bool RegistrarLoteApiario(
    LoteApiario lote, out string mensaje)
        {
            // Elimina espacios innecesarios al inicio y al final.
            lote.CodigoSector = lote.CodigoSector.Trim();
            lote.ZonaReferencia = lote.ZonaReferencia.Trim();

            // Comprueba que el codigo del sector no esté vacío.
            if (string.IsNullOrWhiteSpace(lote.CodigoSector))
            {
                mensaje = "El código del sector es obligatorio.";
                return false;
            }

            // Comprueba que el codigo no supere los 20 caracteres.
            if (lote.CodigoSector.Length > 20)
            {
                mensaje = "El código del sector no puede superar los 20 caracteres.";
                return false;
            }

            // Comprueba que la zona de referencia no este vacia.
            if (string.IsNullOrWhiteSpace(lote.ZonaReferencia))
            {
                mensaje = "La zona de referencia es obligatoria.";
                return false;
            }

            // Comprueba que la zona no supere los 100 caracteres.
            if (lote.ZonaReferencia.Length > 100)
            {
                mensaje = "La zona de referencia no puede superar los 100 caracteres.";
                return false;
            }

            // Comprueba que la cantidad de colmenas sea valida.
            if (lote.CantidadColmenas <= 0)
            {
                mensaje = "La cantidad de colmenas debe ser mayor que cero.";
                return false;
            }

            // Comprueba que otro lote no utilice el mismo codigo.
            if (!CodigoSectorDisponible(lote, out mensaje))
            {
                return false;
            }

            // Envía el lote a la capa Datos para guardarlo en MySQL.
            if (!_loteDatos.InsertarLoteApiario(lote, out mensaje))
            {
                return false;
            }

            mensaje = "Lote registrado correctamente.";
            return true;
        }
        public List<LoteApiario> ConsultarLotesApiario(
    out string mensaje)
        {
            // Solicita a Datos la lista de lotes registrados.
            var lotes = _loteDatos.ConsultarLotesApiario(out mensaje);

            // Devuelve la lista obtenida.
            return lotes;
        }
        /// <summary>
        /// Consulta un lote mediante su identificador.
        /// </summary>
        public LoteApiario? ConsultarLoteApiarioPorId(
            int idLoteApiario, out string mensaje)
        {
            // Comprueba que el identificador sea valido.
            if (idLoteApiario <= 0)
            {
                mensaje = "El identificador del lote no es valido.";
                return null;
            }

            // Busca el lote en la base de datos.
            var lote = _loteDatos.ConsultarLoteApiarioPorId(
                idLoteApiario, out mensaje);

            // Comprueba si el lote existe.
            if (lote == null && string.IsNullOrEmpty(mensaje))
            {
                mensaje = "No se encontro el lote solicitado.";
            }

            return lote;
        }
        /// <summary>
        /// Valida y actualiza la informacion de un lote.
        /// </summary>
        public bool ActualizarLoteApiario(
            LoteApiario lote, out string mensaje)
        {
            // Comprueba que el identificador sea valido.
            if (lote.IdLoteApiario <= 0)
            {
                mensaje = "El identificador del lote no es valido.";
                return false;
            }

            // Elimina espacios innecesarios.
            lote.CodigoSector = lote.CodigoSector.Trim();
            lote.ZonaReferencia = lote.ZonaReferencia.Trim();

            // Comprueba que el codigo del sector no este vacio.
            if (string.IsNullOrWhiteSpace(lote.CodigoSector))
            {
                mensaje = "El codigo del sector es obligatorio.";
                return false;
            }

            // Comprueba la longitud del codigo.
            if (lote.CodigoSector.Length > 20)
            {
                mensaje = "El codigo del sector no puede superar los 20 caracteres.";
                return false;
            }

            // Comprueba que la zona de referencia no este vacia.
            if (string.IsNullOrWhiteSpace(lote.ZonaReferencia))
            {
                mensaje = "La zona de referencia es obligatoria.";
                return false;
            }

            // Comprueba la longitud de la zona.
            if (lote.ZonaReferencia.Length > 100)
            {
                mensaje = "La zona de referencia no puede superar los 100 caracteres.";
                return false;
            }

            // Comprueba que la cantidad de colmenas sea valida.
            if (lote.CantidadColmenas <= 0)
            {
                mensaje = "La cantidad de colmenas debe ser mayor que cero.";
                return false;
            }

            // Comprueba que el lote exista antes de actualizarlo.
            var loteExistente = _loteDatos.ConsultarLoteApiarioPorId(
                lote.IdLoteApiario, out mensaje);

            if (loteExistente == null)
            {
                if (string.IsNullOrEmpty(mensaje))
                {
                    mensaje = "No se encontro el lote que desea actualizar.";
                }

                return false;
            }

            // Comprueba que otro lote no utilice el mismo codigo.
            if (!CodigoSectorDisponible(lote, out mensaje))
            {
                return false;
            }

            // Solicita a Datos actualizar el registro.
            if (!_loteDatos.ActualizarLoteApiario(lote, out mensaje))
            {
                return false;
            }

            mensaje = "Lote actualizado correctamente.";
            return true;
        }
        /// <summary>
        /// Comprueba y elimina un lote mediante su identificador.
        /// </summary>
        public bool EliminarLoteApiario(
            int idLoteApiario, out string mensaje)
        {
            // Comprueba que el identificador sea valido.
            if (idLoteApiario <= 0)
            {
                mensaje = "El identificador del lote no es valido.";
                return false;
            }

            // Comprueba que el lote exista.
            var lote = _loteDatos.ConsultarLoteApiarioPorId(
                idLoteApiario, out mensaje);

            if (lote == null)
            {
                if (string.IsNullOrEmpty(mensaje))
                {
                    mensaje = "No se encontro el lote que desea eliminar.";
                }

                return false;
            }

            // Solicita a Datos eliminar el lote.
            if (!_loteDatos.EliminarLoteApiario(idLoteApiario, out mensaje))
            {
                return false;
            }

            mensaje = "Lote eliminado correctamente.";
            return true;
        }

        // Comprueba que ningun otro lote use el mismo codigo de sector.
        private bool CodigoSectorDisponible(LoteApiario lote, out string mensaje)
        {
            bool existe = _loteDatos.ExisteCodigoSector(
                lote.CodigoSector, lote.IdLoteApiario, out mensaje);

            if (!string.IsNullOrEmpty(mensaje))
            {
                return false;
            }

            if (existe)
            {
                mensaje = "El codigo del sector ya se encuentra registrado.";
                return false;
            }

            return true;
        }
    }
}
