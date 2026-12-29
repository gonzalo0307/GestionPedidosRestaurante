using System;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public partial class FrmMesas : Form
    {
        private readonly MesaService svc = new MesaService();
        private readonly string operador;
        private Mesa actual;

        public FrmMesas()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(grid, "FrmMesas");
            marcoNumero.Paint += AspectoPantallas.DibujarBorde;
            marcoCapacidad.Paint += AspectoPantallas.DibujarBorde;
            marcoEstado.Paint += AspectoPantallas.DibujarBorde;
            marcoBuscar.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoEl.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoEl.Paint += AspectoPantallas.DibujarBorde;
        }

        public FrmMesas(string nombreOperador)
            : this()
        {
            operador = nombreOperador;

            Cargar();
        }

        private void Cargar()
        {
            var mesas = svc.Listar();
            int numero;

            if (int.TryParse(buscar.Text.Trim(), out numero))
                mesas = mesas.Where(x => x.Numero == numero).ToList();

            grid.DataSource = mesas;

            if (grid.Columns.Contains("CreatedBy"))
                grid.Columns["CreatedBy"].Visible = false;

            if (grid.Columns.Contains("CreatedAt"))
                grid.Columns["CreatedAt"].Visible = false;

            if (grid.Columns.Contains("ModifiedBy"))
                grid.Columns["ModifiedBy"].Visible = false;

            if (grid.Columns.Contains("ModifiedAt"))
                grid.Columns["ModifiedAt"].Visible = false;

            if (grid.Columns.Contains("IdMesa"))
                grid.Columns["IdMesa"].HeaderText = "IdMesa";

            if (grid.Columns.Contains("Numero"))
                grid.Columns["Numero"].HeaderText = "Numero";

            if (grid.Columns.Contains("Capacidad"))
                grid.Columns["Capacidad"].HeaderText = "Capacidad";

            if (grid.Columns.Contains("Estado"))
                grid.Columns["Estado"].HeaderText = "Estado";

            btnGuardar.Enabled = actual == null;
            btnModificar.Enabled = actual != null;
        }

        private void Limpiar()
        {
            actual = null;
            numero.Clear();
            capacidad.Clear();
            estado.Text = "Disponible";

            lblCreadoPor.Text = "—";
            lblCreadoEl.Text = "—";
            lblModificadoPor.Text = "—";
            lblModificadoEl.Text = "—";

            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            numero.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(Cargar);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int valor;

            if (
                !string.IsNullOrWhiteSpace(buscar.Text)
                && !int.TryParse(buscar.Text.Trim(), out valor)
            )
            {
                MessageBox.Show(
                    "Ingrese un numero de mesa valido.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            FrmPrincipal.Run(Cargar);
        }

        private void buscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual != null)
                {
                    MessageBox.Show(
                        "Pulse Nuevo para registrar otra mesa o Modificar para actualizar la seleccionada.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                int valorNumero;
                short valorCapacidad;

                if (
                    !int.TryParse(numero.Text, out valorNumero)
                    || !short.TryParse(capacidad.Text, out valorCapacidad)
                )
                {
                    MessageBox.Show(
                        "Ingrese un numero y una capacidad validos.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                (bool resultado, string mensaje) = svc.Guardar(
                    new Mesa
                    {
                        Numero = valorNumero,
                        Capacidad = valorCapacidad,
                    },
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                buscar.Clear();
                Cargar();
                Limpiar();

                MessageBox.Show(
                    "Mesa registrada correctamente.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual == null)
                {
                    MessageBox.Show(
                        "Seleccione la mesa que desea modificar.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int valorNumero;
                short valorCapacidad;

                if (
                    !int.TryParse(numero.Text, out valorNumero)
                    || !short.TryParse(capacidad.Text, out valorCapacidad)
                )
                {
                    MessageBox.Show(
                        "Ingrese un numero y una capacidad validos.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                (bool resultado, string mensaje) = svc.Guardar(
                    new Mesa
                    {
                        IdMesa = actual.IdMesa,
                        Numero = valorNumero,
                        Capacidad = valorCapacidad,
                    },
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                buscar.Clear();
                actual = null;
                Cargar();
                Limpiar();

                MessageBox.Show(
                    "Mesa actualizada correctamente.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            actual = (Mesa)grid.Rows[e.RowIndex].DataBoundItem;
            numero.Text = actual.Numero.ToString();
            capacidad.Text = actual.Capacidad.ToString();
            estado.Text = actual.Estado;

            FrmPrincipal.Audit(
                lblCreadoPor,
                lblCreadoEl,
                lblModificadoPor,
                lblModificadoEl,
                actual.CreatedBy,
                actual.CreatedAt,
                actual.ModifiedBy,
                actual.ModifiedAt
            );

            btnGuardar.Enabled = false;
            btnModificar.Enabled = true;
        }
    }
}
