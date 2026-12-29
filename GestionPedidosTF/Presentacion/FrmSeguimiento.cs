using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public partial class FrmSeguimiento : Form
    {
        private readonly PedidoService svc = new PedidoService();
        private readonly string operador;
        private Pedido pedidoSeleccionado;

        private sealed class PedidoFila
        {
            public int IdPedido { get; set; }
            public int Mesa { get; set; }
            public string Cliente { get; set; }
            public DateTime Fecha { get; set; }
            public string EstadoPedido { get; set; }
            public string EstadoPago { get; set; }
            public decimal Total { get; set; }

            [Browsable(false)]
            public Pedido Registro { get; set; }
        }

        public FrmSeguimiento()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(grid, "FrmSeguimiento");
            estado.DrawItem += AspectoPantallas.DibujarOpcion;
            pago.DrawItem += AspectoPantallas.DibujarOpcion;
            lblCreadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoEl.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoEl.Paint += AspectoPantallas.DibujarBorde;
        }

        public FrmSeguimiento(string nombreOperador)
            : this()
        {
            operador = nombreOperador;

            estado.SelectedIndex = 0;
            pago.SelectedIndex = 0;
            desde.Value = DateTime.Today;
            hasta.Value = DateTime.Today;
            Cargar();
        }

        private void Cargar()
        {
            if (desde.Value.Date > hasta.Value.Date)
            {
                MessageBox.Show(
                    "La fecha Desde no puede ser posterior a la fecha Hasta.",
                    "Seguimiento de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DateTime fechaInicio = desde.Value.Date;
            DateTime fechaFin = hasta.Value.Date.AddDays(1);

            var clientes = new ClienteService()
                .Listar()
                .ToDictionary(x => x.Dni, x => x.Nombre);

            var mesas = new MesaService()
                .Listar()
                .ToDictionary(x => x.IdMesa, x => x.Numero);

            var filas = svc.Listar()
                .Where(x =>
                    x.Fecha >= fechaInicio
                    && x.Fecha < fechaFin
                    && (estado.SelectedIndex <= 0 || x.EstadoPedido == (string)estado.SelectedItem)
                    && (pago.SelectedIndex <= 0 || x.EstadoPago == (string)pago.SelectedItem)
                )
                .OrderByDescending(x => x.Fecha)
                .Select(x => new PedidoFila
                {
                    IdPedido = x.IdPedido,
                    Mesa = mesas.ContainsKey(x.IdMesa) ? mesas[x.IdMesa] : x.IdMesa,
                    Cliente = x.DniCliente != null && clientes.TryGetValue(x.DniCliente, out var nombre) ? nombre : "Sin identificar",
                    Fecha = x.Fecha,
                    EstadoPedido = x.EstadoPedido,
                    EstadoPago = x.EstadoPago,
                    Total = x.Total,
                    Registro = x,
                })
                .ToList();

            grid.DataSource = filas;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (grid.Columns.Contains("Fecha"))
            {
                grid.Columns["Fecha"].HeaderText = "Fecha";
                grid.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }

            if (grid.Columns.Contains("Total"))
            {
                grid.Columns["Total"].HeaderText = "Total S/";
                grid.Columns["Total"].DefaultCellStyle.Format = "N2";
            }

            if (grid.Columns.Contains("IdPedido"))
                grid.Columns["IdPedido"].HeaderText = "Pedido";

            if (grid.Columns.Contains("Mesa"))
                grid.Columns["Mesa"].HeaderText = "Mesa";

            if (grid.Columns.Contains("Cliente"))
                grid.Columns["Cliente"].HeaderText = "Cliente";

            if (grid.Columns.Contains("EstadoPedido"))
                grid.Columns["EstadoPedido"].HeaderText = "Estado del pedido";

            if (grid.Columns.Contains("EstadoPago"))
                grid.Columns["EstadoPago"].HeaderText = "Estado del pago";

            pedidoSeleccionado = null;
            grid.ClearSelection();
            if (grid.Rows.Count > 0)
                grid.CurrentCell = null;

            lblCreadoPor.Text = "—";
            lblCreadoEl.Text = "—";
            lblModificadoPor.Text = "—";
            lblModificadoEl.Text = "—";

            btnListo.Enabled = false;
            btnEntregar.Enabled = false;
            btnCancelar.Enabled = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(Cargar);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(Cargar);
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                pedidoSeleccionado = null;
                lblCreadoPor.Text = "—";
                lblCreadoEl.Text = "—";
                lblModificadoPor.Text = "—";
                lblModificadoEl.Text = "—";
                btnListo.Enabled = false;
                btnEntregar.Enabled = false;
                btnCancelar.Enabled = false;
                return;
            }

            PedidoFila fila = grid.CurrentRow.DataBoundItem as PedidoFila;

            if (fila == null)
                return;

            pedidoSeleccionado = fila.Registro;

            FrmPrincipal.Audit(
                lblCreadoPor,
                lblCreadoEl,
                lblModificadoPor,
                lblModificadoEl,
                pedidoSeleccionado.CreatedBy,
                pedidoSeleccionado.CreatedAt,
                pedidoSeleccionado.ModifiedBy,
                pedidoSeleccionado.ModifiedAt
            );

            string estadoActual = pedidoSeleccionado.EstadoPedido;
            btnListo.Enabled = PedidoService.PuedeCambiarEstado(estadoActual, "Listo");
            btnEntregar.Enabled = PedidoService.PuedeCambiarEstado(estadoActual, "Entregado");
            btnCancelar.Enabled = PedidoService.PuedeCambiarEstado(estadoActual, "Cancelado");
        }

        private void btnListo_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (pedidoSeleccionado == null)
                {
                    MessageBox.Show(
                        "Seleccione un pedido.",
                        "Seguimiento de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                (bool resultado, string mensaje) = svc.CambiarEstado(
                    pedidoSeleccionado.IdPedido,
                    "Listo",
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Seguimiento de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Cargar();
            });
        }

        private void btnEntregar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (pedidoSeleccionado == null)
                {
                    MessageBox.Show(
                        "Seleccione un pedido.",
                        "Seguimiento de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                (bool resultado, string mensaje) = svc.CambiarEstado(
                    pedidoSeleccionado.IdPedido,
                    "Entregado",
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Seguimiento de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Cargar();
            });
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (pedidoSeleccionado == null)
                {
                    MessageBox.Show(
                        "Seleccione un pedido.",
                        "Seguimiento de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (!FrmPrincipal.Confirmar("¿Desea cancelar el pedido seleccionado?"))
                    return;

                (bool resultado, string mensaje) = svc.CambiarEstado(
                    pedidoSeleccionado.IdPedido,
                    "Cancelado",
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Seguimiento de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Cargar();
            });
        }
    }
}
