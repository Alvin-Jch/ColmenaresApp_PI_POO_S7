using System;
using System.Collections.Generic;
using System.Text;
using ColmenaresApp_PI.Datos.Entidades;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ColmenaresApp_PI.Datos.Repositorios
{
    public class LoteApiarioDatos
    {
        //Registra un nuevo lote en la base de datos. Devuelve true si se inserta correctamente, false en caso contrario.
        public bool InsertarLoteApiario(LoteApiario lote, out string mensajeError)
        {
            try
            {
                //Crea el contexto para comunicarse con la base de datos y agrega el lote a la tabla LotesApiario.
                using (var contexto = ConexionBD.CrearContexto())
                {
                    //Agrega y guarda el lote en la base de datos.
                    contexto.LotesApiario.Add(lote);
                    contexto.SaveChanges();
                    mensajeError = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Manejar la excepción según sea necesario
                mensajeError = "Error al insertar el lote en la base de datos: " + ex.Message;
                return false;
            }
        }
        public List<LoteApiario> ConsultarLotesApiario(out string mensajeError)
        {
            try
            {
                // Crea el contexto para comunicarse con MySQL.
                using (var contexto = ConexionBD.CrearContexto())
                {
                    // Obtiene todos los lotes registrados.
                    mensajeError = string.Empty;
                    return contexto.LotesApiario
                        .OrderBy(l => l.CodigoSector)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                // Informa el error y devuelve una lista vacía.
                Console.WriteLine($"Error al consultar los lotes: {ex.Message}");
                mensajeError = "Error al consultar los lotes: " + ex.Message;
                return new List<LoteApiario>();
            }
        }
        /// <summary>
        /// Consulta un lote específico mediante su identificador.
        /// Devuelve el lote encontrado o null si no existe.
        /// </summary>
        public LoteApiario? ConsultarLoteApiarioPorId(
            int idLoteApiario, out string mensajeError)
        {
            try
            {
                // Crea el contexto para comunicarse con MySQL.
                using (var contexto = ConexionBD.CrearContexto())
                {
                    // Busca el lote cuyo identificador coincida.
                    var lote = contexto.LotesApiario
                        .FirstOrDefault(l => l.IdLoteApiario == idLoteApiario);

                    mensajeError = string.Empty;

                    // Devuelve el lote encontrado o null.
                    return lote;
                }
            }
            catch (Exception ex)
            {
                // Devuelve el error a la capa de Negocio.
                mensajeError = ex.Message;
                return null;
            }
        }
        // Comprueba si otro lote ya usa el mismo codigo de sector.
        public bool ExisteCodigoSector(
            string codigoSector, int idLoteApiario, out string mensajeError)
        {
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    mensajeError = string.Empty;
                    return contexto.LotesApiario.Any(l =>
                        l.CodigoSector == codigoSector &&
                        l.IdLoteApiario != idLoteApiario);
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }
        /// <summary>
        /// Actualiza la información de un lote existente.
        /// Devuelve true si se actualiza correctamente.
        /// </summary>
        public bool ActualizarLoteApiario(
            LoteApiario lote, out string mensajeError)
        {
            try
            {
                // Crea el contexto para comunicarse con MySQL.
                using (var contexto = ConexionBD.CrearContexto())
                {
                    // Busca el lote que se desea actualizar.
                    var loteExistente = contexto.LotesApiario
                        .FirstOrDefault(l =>
                            l.IdLoteApiario == lote.IdLoteApiario);

                    // Comprueba si el lote existe.
                    if (loteExistente == null)
                    {
                        mensajeError = "El lote que intenta actualizar no existe.";
                        return false;
                    }

                    // Actualiza los datos del lote encontrado.
                    loteExistente.CodigoSector = lote.CodigoSector;
                    loteExistente.ZonaReferencia = lote.ZonaReferencia;
                    loteExistente.CantidadColmenas = lote.CantidadColmenas;

                    // Guarda los cambios en MySQL.
                    contexto.SaveChanges();

                    mensajeError = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                // Devuelve el error a la capa de Negocio.
                mensajeError = ex.Message;
                return false;
            }
        }
        /// <summary>
        /// Elimina un lote de la base de datos mediante su identificador.
        /// Devuelve true si se elimina correctamente.
        /// </summary>
        public bool EliminarLoteApiario(
            int idLoteApiario, out string mensajeError)
        {
            try
            {
                // Crea el contexto para comunicarse con MySQL.
                using (var contexto = ConexionBD.CrearContexto())
                {
                    // Busca el lote que se desea eliminar.
                    var lote = contexto.LotesApiario
                        .FirstOrDefault(l =>
                            l.IdLoteApiario == idLoteApiario);

                    // Comprueba si el lote existe.
                    if (lote == null)
                    {
                        mensajeError = "El lote que intenta eliminar no existe.";
                        return false;
                    }

                    // Marca el lote para su eliminación.
                    contexto.LotesApiario.Remove(lote);

                    // Ejecuta la eliminación en MySQL.
                    contexto.SaveChanges();

                    mensajeError = string.Empty;
                    return true;
                }
            }
            catch (DbUpdateException)
            {
                // La base rechaza el borrado si el lote tiene colmenas asociadas.
                mensajeError = "No se puede eliminar el lote porque tiene colmenas asociadas.";
                return false;
            }
            catch (Exception ex)
            {
                // Devuelve el error a la capa de Negocio.
                mensajeError = ex.Message;
                return false;
            }
        }
    }
}
