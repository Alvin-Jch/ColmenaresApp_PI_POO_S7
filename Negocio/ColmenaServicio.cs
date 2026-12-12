using System;
using System.Collections.Generic;
using System.Text;
using ColmenaresApp_PI.Datos.Entidades;
using ColmenaresApp_PI.Datos.Repositorios;

namespace ColmenaresApp_PI.Negocio
{
    /// <summary>
    /// Contiene las reglas de negocio relacionadas
    /// con la administracion de colmenas.
    /// </summary>
    public class ColmenaServicio
    {
        // Estados operativos permitidos por la base de datos.
        public static readonly string[] EstadosOperativos =
            { "ACTIVA", "EN_TRATAMIENTO", "ENJAMBRADA", "INACTIVA" };

        // Objeto encargado de realizar las operaciones en la base de datos.
        private readonly ColmenaDatos _colmenaDatos;

        // Inicializa el servicio y crea el acceso a datos.
        public ColmenaServicio()
        {
            _colmenaDatos = new ColmenaDatos();
        }

        public List<Colmena> Listar(out string mensaje)
        {
            // Solicita a Datos la lista de colmenas registradas.
            return _colmenaDatos.Listar(out mensaje);
        }

        public bool Registrar(Colmena colmena, out string mensaje)
        {
            if (!ValidarDatos(colmena, out mensaje))
            {
                return false;
            }

            // Envia la colmena a la capa Datos para guardarla en MySQL.
            if (!_colmenaDatos.Registrar(colmena, out mensaje))
            {
                return false;
            }

            mensaje = "Colmena registrada correctamente.";
            return true;
        }

        public bool Actualizar(Colmena colmena, out string mensaje)
        {
            // Comprueba que el identificador sea valido.
            if (colmena.IdColmena <= 0)
            {
                mensaje = "El identificador de la colmena no es valido.";
                return false;
            }

            if (!ValidarDatos(colmena, out mensaje))
            {
                return false;
            }

            // Solicita a Datos actualizar el registro.
            if (!_colmenaDatos.Actualizar(colmena, out mensaje))
            {
                return false;
            }

            mensaje = "Colmena actualizada correctamente.";
            return true;
        }

        public bool Eliminar(int idColmena, out string mensaje)
        {
            // Comprueba que el identificador sea valido.
            if (idColmena <= 0)
            {
                mensaje = "El identificador de la colmena no es valido.";
                return false;
            }

            // Comprueba que la colmena exista antes de eliminarla.
            var colmena = _colmenaDatos.ConsultarPorId(idColmena, out mensaje);

            if (colmena == null)
            {
                if (string.IsNullOrEmpty(mensaje))
                {
                    mensaje = "No se encontro la colmena que desea eliminar.";
                }

                return false;
            }

            // Solicita a Datos eliminar la colmena.
            if (!_colmenaDatos.Eliminar(idColmena, out mensaje))
            {
                return false;
            }

            mensaje = "Colmena eliminada correctamente.";
            return true;
        }

        // Limpia los espacios y comprueba que los datos y el codigo de la colmena sean validos.
        private bool ValidarDatos(Colmena colmena, out string mensaje)
        {
            // Elimina espacios innecesarios al inicio y al final.
            colmena.CodigoColmena = colmena.CodigoColmena.Trim();
            colmena.TipoFloracionPredominante = colmena.TipoFloracionPredominante.Trim();

            if (string.IsNullOrWhiteSpace(colmena.CodigoColmena))
            {
                mensaje = "El codigo de la colmena es obligatorio.";
                return false;
            }

            if (colmena.CodigoColmena.Length > 20)
            {
                mensaje = "El codigo de la colmena no puede superar los 20 caracteres.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(colmena.TipoFloracionPredominante))
            {
                mensaje = "El tipo de floracion predominante es obligatorio.";
                return false;
            }

            if (colmena.TipoFloracionPredominante.Length > 60)
            {
                mensaje = "El tipo de floracion no puede superar los 60 caracteres.";
                return false;
            }

            if (!Array.Exists(EstadosOperativos, e => e == colmena.EstadoOperativo))
            {
                mensaje = "Seleccione un estado operativo valido.";
                return false;
            }

            if (colmena.IdLoteApiario <= 0)
            {
                mensaje = "Seleccione el lote al que pertenece la colmena.";
                return false;
            }

            // Comprueba que otra colmena no utilice el mismo codigo.
            bool existe = _colmenaDatos.ExisteCodigo(
                colmena.CodigoColmena, colmena.IdColmena, out mensaje);

            if (!string.IsNullOrEmpty(mensaje))
            {
                return false;
            }

            if (existe)
            {
                mensaje = "El codigo de la colmena ya se encuentra registrado.";
                return false;
            }

            return true;
        }
    }
}
