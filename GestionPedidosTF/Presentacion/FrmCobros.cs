using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public partial class FrmCobros : Form
    {
        private readonly PedidoService pedidos = new PedidoService();
        private readonly CobroService svc = new CobroService();
        private readonly string operador;
        private Pedido actual;
        private bool actualizandoMonto;

        private sealed class ClienteFiltro
        {
            public string Dni { get; set; }
            public string Nombre { get; set; }
        }

        private sealed class CobroFila
        {
            public int IdPedido { get; set; }
            public int Mesa { get; set; }
            public string Cliente { get; set; }
            public DateTime FechaEntrega { get; set; }
            public decimal Total { get; set; }
            public string EstadoPago { get; set; }

            [Browsable(false)]
            public Pedido Registro { get; set; }
        }

        public FrmCobros()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(grid, "FrmCobros");
            cliente.DrawItem += AspectoPantallas.DibujarOpcion;
            metodo.DrawItem += AspectoPantallas.DibujarOpcion;
            marcoBuscar.Paint += AspectoPantallas.DibujarBorde;
            marcoPedidoSeleccionado.Paint += AspectoPantallas.DibujarBorde;
            marcoTotal.Paint += AspectoPantallas.DibujarBorde;
            marcoRecibido.Paint += AspectoPantallas.DibujarBorde;
            marcoCambio.Paint += AspectoPantallas.DibujarBorde;
        }

        public FrmCobros(string nombreOperador)
            : this()
        {
            operador = nombreOperador;

            metodo.SelectedIndex = 0;
            CargarClientes();
            Cargar();
            Limpiar();
        }

        private void CargarClientes()
        {
            var lista = new List<ClienteFiltro>
            {
                new ClienteFiltro { Dni = "", Nombre = "Todos los clientes" },
            };

            lista.AddRange(
                new ClienteService()
                    .Listar()
                    .Select(x => new ClienteFiltro
                    {
                        Dni = x.Dni,
                        Nombre = x.Nombre,
                    })
            );

            cliente.DataSource = lista;
            cliente.DisplayMember = "Nombre";
            cliente.ValueMember = "Dni";
            cliente.SelectedIndex = 0;
        }

        private void Cargar()
        {
            string textoBusqueda = buscar.Text.Trim();
            string dniCliente = cliente.SelectedValue == null
                ? ""
                : (string)cliente.SelectedValue;

            int idPedido = 0;
            bool filtraPorNumero = textoBusqueda.Length > 0
                && int.TryParse(textoBusqueda, out idPedido) && idPedido > 0;

            if (textoBusqueda.Length > 0 && !filtraPorNumero)
            {
                MessageBox.Show(
                    "El numero de pedido debe ser un entero positivo.",
                    "Registro de cobros",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var clientes = new ClienteService()
                .Listar()
                .ToDictionary(x => x.Dni, x => x.Nombre);

            var mesas = new MesaService()
                .Listar()
                .ToDictionary(x => x.IdMesa, x => x.Numero);

            var filas = pedidos.Listar()
                .Where(x =>
                    x.EstadoPedido == "Entregado"
                    && x.EstadoPago == "Pendiente"
                    && (textoBusqueda.Length == 0 || filtraPorNumero && x.IdPedido == idPedido)
                    && (dniCliente.Length == 0 || x.DniCliente == dniCliente)
                )
                .OrderBy(x => x.FechaEntrega)
                .Select(x => new CobroFila
                {
                    IdPedido = x.IdPedido,
                    Mesa = mesas.ContainsKey(x.IdMesa) ? mesas[x.IdMesa] : x.IdMesa,
                    Cliente = x.DniCliente != null && clientes.TryGetValue(x.DniCliente, out var nombre)
                        ? nombre : "Sin identificar",
                    FechaEntrega = x.FechaEntrega.Value,
                    Total = x.Total,
                    EstadoPago = x.EstadoPago,
                    Registro = x,
                })
                .ToList();

            grid.DataSource = filas;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (grid.Columns.Contains("IdPedido"))
                grid.Columns["IdPedido"].HeaderText = "Pedido";

            if (grid.Columns.Contains("Mesa"))
                grid.Columns["Mesa"].HeaderText = "Mesa";

            if (grid.Columns.Contains("Cliente"))
                grid.Columns["Cliente"].HeaderText = "Cliente";

            if (grid.Columns.Contains("FechaEntrega"))
            {
                grid.Columns["FechaEntrega"].HeaderText = "Fecha de entrega";
                grid.Columns["FechaEntrega"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            if (grid.Columns.Contains("Total"))
            {
                grid.Columns["Total"].HeaderText = "Total S/";
                grid.Columns["Total"].DefaultCellStyle.Format = "N2";
            }

            if (grid.Columns.Contains("EstadoPago"))
                grid.Columns["EstadoPago"].HeaderText = "Estado del pago";

            actual = null;
            grid.ClearSelection();
            if (grid.Rows.Count > 0)
                grid.CurrentCell = null;

            pedidoSeleccionado.Clear();
            total.Clear();
            recibido.Clear();
            cambio.Clear();
            btnConfirmar.Enabled = false;
            metodo.Enabled = false;
            recibido.Enabled = false;
        }

        private void Limpiar()
        {
            actual = null;
            pedidoSeleccionado.Clear();
            total.Clear();
            recibido.Clear();
            cambio.Clear();
            metodo.SelectedIndex = 0;
            grid.ClearSelection();

            if (grid.Rows.Count > 0)
                grid.CurrentCell = null;

            btnConfirmar.Enabled = false;
            metodo.Enabled = false;
            recibido.Enabled = false;
        }

        private void Calcular()
        {
            if (actualizandoMonto || actual == null)
                return;

            decimal totalPedido = actual.Total;

            if ((string)metodo.SelectedItem != "Efectivo")
            {
                actualizandoMonto = true;
                recibido.Text = totalPedido.ToString("0.00");
                actualizandoMonto = false;
                cambio.Text = "0.00";
                return;
            }

            decimal montoRecibido;

            if (!decimal.TryParse(recibido.Text, out montoRecibido))
            {
                cambio.Text = "0.00";
                return;
            }

            decimal diferencia = montoRecibido - totalPedido;
            cambio.Text = (diferencia >= 0m ? diferencia : 0m).ToString("0.00");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(Cargar);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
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

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void metodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calcular();
            recibido.Enabled = actual != null && (string)metodo.SelectedItem == "Efectivo";
        }

        private void recibido_TextChanged(object sender, EventArgs e)
        {
            Calcular();
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null)
            {
                actual = null;
                btnConfirmar.Enabled = false;
                metodo.Enabled = false;
                recibido.Enabled = false;
                return;
            }

            CobroFila fila = grid.CurrentRow.DataBoundItem as CobroFila;

            if (fila == null)
                return;

            actual = fila.Registro;
            pedidoSeleccionado.Text = actual.IdPedido.ToString("0000");
            total.Text = actual.Total.ToString("0.00");
            metodo.SelectedIndex = 0;
            recibido.Text = "";
            cambio.Text = "0.00";

            Calcular();
            btnConfirmar.Enabled = true;
            metodo.Enabled = true;
            recibido.Enabled = (string)metodo.SelectedItem == "Efectivo";
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual == null)
                {
                    MessageBox.Show(
                        "Seleccione un pedido pendiente de cobro.",
                        "Registro de cobros",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                decimal montoRecibido;

                if (!decimal.TryParse(recibido.Text, out montoRecibido))
                {
                    MessageBox.Show(
                        "Ingrese un monto recibido valido.",
                        "Registro de cobros",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (!FrmPrincipal.Confirmar("¿Desea registrar el cobro del pedido seleccionado?"))
                    return;

                (bool resultado, string mensaje) = svc.Cobrar(
                    actual.IdPedido,
                    (string)metodo.SelectedItem,
                    montoRecibido,
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Registro de cobros",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                MessageBox.Show(
                    "El cobro se registro correctamente.",
                    "Registro de cobros",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                Cargar();
                Limpiar();
            });
        }
    }
}
