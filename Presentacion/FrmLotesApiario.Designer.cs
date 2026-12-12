namespace ColmenaresApp_PI.Presentacion
{
    partial class FrmLotesApiario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlListado = new Panel();
            dgvLotes = new DataGridView();
            pnlBusqueda = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            pnlFormulario = new Panel();
            flujoFormulario = new FlowLayoutPanel();
            lblTituloFormulario = new Label();
            lblModo = new Label();
            lblCodigoSector = new Label();
            txtCodigoSector = new TextBox();
            lblZonaReferencia = new Label();
            txtZonaReferencia = new TextBox();
            lblCantidadColmenas = new Label();
            numCantidadColmenas = new NumericUpDown();
            filaUno = new FlowLayoutPanel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            filaDos = new FlowLayoutPanel();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            lblMensaje = new Label();
            pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLotes).BeginInit();
            pnlBusqueda.SuspendLayout();
            pnlFormulario.SuspendLayout();
            flujoFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidadColmenas).BeginInit();
            filaUno.SuspendLayout();
            filaDos.SuspendLayout();
            SuspendLayout();
            // 
            // pnlListado
            // 
            pnlListado.Controls.Add(dgvLotes);
            pnlListado.Controls.Add(pnlBusqueda);
            pnlListado.Dock = DockStyle.Fill;
            pnlListado.Location = new Point(18, 21);
            pnlListado.Margin = new Padding(3, 4, 3, 4);
            pnlListado.Name = "pnlListado";
            pnlListado.Padding = new Padding(0, 0, 18, 0);
            pnlListado.Size = new Size(632, 635);
            pnlListado.TabIndex = 0;
            // 
            // dgvLotes
            // 
            dgvLotes.AccessibleName = "Lista de lotes de apiario";
            dgvLotes.AllowUserToAddRows = false;
            dgvLotes.AllowUserToDeleteRows = false;
            dgvLotes.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 251, 240);
            dgvLotes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLotes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLotes.BackgroundColor = Color.White;
            dgvLotes.BorderStyle = BorderStyle.None;
            dgvLotes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(74, 50, 22);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(74, 50, 22);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLotes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLotes.ColumnHeadersHeight = 38;
            dgvLotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(43, 33, 24);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(242, 169, 0);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(43, 33, 24);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLotes.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLotes.Dock = DockStyle.Fill;
            dgvLotes.EnableHeadersVisualStyles = false;
            dgvLotes.GridColor = Color.FromArgb(234, 223, 200);
            dgvLotes.Location = new Point(0, 67);
            dgvLotes.Margin = new Padding(3, 4, 3, 4);
            dgvLotes.MultiSelect = false;
            dgvLotes.Name = "dgvLotes";
            dgvLotes.ReadOnly = true;
            dgvLotes.RowHeadersVisible = false;
            dgvLotes.RowHeadersWidth = 51;
            dgvLotes.RowTemplate.Height = 34;
            dgvLotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLotes.Size = new Size(614, 568);
            dgvLotes.TabIndex = 1;
            dgvLotes.SelectionChanged += dgvLotes_SelectionChanged;
            // 
            // pnlBusqueda
            // 
            pnlBusqueda.Controls.Add(lblBuscar);
            pnlBusqueda.Controls.Add(txtBuscar);
            pnlBusqueda.Dock = DockStyle.Top;
            pnlBusqueda.Location = new Point(0, 0);
            pnlBusqueda.Margin = new Padding(3, 4, 3, 4);
            pnlBusqueda.Name = "pnlBusqueda";
            pnlBusqueda.Size = new Size(614, 67);
            pnlBusqueda.TabIndex = 0;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBuscar.ForeColor = Color.FromArgb(43, 33, 24);
            lblBuscar.Location = new Point(0, 20);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(68, 23);
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "&Buscar:";
            // 
            // txtBuscar
            // 
            txtBuscar.AccessibleName = "Buscar";
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Font = new Font("Segoe UI", 10.5F);
            txtBuscar.Location = new Point(80, 15);
            txtBuscar.Margin = new Padding(3, 4, 3, 4);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(365, 31);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // pnlFormulario
            // 
            pnlFormulario.BackColor = Color.White;
            pnlFormulario.Controls.Add(flujoFormulario);
            pnlFormulario.Dock = DockStyle.Right;
            pnlFormulario.Location = new Point(650, 21);
            pnlFormulario.Margin = new Padding(3, 4, 3, 4);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Padding = new Padding(27, 32, 27, 32);
            pnlFormulario.Size = new Size(446, 635);
            pnlFormulario.TabIndex = 1;
            // 
            // flujoFormulario
            // 
            flujoFormulario.AutoScroll = true;
            flujoFormulario.Controls.Add(lblTituloFormulario);
            flujoFormulario.Controls.Add(lblModo);
            flujoFormulario.Controls.Add(lblCodigoSector);
            flujoFormulario.Controls.Add(txtCodigoSector);
            flujoFormulario.Controls.Add(lblZonaReferencia);
            flujoFormulario.Controls.Add(txtZonaReferencia);
            flujoFormulario.Controls.Add(lblCantidadColmenas);
            flujoFormulario.Controls.Add(numCantidadColmenas);
            flujoFormulario.Controls.Add(filaUno);
            flujoFormulario.Controls.Add(filaDos);
            flujoFormulario.Controls.Add(lblMensaje);
            flujoFormulario.Dock = DockStyle.Fill;
            flujoFormulario.FlowDirection = FlowDirection.TopDown;
            flujoFormulario.Location = new Point(27, 32);
            flujoFormulario.Margin = new Padding(3, 4, 3, 4);
            flujoFormulario.Name = "flujoFormulario";
            flujoFormulario.Size = new Size(392, 571);
            flujoFormulario.TabIndex = 0;
            flujoFormulario.WrapContents = false;
            // 
            // lblTituloFormulario
            // 
            lblTituloFormulario.AutoSize = true;
            lblTituloFormulario.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTituloFormulario.ForeColor = Color.FromArgb(74, 50, 22);
            lblTituloFormulario.Location = new Point(0, 0);
            lblTituloFormulario.Margin = new Padding(0, 0, 0, 3);
            lblTituloFormulario.Name = "lblTituloFormulario";
            lblTituloFormulario.Size = new Size(178, 35);
            lblTituloFormulario.TabIndex = 0;
            lblTituloFormulario.Text = "Datos del lote";
            // 
            // lblModo
            // 
            lblModo.AutoSize = true;
            lblModo.Font = new Font("Segoe UI", 10F);
            lblModo.ForeColor = Color.FromArgb(122, 106, 85);
            lblModo.Location = new Point(0, 38);
            lblModo.Margin = new Padding(0, 0, 0, 8);
            lblModo.Name = "lblModo";
            lblModo.Size = new Size(94, 23);
            lblModo.TabIndex = 1;
            lblModo.Text = "Nuevo lote";
            // 
            // lblCodigoSector
            // 
            lblCodigoSector.AutoSize = true;
            lblCodigoSector.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCodigoSector.ForeColor = Color.FromArgb(43, 33, 24);
            lblCodigoSector.Location = new Point(0, 82);
            lblCodigoSector.Margin = new Padding(0, 13, 0, 4);
            lblCodigoSector.Name = "lblCodigoSector";
            lblCodigoSector.Size = new Size(138, 21);
            lblCodigoSector.TabIndex = 2;
            lblCodigoSector.Text = "Codigo de sector";
            // 
            // txtCodigoSector
            // 
            txtCodigoSector.AccessibleName = "Codigo de sector";
            txtCodigoSector.BorderStyle = BorderStyle.FixedSingle;
            txtCodigoSector.Font = new Font("Segoe UI", 10.5F);
            txtCodigoSector.Location = new Point(0, 107);
            txtCodigoSector.Margin = new Padding(0, 0, 0, 5);
            txtCodigoSector.MaxLength = 20;
            txtCodigoSector.Name = "txtCodigoSector";
            txtCodigoSector.Size = new Size(377, 31);
            txtCodigoSector.TabIndex = 3;
            // 
            // lblZonaReferencia
            // 
            lblZonaReferencia.AutoSize = true;
            lblZonaReferencia.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblZonaReferencia.ForeColor = Color.FromArgb(43, 33, 24);
            lblZonaReferencia.Location = new Point(0, 156);
            lblZonaReferencia.Margin = new Padding(0, 13, 0, 4);
            lblZonaReferencia.Name = "lblZonaReferencia";
            lblZonaReferencia.Size = new Size(153, 21);
            lblZonaReferencia.TabIndex = 4;
            lblZonaReferencia.Text = "Zona de referencia";
            // 
            // txtZonaReferencia
            // 
            txtZonaReferencia.AccessibleName = "Zona de referencia";
            txtZonaReferencia.BorderStyle = BorderStyle.FixedSingle;
            txtZonaReferencia.Font = new Font("Segoe UI", 10.5F);
            txtZonaReferencia.Location = new Point(0, 181);
            txtZonaReferencia.Margin = new Padding(0, 0, 0, 5);
            txtZonaReferencia.MaxLength = 100;
            txtZonaReferencia.Name = "txtZonaReferencia";
            txtZonaReferencia.Size = new Size(377, 31);
            txtZonaReferencia.TabIndex = 5;
            // 
            // lblCantidadColmenas
            // 
            lblCantidadColmenas.AutoSize = true;
            lblCantidadColmenas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCantidadColmenas.ForeColor = Color.FromArgb(43, 33, 24);
            lblCantidadColmenas.Location = new Point(0, 230);
            lblCantidadColmenas.Margin = new Padding(0, 13, 0, 4);
            lblCantidadColmenas.Name = "lblCantidadColmenas";
            lblCantidadColmenas.Size = new Size(179, 21);
            lblCantidadColmenas.TabIndex = 6;
            lblCantidadColmenas.Text = "Cantidad de colmenas";
            // 
            // numCantidadColmenas
            // 
            numCantidadColmenas.AccessibleName = "Cantidad de colmenas";
            numCantidadColmenas.Font = new Font("Segoe UI", 10.5F);
            numCantidadColmenas.Location = new Point(0, 255);
            numCantidadColmenas.Margin = new Padding(0, 0, 0, 5);
            numCantidadColmenas.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numCantidadColmenas.Name = "numCantidadColmenas";
            numCantidadColmenas.Size = new Size(160, 31);
            numCantidadColmenas.TabIndex = 7;
            // 
            // filaUno
            // 
            filaUno.Controls.Add(btnNuevo);
            filaUno.Controls.Add(btnGuardar);
            filaUno.Location = new Point(0, 310);
            filaUno.Margin = new Padding(0, 19, 0, 0);
            filaUno.Name = "filaUno";
            filaUno.Size = new Size(389, 67);
            filaUno.TabIndex = 8;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(122, 85, 48);
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 112, 72);
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(0, 0);
            btnNuevo.Margin = new Padding(0, 0, 9, 11);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(171, 53);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "&Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(242, 169, 0);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 112, 72);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.FromArgb(74, 50, 22);
            btnGuardar.Location = new Point(180, 0);
            btnGuardar.Margin = new Padding(0, 0, 9, 11);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(171, 53);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // filaDos
            // 
            filaDos.Controls.Add(btnEliminar);
            filaDos.Controls.Add(btnLimpiar);
            filaDos.Location = new Point(0, 377);
            filaDos.Margin = new Padding(0);
            filaDos.Name = "filaDos";
            filaDos.Size = new Size(389, 67);
            filaDos.TabIndex = 9;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(179, 64, 42);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 112, 72);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(0, 0);
            btnEliminar.Margin = new Padding(0, 0, 9, 11);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(171, 53);
            btnEliminar.TabIndex = 0;
            btnEliminar.Text = "&Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(74, 50, 22);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 112, 72);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(180, 0);
            btnLimpiar.Margin = new Padding(0, 0, 9, 11);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(171, 53);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 9.5F);
            lblMensaje.ForeColor = Color.FromArgb(43, 33, 24);
            lblMensaje.Location = new Point(0, 457);
            lblMensaje.Margin = new Padding(0, 13, 0, 0);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(377, 75);
            lblMensaje.TabIndex = 10;
            // 
            // FrmLotesApiario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 231);
            ClientSize = new Size(1114, 677);
            Controls.Add(pnlListado);
            Controls.Add(pnlFormulario);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmLotesApiario";
            Padding = new Padding(18, 21, 18, 21);
            Text = "Lotes de apiario";
            Load += FrmLotes_Load;
            pnlListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLotes).EndInit();
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            flujoFormulario.ResumeLayout(false);
            flujoFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidadColmenas).EndInit();
            filaUno.ResumeLayout(false);
            filaDos.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlListado;
        private System.Windows.Forms.DataGridView dgvLotes;

        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigoSector;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZonaReferencia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidadColmenas;

        private System.Windows.Forms.Panel pnlBusqueda;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;

        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.FlowLayoutPanel flujoFormulario;

        private System.Windows.Forms.Label lblTituloFormulario;
        private System.Windows.Forms.Label lblModo;

        private System.Windows.Forms.Label lblCodigoSector;
        private System.Windows.Forms.TextBox txtCodigoSector;

        private System.Windows.Forms.Label lblZonaReferencia;
        private System.Windows.Forms.TextBox txtZonaReferencia;

        private System.Windows.Forms.Label lblCantidadColmenas;
        private System.Windows.Forms.NumericUpDown numCantidadColmenas;

        private System.Windows.Forms.FlowLayoutPanel filaUno;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;

        private System.Windows.Forms.FlowLayoutPanel filaDos;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;

        private System.Windows.Forms.Label lblMensaje;
    }
}