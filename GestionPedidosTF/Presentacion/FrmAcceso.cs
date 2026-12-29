using System;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FrmAcceso : Form
    {
        public string Operador { get; private set; }

        public FrmAcceso()
        {
            InitializeComponent();
            marcoTxtUsuario.Paint += AspectoPantallas.DibujarBorde;
            marcoTxtContrasena.Paint += AspectoPantallas.DibujarBorde;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (
                !string.Equals(usuario, "admin", StringComparison.OrdinalIgnoreCase)
                || contrasena != "admin123"
            )
            {
                MessageBox.Show(
                    "Las credenciales ingresadas no son validas.",
                    "Acceso al sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtContrasena.Clear();
                txtContrasena.Focus();
                return;
            }

            Operador = "Administrador";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void txtContrasena_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnIngresar.PerformClick();
            }
        }
    }
}
