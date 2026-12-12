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
    public partial class FrmColmenas : Form
    {
        private readonly ColmenaServicio colmenaServicio = new ColmenaServicio();
        private readonly LoteApiarioServicio loteServicio = new LoteApiarioServicio();
        private List<Colmena> listaColmenas = new List<Colmena>();
        private int? idColmenaSeleccionada = null;
        private bool actualizandoTabla = false;
        public FrmColmenas()
        {
            InitializeComponent();
        }

        // Carga las listas desplegables y las colmenas cuando se abre el formulario.
        private void FrmColmenas_Load(object sender, EventArgs e)
        {
            CargarListas();
            CargarColmenas();
        }

        // Llena las listas desplegables de estado operativo y de lotes.
        private void CargarListas()
        {
            cboEstadoOperativo.DataSource = ColmenaServicio.EstadosOperativos;

            cboLote.DisplayMember = "CodigoSector";
            cboLote.ValueMember = "IdLoteApiario";
            cboLote.DataSource = loteServicio.ConsultarLotesApiario(out string mensaje);
            cboLote.SelectedIndex = -1;

            if (!string.IsNullOrEmpty(mensaje))
            {
                MessageBox.Show(
                    mensaje,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Obtiene las colmenas registradas en la base de datos.
        private void CargarColmenas()
        {
            listaColmenas = colmenaServicio.Listar(out string mensaje);

            if (!string.IsNullOrEmpty(mensaje))
            {
                MessageBox.Show(
                    mensaje,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MostrarColmenas(listaColmenas);

            lblMensaje.Text = "Colmenas cargadas correctamente.";
        }

        // Muestra las colmenas recibidas en la tabla.
        private void MostrarColmenas(List<Colmena> colmenas)
        {
            actualizandoTabla = true;

            try
            {
                dgvColmenas.DataSource = null;
                dgvColmenas.DataSource = colmenas;
                dgvColmenas.ClearSelection();
            }
            finally
            {
                actualizandoTabla = false;
            }

            idColmenaSeleccionada = null;
        }

        // Muestra el codigo del sector del lote en la columna Lote.
        private void dgvColmenas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvColmenas.Columns[e.ColumnIndex] != colLote)
                return;

            var colmena = dgvColmenas.Rows[e.RowIndex].DataBoundItem as Colmena;

            if (colmena != null)
                e.Value = colmena.LoteApiario.CodigoSector;
        }

        // Carga los datos de la colmena seleccionada en los campos.
        private void dgvColmenas_SelectionChanged(object sender, EventArgs e)
        {
            if (actualizandoTabla || dgvColmenas.SelectedRows.Count == 0)
                return;

            var colmena = dgvColmenas.SelectedRows[0].DataBoundItem as Colmena;

            if (colmena == null)
                return;

            idColmenaSeleccionada = colmena.IdColmena;

            txtCodigoColmena.Text = colmena.CodigoColmena;
            txtTipoFloracion.Text = colmena.TipoFloracionPredominante;
            cboEstadoOperativo.SelectedItem = colmena.EstadoOperativo;
            cboLote.SelectedValue = colmena.IdLoteApiario;

            lblModo.Text = "Editando colmena";
            lblMensaje.Text = "Modifique los datos de la colmena seleccionada.";
        }

        // Filtra las colmenas segun el texto ingresado.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();

            var colmenasFiltradas = listaColmenas
                .Where(c =>
                    c.CodigoColmena.ToLower().Contains(busqueda) ||
                    c.TipoFloracionPredominante.ToLower().Contains(busqueda) ||
                    c.LoteApiario.CodigoSector.ToLower().Contains(busqueda))
                .ToList();

            MostrarColmenas(colmenasFiltradas);
        }

        // Prepara el formulario para registrar una nueva colmena.
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();

            lblModo.Text = "Nueva colmena";
            txtCodigoColmena.Focus();
        }

        // Registra una colmena nueva o actualiza una existente.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Colmena colmena = new Colmena
            {
                CodigoColmena = txtCodigoColmena.Text,
                TipoFloracionPredominante = txtTipoFloracion.Text,
                EstadoOperativo = cboEstadoOperativo.SelectedItem?.ToString() ?? string.Empty,
                IdLoteApiario = cboLote.SelectedValue == null
                    ? 0
                    : Convert.ToInt32(cboLote.SelectedValue)
            };

            bool correcto;
            string mensaje;

            if (idColmenaSeleccionada == null)
            {
                correcto = colmenaServicio.Registrar(colmena, out mensaje);
            }
            else
            {
                colmena.IdColmena = idColmenaSeleccionada.Value;

                correcto = colmenaServicio.Actualizar(colmena, out mensaje);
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

            CargarColmenas();
            LimpiarFormulario();
        }

        // Elimina la colmena seleccionada.
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idColmenaSeleccionada == null)
            {
                MessageBox.Show(
                    "Seleccione una colmena para eliminar.",
                    "Atencion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar la colmena seleccionada?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                bool correcto = colmenaServicio.Eliminar(
                    idColmenaSeleccionada.Value, out string mensaje);

                MessageBox.Show(
                    mensaje,
                    correcto ? "Eliminacion" : "Atencion",
                    MessageBoxButtons.OK,
                    correcto ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (correcto)
                {
                    CargarColmenas();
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
            idColmenaSeleccionada = null;

            dgvColmenas.ClearSelection();

            txtCodigoColmena.Clear();
            txtTipoFloracion.Clear();

            cboEstadoOperativo.SelectedIndex = 0;
            cboLote.SelectedIndex = -1;

            lblModo.Text = "Nueva colmena";
            lblMensaje.Text = "Ingrese los datos de la colmena.";

            txtCodigoColmena.Focus();
        }
    }
}
