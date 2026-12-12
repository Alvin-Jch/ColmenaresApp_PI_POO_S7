using System;
using System.Collections.Generic;
using System.Text;
using ColmenaresApp_PI.Datos.Entidades;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ColmenaresApp_PI.Datos.Repositorios
{
    /// <summary>
    /// Se comunica con MySQL mediante Entity Framework
    /// para administrar la tabla colmenas.
    /// </summary>
    public class ColmenaDatos
    {
        // Obtiene todas las colmenas junto con su lote.
        public List<Colmena> Listar(out string mensajeError)
        {
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    mensajeError = string.Empty;
                    return contexto.Colmenas
                        .Include(c => c.LoteApiario)
                        .OrderBy(c => c.CodigoColmena)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                mensajeError = "Error al consultar las colmenas: " + ex.Message;
                return new List<Colmena>();
            }
        }

        // Busca una colmena por su identificador. Devuelve null si no existe.
        public Colmena? ConsultarPorId(int idColmena, out string mensajeError)
        {
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    mensajeError = string.Empty;
                    return contexto.Colmenas
                        .FirstOrDefault(c => c.IdColmena == idColmena);
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return null;
            }
        }

        // Comprueba si otra colmena ya usa el mismo codigo.
        public bool ExisteCodigo(
            string codigoColmena, int idColmena, out string mensajeError)
        {
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    mensajeError = string.Empty;
                    return contexto.Colmenas.Any(c =>
                        c.CodigoColmena == codigoColmena &&
                        c.IdColmena != idColmena);
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }

        // Registra una nueva colmena. Devuelve true si se guarda correctamente.
        public bool Registrar(Colmena colmena, out string mensajeError)
        {
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    contexto.Colmenas.Add(colmena);
                    contexto.SaveChanges();
                    mensajeError = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensajeError = "Error al insertar la colmena en la base de datos: " + ex.Message;
                return false;
            }
        }

        // Actualiza los datos de una colmena existente.
        public bool Actualizar(Colmena colmena, out string mensajeError)
        {
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    var colmenaExistente = contexto.Colmenas
                        .FirstOrDefault(c => c.IdColmena == colmena.IdColmena);

                    if (colmenaExistente == null)
                    {
                        mensajeError = "La colmena que intenta actualizar no existe.";
                        return false;
                    }

                    colmenaExistente.CodigoColmena = colmena.CodigoColmena;
                    colmenaExistente.TipoFloracionPredominante = colmena.TipoFloracionPredominante;
                    colmenaExistente.EstadoOperativo = colmena.EstadoOperativo;
                    colmenaExistente.IdLoteApiario = colmena.IdLoteApiario;

                    contexto.SaveChanges();

                    mensajeError = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }

        // Elimina una colmena mediante su identificador.
        public bool Eliminar(int idColmena, out string mensajeError)
        {
            try
            {
                using (var contexto = ConexionBD.CrearContexto())
                {
                    var colmena = contexto.Colmenas
                        .FirstOrDefault(c => c.IdColmena == idColmena);

                    if (colmena == null)
                    {
                        mensajeError = "La colmena que intenta eliminar no existe.";
                        return false;
                    }

                    contexto.Colmenas.Remove(colmena);
                    contexto.SaveChanges();

                    mensajeError = string.Empty;
                    return true;
                }
            }
            catch (DbUpdateException)
            {
                // La base rechaza el borrado si hay reinas o mantenimientos asociados.
                mensajeError = "No se puede eliminar la colmena porque tiene registros asociados.";
                return false;
            }
            catch (Exception ex)
            {
                mensajeError = ex.Message;
                return false;
            }
        }
    }
}
