namespace ColmenaresApp_PI
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlCuerpo = new System.Windows.Forms.Panel();
            this.flujoCampos = new System.Windows.Forms.FlowLayoutPanel();

            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();

            this.lblClave = new System.Windows.Forms.Label();
            this.txtClave = new System.Windows.Forms.TextBox();

            this.chkMostrarClave = new System.Windows.Forms.CheckBox();
            this.lblMensaje = new System.Windows.Forms.Label();

            this.filaBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();

            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblIcono = new System.Windows.Forms.Label();

            this.temporizadorBloqueo = new System.Windows.Forms.Timer(this.components);

            this.pnlCuerpo.SuspendLayout();
            this.flujoCampos.SuspendLayout();
            this.filaBotones.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.SuspendLayout();

            // pnlCuerpo
            this.pnlCuerpo.BackColor = System.Drawing.Color.FromArgb(255, 248, 231);
            this.pnlCuerpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuerpo.Padding = new System.Windows.Forms.Padding(40, 24, 40, 16);
            this.pnlCuerpo.Name = "pnlCuerpo";
            this.pnlCuerpo.TabIndex = 0;

            // flujoCampos
            this.flujoCampos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flujoCampos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flujoCampos.WrapContents = false;
            this.flujoCampos.Name = "flujoCampos";
            this.flujoCampos.TabIndex = 0;

            // lblUsuario
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(43, 33, 24);
            this.lblUsuario.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Text = "&Usuario";

            // txtUsuario
            this.txtUsuario.AccessibleName = "Usuario";
            this.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsuario.Font = new System.Drawing.Font(
                "Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtUsuario.MaxLength = 50;
            this.txtUsuario.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(350, 26);
            this.txtUsuario.TabIndex = 1;

            // lblClave
            this.lblClave.AutoSize = true;
            this.lblClave.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblClave.ForeColor = System.Drawing.Color.FromArgb(43, 33, 24);
            this.lblClave.Margin = new System.Windows.Forms.Padding(0, 12, 0, 4);
            this.lblClave.Name = "lblClave";
            this.lblClave.Text = "&Clave";

            // txtClave
            this.txtClave.AccessibleName = "Clave";
            this.txtClave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClave.Font = new System.Drawing.Font(
                "Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.txtClave.MaxLength = 100;
            this.txtClave.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.txtClave.Name = "txtClave";
            this.txtClave.Size = new System.Drawing.Size(350, 26);
            this.txtClave.TabIndex = 3;
            this.txtClave.UseSystemPasswordChar = true;

            // chkMostrarClave
            this.chkMostrarClave.AutoSize = true;
            this.chkMostrarClave.ForeColor = System.Drawing.Color.FromArgb(122, 106, 85);
            this.chkMostrarClave.Margin = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.chkMostrarClave.Name = "chkMostrarClave";
            this.chkMostrarClave.Text = "&Mostrar clave";
            this.chkMostrarClave.TabIndex = 4;
            this.chkMostrarClave.UseVisualStyleBackColor = true;
            this.chkMostrarClave.CheckedChanged +=
                new System.EventHandler(this.chkMostrarClave_CheckedChanged);

            // lblMensaje
            this.lblMensaje.AutoSize = false;
            this.lblMensaje.Font = new System.Drawing.Font(
                "Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblMensaje.ForeColor = System.Drawing.Color.FromArgb(179, 64, 42);
            this.lblMensaje.Margin = new System.Windows.Forms.Padding(0);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(350, 48);
            this.lblMensaje.TabIndex = 5;
            this.lblMensaje.Text = "";
            this.lblMensaje.AccessibleName = "Mensaje de estado";
            this.lblMensaje.AccessibleRole =
                System.Windows.Forms.AccessibleRole.Alert;

            // filaBotones
            this.filaBotones.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.filaBotones.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.filaBotones.Name = "filaBotones";
            this.filaBotones.Size = new System.Drawing.Size(350, 48);
            this.filaBotones.TabIndex = 6;
            this.filaBotones.WrapContents = false;

            // btnIngresar
            this.btnIngresar.BackColor = System.Drawing.Color.FromArgb(242, 169, 0);
            this.btnIngresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIngresar.FlatAppearance.BorderSize = 0;
            this.btnIngresar.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(150, 112, 72);
            this.btnIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIngresar.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIngresar.ForeColor = System.Drawing.Color.FromArgb(74, 50, 22);
            this.btnIngresar.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(170, 40);
            this.btnIngresar.TabIndex = 0;
            this.btnIngresar.Text = "&Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.Click +=
                new System.EventHandler(this.btnIngresar_Click);

            // btnSalir
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(74, 50, 22);
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderSize = 0;
            this.btnSalir.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(150, 112, 72);
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Margin = new System.Windows.Forms.Padding(0);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(170, 40);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "&Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click +=
                new System.EventHandler(this.btnSalir_Click);

            // pnlEncabezado
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(74, 50, 22);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(440, 170);
            this.pnlEncabezado.TabIndex = 1;

            // lblIcono
            this.lblIcono.Font = new System.Drawing.Font(
                "Segoe UI Emoji", 36F, System.Drawing.FontStyle.Regular);
            this.lblIcono.ForeColor = System.Drawing.Color.FromArgb(242, 169, 0);
            this.lblIcono.Location = new System.Drawing.Point(0, 10);
            this.lblIcono.Name = "lblIcono";
            this.lblIcono.Size = new System.Drawing.Size(440, 75);
            this.lblIcono.TabIndex = 0;
            this.lblIcono.Text = "🐝";
            this.lblIcono.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblMarca
            this.lblMarca.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.White;
            this.lblMarca.Location = new System.Drawing.Point(0, 88);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(440, 40);
            this.lblMarca.TabIndex = 1;
            this.lblMarca.Text = "Colmenares La Perla";
            this.lblMarca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSubtitulo
            this.lblSubtitulo.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(242, 169, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 130);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(440, 30);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Gestión y trazabilidad apícola";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // temporizadorBloqueo
            this.temporizadorBloqueo.Interval = 1000;
            this.temporizadorBloqueo.Tick +=
                new System.EventHandler(this.temporizadorBloqueo_Tick);

            // Agregar controles al encabezado
            this.pnlEncabezado.Controls.Add(this.lblIcono);
            this.pnlEncabezado.Controls.Add(this.lblMarca);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);

            // Agregar controles al flujo de campos
            this.flujoCampos.Controls.Add(this.lblUsuario);
            this.flujoCampos.Controls.Add(this.txtUsuario);
            this.flujoCampos.Controls.Add(this.lblClave);
            this.flujoCampos.Controls.Add(this.txtClave);
            this.flujoCampos.Controls.Add(this.chkMostrarClave);
            this.flujoCampos.Controls.Add(this.lblMensaje);
            this.flujoCampos.Controls.Add(this.filaBotones);

            // Agregar botones a su contenedor
            this.filaBotones.Controls.Add(this.btnIngresar);
            this.filaBotones.Controls.Add(this.btnSalir);

            // Agregar el flujo al cuerpo
            this.pnlCuerpo.Controls.Add(this.flujoCampos);

            // FrmLogin
            this.AcceptButton = this.btnIngresar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 248, 231);
            this.CancelButton = this.btnSalir;
            this.ClientSize = new System.Drawing.Size(440, 560);
            this.Controls.Add(this.pnlCuerpo);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Colmenares La Perla - Iniciar sesión";
            this.ActiveControl = this.txtUsuario;

            this.pnlEncabezado.ResumeLayout(false);
            this.filaBotones.ResumeLayout(false);
            this.flujoCampos.ResumeLayout(false);
            this.flujoCampos.PerformLayout();
            this.pnlCuerpo.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCuerpo;
        private System.Windows.Forms.FlowLayoutPanel flujoCampos;

        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;

        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.TextBox txtClave;

        private System.Windows.Forms.CheckBox chkMostrarClave;
        private System.Windows.Forms.Label lblMensaje;

        private System.Windows.Forms.FlowLayoutPanel filaBotones;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Button btnSalir;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblIcono;

        private System.Windows.Forms.Timer temporizadorBloqueo;
    }
}
