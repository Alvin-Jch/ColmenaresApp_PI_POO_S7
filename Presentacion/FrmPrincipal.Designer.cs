namespace ColmenaresApp_PI.Presentacion
{
    partial class FrmPrincipal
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
            this.panelLateral = new System.Windows.Forms.Panel();
            this.pnlModulos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLotes = new System.Windows.Forms.Button();
            this.btnColmenas = new System.Windows.Forms.Button();
            this.pnlUsuario = new System.Windows.Forms.Panel();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.lblMarca = new System.Windows.Forms.Label();
            this.panelEncabezado = new System.Windows.Forms.Panel();
            this.lblTituloModulo = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.Panel();

            this.panelLateral.SuspendLayout();
            this.pnlModulos.SuspendLayout();
            this.pnlUsuario.SuspendLayout();
            this.panelEncabezado.SuspendLayout();
            this.SuspendLayout();

            // 
            // panelLateral
            // 
            this.panelLateral.BackColor = System.Drawing.Color.FromArgb(74, 50, 22);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(260, 720);
            this.panelLateral.Controls.Add(this.pnlModulos);
            this.panelLateral.Controls.Add(this.pnlUsuario);
            this.panelLateral.Controls.Add(this.lblMarca);

            // 
            // lblMarca
            // 
            this.lblMarca.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMarca.Font = new System.Drawing.Font(
                "Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(242, 169, 0);
            this.lblMarca.Size = new System.Drawing.Size(260, 84);
            this.lblMarca.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblMarca.Text = "🐝 Colmenares\r\n      La Perla";
            this.lblMarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlModulos
            // 
            this.pnlModulos.AccessibleName = "Modulos disponibles";
            this.pnlModulos.AutoScroll = true;
            this.pnlModulos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlModulos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlModulos.Padding = new System.Windows.Forms.Padding(14, 16, 14, 8);
            this.pnlModulos.WrapContents = false;
            this.pnlModulos.Controls.Add(this.btnLotes);
            this.pnlModulos.Controls.Add(this.btnColmenas);

            // 
            // btnLotes
            // 
            this.btnLotes.BackColor = System.Drawing.Color.FromArgb(122, 85, 48);
            this.btnLotes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLotes.FlatAppearance.BorderSize = 0;
            this.btnLotes.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(150, 112, 72);
            this.btnLotes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLotes.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLotes.ForeColor = System.Drawing.Color.White;
            this.btnLotes.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnLotes.Name = "btnLotes";
            this.btnLotes.Tag = "CAMPO,INVENTARIO";
            this.btnLotes.Size = new System.Drawing.Size(232, 46);
            this.btnLotes.TabIndex = 0;
            this.btnLotes.Text = "📍   Lotes de apiario";
            this.btnLotes.UseVisualStyleBackColor = false;
            this.btnLotes.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnLotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // btnColmenas
            // 
            this.btnColmenas.BackColor = System.Drawing.Color.FromArgb(122, 85, 48);
            this.btnColmenas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnColmenas.FlatAppearance.BorderSize = 0;
            this.btnColmenas.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(150, 112, 72);
            this.btnColmenas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnColmenas.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnColmenas.ForeColor = System.Drawing.Color.White;
            this.btnColmenas.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnColmenas.Name = "btnColmenas";
            this.btnColmenas.Tag = "CAMPO,INVENTARIO";
            this.btnColmenas.Size = new System.Drawing.Size(232, 46);
            this.btnColmenas.TabIndex = 1;
            this.btnColmenas.Text = "🍯   Colmenas";
            this.btnColmenas.UseVisualStyleBackColor = false;
            this.btnColmenas.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnColmenas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlUsuario
            // 
            this.pnlUsuario.BackColor = System.Drawing.Color.FromArgb(58, 38, 16);
            this.pnlUsuario.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUsuario.Size = new System.Drawing.Size(260, 130);
            this.pnlUsuario.Controls.Add(this.lblNombre);
            this.pnlUsuario.Controls.Add(this.lblRol);
            this.pnlUsuario.Controls.Add(this.btnCerrarSesion);

            // 
            // lblNombre
            // 
            this.lblNombre.Font = new System.Drawing.Font(
                "Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.White;
            this.lblNombre.Location = new System.Drawing.Point(16, 10);
            this.lblNombre.Size = new System.Drawing.Size(228, 24);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "";

            // 
            // lblRol
            // 
            this.lblRol.Font = new System.Drawing.Font(
                "Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblRol.ForeColor = System.Drawing.Color.FromArgb(242, 169, 0);
            this.lblRol.Location = new System.Drawing.Point(16, 36);
            this.lblRol.Size = new System.Drawing.Size(228, 22);
            this.lblRol.Name = "lblRol";
            this.lblRol.Text = "";

            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(242, 169, 0);
            this.btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrarSesion.FlatAppearance.BorderSize = 0;
            this.btnCerrarSesion.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(255, 190, 55);
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.FromArgb(74, 50, 22);
            this.btnCerrarSesion.Location = new System.Drawing.Point(16, 72);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(228, 40);
            this.btnCerrarSesion.TabIndex = 2;
            this.btnCerrarSesion.Text = "Cerrar sesion";
            this.btnCerrarSesion.UseVisualStyleBackColor = false;

            // 
            // panelEncabezado
            // 
            this.panelEncabezado.BackColor = System.Drawing.Color.White;
            this.panelEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEncabezado.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
            this.panelEncabezado.Size = new System.Drawing.Size(920, 64);
            this.panelEncabezado.Controls.Add(this.lblTituloModulo);

            // 
            // lblTituloModulo
            // 
            this.lblTituloModulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTituloModulo.Font = new System.Drawing.Font(
                "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTituloModulo.ForeColor = System.Drawing.Color.FromArgb(74, 50, 22);
            this.lblTituloModulo.Name = "lblTituloModulo";
            this.lblTituloModulo.Size = new System.Drawing.Size(872, 64);
            this.lblTituloModulo.Text = "Panel principal";
            this.lblTituloModulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlContenido
            // 
            this.pnlContenido.BackColor = System.Drawing.Color.FromArgb(255, 248, 231);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(12);

            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 248, 231);
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Colmenares La Perla - Sistema de gestion apicola";

            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.panelEncabezado);
            this.Controls.Add(this.panelLateral);

            this.panelEncabezado.ResumeLayout(false);
            this.pnlUsuario.ResumeLayout(false);
            this.pnlModulos.ResumeLayout(false);
            this.panelLateral.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.FlowLayoutPanel pnlModulos;
        private System.Windows.Forms.Button btnLotes;
        private System.Windows.Forms.Button btnColmenas;
        private System.Windows.Forms.Panel pnlUsuario;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Panel panelEncabezado;
        private System.Windows.Forms.Label lblTituloModulo;
        private System.Windows.Forms.Panel pnlContenido;
    }
}