using System;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteService svc = new ClienteService();
        private readonly string operador;
        private Cliente actual;

        public FrmClientes()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(grid, "FrmClientes");
            marcoDni.Paint += AspectoPantallas.DibujarBorde;
            marcoNombre.Paint += AspectoPantallas.DibujarBorde;
            marcoTel.Paint += AspectoPantallas.DibujarBorde;
            marcoCorreo.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoEl.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoEl.Paint += AspectoPantallas.DibujarBorde;
        }

        public FrmClientes(string nombreOperador)
            : this()
        {
            operador = nombreOperador;

            Cargar();
        }

        private void Cargar()
        {
            grid.DataSource = svc.Listar();

            if (grid.Columns.Contains("CreatedBy"))
                grid.Columns["CreatedBy"].Visible = false;

            if (grid.Columns.Contains("CreatedAt"))
                grid.Columns["CreatedAt"].Visible = false;

            if (grid.Columns.Contains("ModifiedBy"))
                grid.Columns["ModifiedBy"].Visible = false;

            if (grid.Columns.Contains("ModifiedAt"))
                grid.Columns["ModifiedAt"].Visible = false;

            if (grid.Columns.Contains("Dni"))
                grid.Columns["Dni"].HeaderText = "DNI";

            if (grid.Columns.Contains("Nombre"))
                grid.Columns["Nombre"].HeaderText = "Nombre";

            if (grid.Columns.Contains("Telefono"))
                grid.Columns["Telefono"].HeaderText = "Telefono";

            if (grid.Columns.Contains("Correo"))
                grid.Columns["Correo"].HeaderText = "Correo";

            btnGuardar.Enabled = actual == null;
            btnModificar.Enabled = actual != null;
        }

        private void Mostrar(Cliente cliente)
        {
            if (cliente == null)
                return;

            actual = cliente;
            dni.Text = cliente.Dni;
            dni.ReadOnly = true;
            nombre.Text = cliente.Nombre;
            tel.Text = cliente.Telefono ?? "";
            correo.Text = cliente.Correo ?? "";

            FrmPrincipal.Audit(
                lblCreadoPor,
                lblCreadoEl,
                lblModificadoPor,
                lblModificadoEl,
                cliente.CreatedBy,
                cliente.CreatedAt,
                cliente.ModifiedBy,
                cliente.ModifiedAt
            );

            btnGuardar.Enabled = false;
            btnModificar.Enabled = true;
        }

        private void Limpiar()
        {
            actual = null;
            dni.ReadOnly = false;
            dni.Clear();
            nombre.Clear();
            tel.Clear();
            correo.Clear();

            lblCreadoPor.Text = "—";
            lblCreadoEl.Text = "—";
            lblModificadoPor.Text = "—";
            lblModificadoEl.Text = "—";

            btnGuardar.Enabled = true;
            btnModificar.Enabled = false;
            dni.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                Cliente cliente = svc.BuscarPorDni(dni.Text.Trim());

                if (cliente == null)
                {
                    MessageBox.Show(
                        "Cliente no encontrado.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                Mostrar(cliente);
            });
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual != null)
                {
                    MessageBox.Show(
                        "Pulse Nuevo para registrar otro cliente o Modificar para actualizar el seleccionado.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                Cliente cliente = new Cliente
                {
                    Dni = dni.Text.Trim(),
                    Nombre = nombre.Text.Trim(),
                    Telefono = string.IsNullOrWhiteSpace(tel.Text) ? null : tel.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(correo.Text) ? null : correo.Text.Trim(),
                };

                (bool resultado, string mensaje) = svc.Guardar(cliente, operador, false);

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

                Cargar();
                Mostrar(svc.BuscarPorDni(cliente.Dni));

                MessageBox.Show(
                    "Cliente registrado correctamente.",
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
                        "Seleccione o busque el cliente que desea modificar.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Cliente cliente = new Cliente
                {
                    Dni = dni.Text.Trim(),
                    Nombre = nombre.Text.Trim(),
                    Telefono = string.IsNullOrWhiteSpace(tel.Text) ? null : tel.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(correo.Text) ? null : correo.Text.Trim(),
                };

                (bool resultado, string mensaje) = svc.Guardar(cliente, operador, true);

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

                Cargar();
                Mostrar(svc.BuscarPorDni(cliente.Dni));

                MessageBox.Show(
                    "Cliente actualizado correctamente.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                Mostrar((Cliente)grid.Rows[e.RowIndex].DataBoundItem);
        }
    }
}
