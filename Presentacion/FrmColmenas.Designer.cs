namespace ColmenaresApp_PI.Presentacion
{
    partial class FrmColmenas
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
            dgvColmenas = new DataGridView();
            colLote = new DataGridViewTextBoxColumn();
            pnlBusqueda = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            pnlFormulario = new Panel();
            flujoFormulario = new FlowLayoutPanel();
            lblTituloFormulario = new Label();
            lblModo = new Label();
            lblCodigoColmena = new Label();
            txtCodigoColmena = new TextBox();
            lblTipoFloracion = new Label();
            txtTipoFloracion = new TextBox();
            lblEstadoOperativo = new Label();
            cboEstadoOperativo = new ComboBox();
            lblLote = new Label();
            cboLote = new ComboBox();
            filaUno = new FlowLayoutPanel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            filaDos = new FlowLayoutPanel();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            lblMensaje = new Label();
            pnlListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColmenas).BeginInit();
            pnlBusqueda.SuspendLayout();
            pnlFormulario.SuspendLayout();
            flujoFormulario.SuspendLayout();
            filaUno.SuspendLayout();
            filaDos.SuspendLayout();
            SuspendLayout();
            // 
            // pnlListado
            // 
            pnlListado.Controls.Add(dgvColmenas);
            pnlListado.Controls.Add(pnlBusqueda);
            pnlListado.Dock = DockStyle.Fill;
            pnlListado.Location = new Point(18, 21);
            pnlListado.Margin = new Padding(3, 4, 3, 4);
            pnlListado.Name = "pnlListado";
            pnlListado.Padding = new Padding(0, 0, 18, 0);
            pnlListado.Size = new Size(632, 635);
            pnlListado.TabIndex = 0;
            // 
            // dgvColmenas
            // 
            dgvColmenas.AccessibleName = "Lista de colmenas";
            dgvColmenas.AllowUserToAddRows = false;
            dgvColmenas.AllowUserToDeleteRows = false;
            dgvColmenas.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(255, 251, 240);
            dgvColmenas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvColmenas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvColmenas.BackgroundColor = Color.White;
            dgvColmenas.BorderStyle = BorderStyle.None;
            dgvColmenas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(74, 50, 22);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(74, 50, 22);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvColmenas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvColmenas.ColumnHeadersHeight = 38;
            dgvColmenas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvColmenas.Columns.AddRange(new DataGridViewColumn[] { colLote });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(43, 33, 24);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(242, 169, 0);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(43, 33, 24);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvColmenas.DefaultCellStyle = dataGridViewCellStyle3;
            dgvColmenas.Dock = DockStyle.Fill;
            dgvColmenas.EnableHeadersVisualStyles = false;
            dgvColmenas.GridColor = Color.FromArgb(234, 223, 200);
            dgvColmenas.Location = new Point(0, 67);
            dgvColmenas.Margin = new Padding(3, 4, 3, 4);
            dgvColmenas.MultiSelect = false;
            dgvColmenas.Name = "dgvColmenas";
            dgvColmenas.ReadOnly = true;
            dgvColmenas.RowHeadersVisible = false;
            dgvColmenas.RowHeadersWidth = 51;
            dgvColmenas.RowTemplate.Height = 34;
            dgvColmenas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvColmenas.Size = new Size(614, 568);
            dgvColmenas.TabIndex = 1;
            dgvColmenas.CellFormatting += dgvColmenas_CellFormatting;
            dgvColmenas.SelectionChanged += dgvColmenas_SelectionChanged;
            // 
            // colLote
            // 
            colLote.HeaderText = "Lote";
            colLote.MinimumWidth = 6;
            colLote.Name = "colLote";
            colLote.ReadOnly = true;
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
            flujoFormulario.Controls.Add(lblCodigoColmena);
            flujoFormulario.Controls.Add(txtCodigoColmena);
            flujoFormulario.Controls.Add(lblTipoFloracion);
            flujoFormulario.Controls.Add(txtTipoFloracion);
            flujoFormulario.Controls.Add(lblEstadoOperativo);
            flujoFormulario.Controls.Add(cboEstadoOperativo);
            flujoFormulario.Controls.Add(lblLote);
            flujoFormulario.Controls.Add(cboLote);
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
            lblTituloFormulario.Size = new Size(251, 35);
            lblTituloFormulario.TabIndex = 0;
            lblTituloFormulario.Text = "Datos de la colmena";
            // 
            // lblModo
            // 
            lblModo.AutoSize = true;
            lblModo.Font = new Font("Segoe UI", 10F);
            lblModo.ForeColor = Color.FromArgb(122, 106, 85);
            lblModo.Location = new Point(0, 38);
            lblModo.Margin = new Padding(0, 0, 0, 4);
            lblModo.Name = "lblModo";
            lblModo.Size = new Size(129, 23);
            lblModo.TabIndex = 1;
            lblModo.Text = "Nueva colmena";
            // 
            // lblCodigoColmena
            // 
            lblCodigoColmena.AutoSize = true;
            lblCodigoColmena.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCodigoColmena.ForeColor = Color.FromArgb(43, 33, 24);
            lblCodigoColmena.Location = new Point(0, 73);
            lblCodigoColmena.Margin = new Padding(0, 8, 0, 4);
            lblCodigoColmena.Name = "lblCodigoColmena";
            lblCodigoColmena.Size = new Size(158, 21);
            lblCodigoColmena.TabIndex = 2;
            lblCodigoColmena.Text = "Codigo de colmena";
            // 
            // txtCodigoColmena
            // 
            txtCodigoColmena.AccessibleName = "Codigo de colmena";
            txtCodigoColmena.BorderStyle = BorderStyle.FixedSingle;
            txtCodigoColmena.Font = new Font("Segoe UI", 10.5F);
            txtCodigoColmena.Location = new Point(0, 98);
            txtCodigoColmena.Margin = new Padding(0, 0, 0, 5);
            txtCodigoColmena.MaxLength = 20;
            txtCodigoColmena.Name = "txtCodigoColmena";
            txtCodigoColmena.Size = new Size(377, 31);
            txtCodigoColmena.TabIndex = 3;
            // 
            // lblTipoFloracion
            // 
            lblTipoFloracion.AutoSize = true;
            lblTipoFloracion.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTipoFloracion.ForeColor = Color.FromArgb(43, 33, 24);
            lblTipoFloracion.Location = new Point(0, 142);
            lblTipoFloracion.Margin = new Padding(0, 8, 0, 4);
            lblTipoFloracion.Name = "lblTipoFloracion";
            lblTipoFloracion.Size = new Size(253, 21);
            lblTipoFloracion.TabIndex = 4;
            lblTipoFloracion.Text = "Tipo de floracion predominante";
            // 
            // txtTipoFloracion
            // 
            txtTipoFloracion.AccessibleName = "Tipo de floracion predominante";
            txtTipoFloracion.BorderStyle = BorderStyle.FixedSingle;
            txtTipoFloracion.Font = new Font("Segoe UI", 10.5F);
            txtTipoFloracion.Location = new Point(0, 167);
            txtTipoFloracion.Margin = new Padding(0, 0, 0, 5);
            txtTipoFloracion.MaxLength = 60;
            txtTipoFloracion.Name = "txtTipoFloracion";
            txtTipoFloracion.Size = new Size(377, 31);
            txtTipoFloracion.TabIndex = 5;
            // 
            // lblEstadoOperativo
            // 
            lblEstadoOperativo.AutoSize = true;
            lblEstadoOperativo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstadoOperativo.ForeColor = Color.FromArgb(43, 33, 24);
            lblEstadoOperativo.Location = new Point(0, 211);
            lblEstadoOperativo.Margin = new Padding(0, 8, 0, 4);
            lblEstadoOperativo.Name = "lblEstadoOperativo";
            lblEstadoOperativo.Size = new Size(139, 21);
            lblEstadoOperativo.TabIndex = 6;
            lblEstadoOperativo.Text = "Estado operativo";
            // 
            // cboEstadoOperativo
            // 
            cboEstadoOperativo.AccessibleName = "Estado operativo";
            cboEstadoOperativo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstadoOperativo.Font = new Font("Segoe UI", 10.5F);
            cboEstadoOperativo.FormattingEnabled = true;
            cboEstadoOperativo.Location = new Point(0, 236);
            cboEstadoOperativo.Margin = new Padding(0, 0, 0, 5);
            cboEstadoOperativo.Name = "cboEstadoOperativo";
            cboEstadoOperativo.Size = new Size(377, 31);
            cboEstadoOperativo.TabIndex = 7;
            // 
            // lblLote
            // 
            lblLote.AutoSize = true;
            lblLote.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLote.ForeColor = Color.FromArgb(43, 33, 24);
            lblLote.Location = new Point(0, 282);
            lblLote.Margin = new Padding(0, 8, 0, 4);
            lblLote.Name = "lblLote";
            lblLote.Size = new Size(124, 21);
            lblLote.TabIndex = 8;
            lblLote.Text = "Lote de apiario";
            // 
            // cboLote
            // 
            cboLote.AccessibleName = "Lote de apiario";
            cboLote.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLote.Font = new Font("Segoe UI", 10.5F);
            cboLote.FormattingEnabled = true;
            cboLote.Location = new Point(0, 307);
            cboLote.Margin = new Padding(0, 0, 0, 5);
            cboLote.Name = "cboLote";
            cboLote.Size = new Size(377, 31);
            cboLote.TabIndex = 9;
            // 
            // filaUno
            // 
            filaUno.Controls.Add(btnNuevo);
            filaUno.Controls.Add(btnGuardar);
            filaUno.Location = new Point(0, 357);
            filaUno.Margin = new Padding(0, 12, 0, 0);
            filaUno.Name = "filaUno";
            filaUno.Size = new Size(389, 52);
            filaUno.TabIndex = 10;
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
            btnNuevo.Margin = new Padding(0, 0, 9, 8);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(171, 44);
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
            btnGuardar.Margin = new Padding(0, 0, 9, 8);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(171, 44);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "&Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // filaDos
            // 
            filaDos.Controls.Add(btnEliminar);
            filaDos.Controls.Add(btnLimpiar);
            filaDos.Location = new Point(0, 409);
            filaDos.Margin = new Padding(0);
            filaDos.Name = "filaDos";
            filaDos.Size = new Size(389, 52);
            filaDos.TabIndex = 11;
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
            btnEliminar.Margin = new Padding(0, 0, 9, 8);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(171, 44);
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
            btnLimpiar.Margin = new Padding(0, 0, 9, 8);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(171, 44);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 9.5F);
            lblMensaje.ForeColor = Color.FromArgb(43, 33, 24);
            lblMensaje.Location = new Point(0, 469);
            lblMensaje.Margin = new Padding(0, 8, 0, 0);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(377, 40);
            lblMensaje.TabIndex = 12;
            // 
            // FrmColmenas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 248, 231);
            ClientSize = new Size(1114, 677);
            Controls.Add(pnlListado);
            Controls.Add(pnlFormulario);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmColmenas";
            Padding = new Padding(18, 21, 18, 21);
            Text = "Colmenas";
            Load += FrmColmenas_Load;
            pnlListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvColmenas).EndInit();
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            flujoFormulario.ResumeLayout(false);
            flujoFormulario.PerformLayout();
            filaUno.ResumeLayout(false);
            filaDos.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlListado;
        private System.Windows.Forms.DataGridView dgvColmenas;

        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigoColmena;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipoFloracion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstadoOperativo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLote;

        private System.Windows.Forms.Panel pnlBusqueda;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;

        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.FlowLayoutPanel flujoFormulario;

        private System.Windows.Forms.Label lblTituloFormulario;
        private System.Windows.Forms.Label lblModo;

        private System.Windows.Forms.Label lblCodigoColmena;
        private System.Windows.Forms.TextBox txtCodigoColmena;

        private System.Windows.Forms.Label lblTipoFloracion;
        private System.Windows.Forms.TextBox txtTipoFloracion;

        private System.Windows.Forms.Label lblEstadoOperativo;
        private System.Windows.Forms.ComboBox cboEstadoOperativo;

        private System.Windows.Forms.Label lblLote;
        private System.Windows.Forms.ComboBox cboLote;

        private System.Windows.Forms.FlowLayoutPanel filaUno;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;

        private System.Windows.Forms.FlowLayoutPanel filaDos;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;

        private System.Windows.Forms.Label lblMensaje;
    }
}