using ColmenaresApp_PI.Datos.Entidades;
using ColmenaresApp_PI.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ColmenaresApp_PI.Presentacion
{
    public partial class FrmLotesApiario : Form
    {
        private readonly LoteApiarioServicio loteServicio = new LoteApiarioServicio();
        private List<LoteApiario> listaLotes = new List<LoteApiario>();
        private int? idLoteSeleccionado = null;
        private bool actualizandoTabla = false;
        public FrmLotesApiario()
        {
            InitializeComponent();
            dgvLotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLotes.MultiSelect = false;
            dgvLotes.ReadOnly = true;
        }
        // Carga los lotes cuando se abre el formulario.
        private void FrmLotes_Load(object sender, EventArgs e)
        {
            CargarLotes();
        }

        // Obtiene los lotes registrados en la base de datos.
        private void CargarLotes()
        {
            listaLotes = loteServicio.ConsultarLotesApiario(out string mensaje);

            if (!string.IsNullOrEmpty(mensaje))
            {
                MessageBox.Show(
                    mensaje,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MostrarLotes(listaLotes);

            lblMensaje.Text = "Lotes cargados correctamente.";
        }

        // Muestra los lotes recibidos en la tabla.
        private void MostrarLotes(List<LoteApiario> lotes)
        {
            actualizandoTabla = true;

            try
            {
                dgvLotes.DataSource = null;
                dgvLotes.DataSource = lotes;
                dgvLotes.ClearSelection();
            }
            finally
            {
                actualizandoTabla = false;
            }

            idLoteSeleccionado = null;
        }

        // Carga los datos del lote seleccionado en los campos.
        private void dgvLotes_SelectionChanged(object sender, EventArgs e)
        {
            if (actualizandoTabla || dgvLotes.SelectedRows.Count == 0)
                return;

            var lote = dgvLotes.SelectedRows[0].DataBoundItem as LoteApiario;

            if (lote == null)
                return;

            idLoteSeleccionado = lote.IdLoteApiario;

            txtCodigoSector.Text = lote.CodigoSector;
            txtZonaReferencia.Text = lote.ZonaReferencia;
            numCantidadColmenas.Value = lote.CantidadColmenas;

            lblModo.Text = "Editando lote";
            lblMensaje.Text = "Modifique los datos del lote seleccionado.";
        }

        // Filtra los lotes segun el texto ingresado.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();

            var lotesFiltrados = listaLotes
                .Where(l =>
                    l.CodigoSector.ToLower().Contains(busqueda) ||
                    l.ZonaReferencia.ToLower().Contains(busqueda))
                .ToList();

            MostrarLotes(lotesFiltrados);
        }

        // Prepara el formulario para registrar un nuevo lote.
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();

            lblModo.Text = "Nuevo lote";
            txtCodigoSector.Focus();
        }

        // Registra un lote nuevo o actualiza uno existente.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            LoteApiario lote = new LoteApiario
            {
                CodigoSector = txtCodigoSector.Text,
                ZonaReferencia = txtZonaReferencia.Text,
                CantidadColmenas = Convert.ToInt32(numCantidadColmenas.Value)
            };

            bool correcto;
            string mensaje;

            if (idLoteSeleccionado == null)
            {
                correcto = loteServicio.RegistrarLoteApiario(lote, out mensaje);
            }
            else
            {
                lote.IdLoteApiario = idLoteSeleccionado.Value;

                correcto = loteServicio.ActualizarLoteApiario(lote, out mensaje);
            }

            if (!correcto)
            {
                MessageBox.Show(
                    mensaje,
                    "Atencion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            MessageBox.Show(
                mensaje,
                "Guardado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            CargarLotes();
            LimpiarFormulario();
        }

        // Elimina el lote seleccionado.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idLoteSeleccionado == null)
            {
                MessageBox.Show(
                    "Seleccione un lote para eliminar.",
                    "Atencion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar el lote seleccionado?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                bool correcto = loteServicio.EliminarLoteApiario(
                    idLoteSeleccionado.Value, out string mensaje);

                MessageBox.Show(
                    mensaje,
                    correcto ? "Eliminacion" : "Atencion",
                    MessageBoxButtons.OK,
                    correcto ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (correcto)
                {
                    CargarLotes();
                    LimpiarFormulario();
                }
            }
        }

        // Limpia los campos del formulario.
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        // Restablece los campos y la seleccion de la tabla.
        private void LimpiarFormulario()
        {
            idLoteSeleccionado = null;

            dgvLotes.ClearSelection();

            txtCodigoSector.Clear();
            txtZonaReferencia.Clear();

            numCantidadColmenas.Value = 0;

            lblModo.Text = "Nuevo lote";
            lblMensaje.Text = "Ingrese los datos del lote.";

            txtCodigoSector.Focus();
        }
    }
}
