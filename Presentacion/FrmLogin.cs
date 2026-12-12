using ColmenaresApp_PI.Datos.Entidades;
using ColmenaresApp_PI.Negocio;
using ColmenaresApp_PI.Presentacion;
namespace ColmenaresApp_PI
{
    public partial class FrmLogin : Form
    {
        // Almacena la cantidad de intentos fallidos.
        private int intentosFallidos = 0;
        // Almacena los segundos restantes del bloqueo.
        private int tiempoRestante = 30;
        public FrmLogin()
        {
            InitializeComponent();
        }
        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void temporizadorBloqueo_Tick(object sender, EventArgs e)
        {
            // Reduce un segundo del tiempo restante.
            tiempoRestante--;

            // Muestra el tiempo que falta para volver a ingresar.
            lblMensaje.Text = $"Intente nuevamente en {tiempoRestante} segundos.";

            // Comprueba si el bloqueo ha terminado.
            if (tiempoRestante <= 0)
            {
                // Detiene el temporizador.
                temporizadorBloqueo.Stop();

                // Habilita nuevamente los controles.
                txtUsuario.Enabled = true;
                txtClave.Enabled = true;
                chkMostrarClave.Enabled = true;
                btnIngresar.Enabled = true;

                // Reinicia el contador de intentos.
                intentosFallidos = 0;

                lblMensaje.Text = "Puede intentar ingresar nuevamente.";
                txtClave.Clear();
                txtUsuario.Focus();
            }
        }
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // Comprueba que los campos no esten vacios.
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtClave.Text))
            {
                lblMensaje.Text = "Ingrese el usuario y la clave.";
                return;
            }

            // Crea el objeto encargado de autenticar al usuario.
            Autenticacion autenticacion = new Autenticacion();

            // Comprueba las credenciales ingresadas.
            var usuario = autenticacion.Autenticar(
                txtUsuario.Text.Trim(),
                txtClave.Text
            );

            // Comprueba si la autenticacion fallo.
            if (usuario == null)
            {
                intentosFallidos++;

                // Comprueba si se alcanzaron los tres intentos permitidos.
                if (intentosFallidos >= 3)
                {
                    tiempoRestante = 30;

                    // Deshabilita los campos y el boton de ingreso.
                    txtUsuario.Enabled = false;
                    txtClave.Enabled = false;
                    chkMostrarClave.Enabled = false;
                    btnIngresar.Enabled = false;

                    // Configura el temporizador para ejecutarse cada segundo.
                    temporizadorBloqueo.Interval = 1000;
                    temporizadorBloqueo.Start();

                    lblMensaje.Text = "Demasiados intentos. Espere 30 segundos.";
                }
                else
                {
                    int intentosRestantes = 3 - intentosFallidos;

                    lblMensaje.Text = $"Credenciales incorrectas. Intentos restantes: {intentosRestantes}.";
                }

                return;
            }

            // Reinicia el contador cuando la autenticacion es correcta.
            intentosFallidos = 0;

            // Crea y muestra el formulario principal.
            FrmPrincipal principal = new FrmPrincipal(usuario);

            // Al cerrarse el principal, vuelve al login si se cerro sesion; si no, cierra la aplicacion.
            principal.FormClosed += (s, args) =>
            {
                if (principal.SesionCerrada)
                {
                    txtUsuario.Clear();
                    txtClave.Clear();
                    lblMensaje.Text = string.Empty;
                    this.Show();
                    txtUsuario.Focus();
                }
                else
                {
                    this.Close();
                }
            };

            principal.Show();

            // Oculta el formulario de login.
            this.Hide();
        }

    }
}
