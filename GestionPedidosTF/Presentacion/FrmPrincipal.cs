using System;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FrmPrincipal : Form
    {
        private readonly string operador;

        public FrmPrincipal()
            : this("Administrador")
        {
        }

        public FrmPrincipal(string nombreOperador)
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarBotonMenu(btnClientes, "Registro y consultas");
            AspectoPantallas.ConfigurarBotonMenu(btnProductos, "Platos y bebidas");
            AspectoPantallas.ConfigurarBotonMenu(btnMesas, "Capacidad y estado");
            AspectoPantallas.ConfigurarBotonMenu(btnPedidos, "Crear una orden");
            AspectoPantallas.ConfigurarBotonMenu(btnSeguimiento, "Estado de pedidos");
            AspectoPantallas.ConfigurarBotonMenu(btnHistorial, "Consultar cobros");
            AspectoPantallas.ConfigurarBotonMenu(btnCobros, "Registrar un pago");
            AspectoPantallas.ConfigurarBotonMenu(btnReportes, "Indicadores y graficos");

            operador = string.IsNullOrWhiteSpace(nombreOperador)
                ? "Administrador"
                : nombreOperador.Trim();

            lblOperador.Text = "Operador: " + operador;
        }

        public static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        public static bool Confirmar(string mensaje)
        {
            return MessageBox.Show(
                mensaje,
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;
        }

        public static void Audit(
            Label creadoPor,
            Label creadoEl,
            Label modificadoPor,
            Label modificadoEl,
            string operadorCreacion,
            DateTime fechaCreacion,
            string operadorModificacion,
            DateTime? fechaModificacion
        )
        {
            creadoPor.Text = operadorCreacion ?? "—";
            creadoEl.Text = fechaCreacion == DateTime.MinValue ? "—" : fechaCreacion.ToString("dd/MM/yyyy HH:mm");
            modificadoPor.Text = operadorModificacion ?? "—";
            modificadoEl.Text = fechaModificacion.HasValue
                ? fechaModificacion.Value.ToString("dd/MM/yyyy HH:mm") : "—";
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmClientes(operador))
                    formulario.ShowDialog(this);
            });
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmProductos(operador))
                    formulario.ShowDialog(this);
            });
        }

        private void btnMesas_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmMesas(operador))
                    formulario.ShowDialog(this);
            });
        }

        private void btnPedidos_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmPedidos(operador))
                    formulario.ShowDialog(this);
            });
        }

        private void btnSeguimiento_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmSeguimiento(operador))
                    formulario.ShowDialog(this);
            });
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmHistorialCobros())
                    formulario.ShowDialog(this);
            });
        }

        private void btnCobros_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmCobros(operador))
                    formulario.ShowDialog(this);
            });
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            Run(() =>
            {
                using (var formulario = new FrmReportes())
                    formulario.ShowDialog(this);
            });
        }
    }
}
