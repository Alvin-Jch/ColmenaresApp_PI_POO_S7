using ColmenaresApp_PI.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ColmenaresApp_PI.Negocio;
namespace ColmenaresApp_PI.Presentacion
{
    public partial class FrmPrincipal : Form
    {
        private Usuario usuarioActual;
        private readonly IAutorizacion autorizacion = new Autorizacion();

        // Indica al formulario de login que el usuario cerro sesion y debe volver a mostrarse.
        public bool SesionCerrada { get; private set; }
        public FrmPrincipal(Usuario usuario)
        {
            InitializeComponent();

            // Guarda los datos del usuario autenticado.
            usuarioActual = usuario;

            // Muestra el nombre y el rol del usuario.
            lblNombre.Text = usuarioActual.NombreUsuario;
            lblRol.Text = usuarioActual.Rol.NombreRol;

            // Habilita o deshabilita cada modulo segun el rol del usuario.
            AplicarPermisos(pnlModulos);

            // Asocia los botones con sus respectivos eventos.
            btnLotes.Click += btnLotes_Click;
            btnColmenas.Click += btnColmenas_Click;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
        }

        // Abre el formulario de administracion de lotes.
        private void btnLotes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmLotesApiario());
        }

        // Abre el formulario de administracion de colmenas.
        private void btnColmenas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmColmenas());
        }

        // Cierra la sesion actual y regresa al formulario de login.
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            SesionActual.Cerrar();
            SesionCerrada = true;
            Close();
        }

        // Recorre los controles del contenedor y aplica el filtro segun el rol.
        private void AplicarPermisos(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                // Revisa tambien los controles que estan dentro de otros contenedores.
                if (control.HasChildren)
                {
                    AplicarPermisos(control);
                }

                // Los controles sin etiqueta de roles no se filtran.
                if (control.Tag == null)
                {
                    continue;
                }

                bool permitido = autorizacion.TieneAcceso(control.Tag.ToString());

                control.Enabled = permitido;

                if (!permitido)
                {
                    // Retroalimentacion visual: el modulo se ve apagado.
                    control.BackColor = Color.FromArgb(190, 178, 160);

                    autorizacion.RegistrarAccesoDenegado(
                        control.Name,
                        "Modulo deshabilitado para el rol al iniciar sesion.");
                }
            }
        }

        // Muestra un formulario dentro del panel de contenido.
        private void AbrirFormulario(Form formulario)
        {
            // Limpia el contenido anterior.
            pnlContenido.Controls.Clear();

            // Configura el formulario para mostrarse dentro del panel.
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            // Agrega y muestra el formulario.
            pnlContenido.Controls.Add(formulario);
            formulario.Show();
        }
    }
}

