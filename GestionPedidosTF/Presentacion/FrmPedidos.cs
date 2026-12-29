using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public partial class FrmPedidos : Form
    {
        private readonly PedidoService svc = new PedidoService();
        private readonly string operador;
        private readonly ProductoService catalogo = new ProductoService();
        private Dictionary<int, string> nombresProducto = new Dictionary<int, string>();
        private Pedido actual;
        private List<DetallePedido> detalles = new List<DetallePedido>();

        public FrmPedidos()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(productos, "FrmPedidosProductos");
            AspectoPantallas.ConfigurarTabla(orden, "FrmPedidosOrden");
            mesa.DrawItem += AspectoPantallas.DibujarOpcion;
            cliente.DrawItem += AspectoPantallas.DibujarOpcion;
            marcoDescuento.Paint += AspectoPantallas.DibujarBorde;
            marcoEstadoPedido.Paint += AspectoPantallas.DibujarBorde;
            marcoEstadoPago.Paint += AspectoPantallas.DibujarBorde;
            marcoCantidad.Paint += AspectoPantallas.DibujarBorde;
            marcoTxtSubtotal.Paint += AspectoPantallas.DibujarBorde;
            marcoTxtImpuesto.Paint += AspectoPantallas.DibujarBorde;
            marcoTxtTotal.Paint += AspectoPantallas.DibujarBorde;
            marcoIdPedido.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoEl.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoEl.Paint += AspectoPantallas.DibujarBorde;
        }

        public FrmPedidos(string nombreOperador)
            : this()
        {
            operador = nombreOperador;

            CargarCatalogos();

            estadoPedido.Text = "En preparacion";
            estadoPago.Text = "Pendiente";
            RefrescarOrden();
            AplicarEstadoEdicion();
        }

        private void CargarCatalogos()
        {
            mesa.DataSource = new MesaService().Listar();
            mesa.DisplayMember = "Numero";
            mesa.ValueMember = "IdMesa";

            var clientes = new ClienteService().Listar();
            clientes.Insert(0, new Cliente { Nombre = "Sin identificar" });
            cliente.DataSource = clientes;
            cliente.DisplayMember = "Nombre";
            cliente.ValueMember = "Dni";

            var inventario = catalogo.Listar(activo: null);
            nombresProducto = inventario.ToDictionary(x => x.IdProducto, x => x.Nombre);

            productos.DataSource = inventario
                .Where(x => x.Activo && x.Disponible)
                .Select(x => new
                {
                    x.IdProducto,
                    x.Nombre,
                    Tipo = x.TipoProducto == "P" ? "Plato" : "Bebida",
                    x.Precio,
                })
                .ToList();

            productos.Columns["IdProducto"].HeaderText = "Cod.";
            productos.Columns["Nombre"].HeaderText = "Producto";
            productos.Columns["Precio"].HeaderText = "Precio S/";
            productos.Columns["Precio"].DefaultCellStyle.Format = "N2";
            productos.ReadOnly = true;
            productos.AllowUserToAddRows = false;
            productos.MultiSelect = false;
            productos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void RefrescarOrden()
        {
            orden.DataSource = detalles
                .Where(x => x.Activo)
                .Select(x => new
                {
                    x.IdProducto,
                    Producto = nombresProducto.TryGetValue(x.IdProducto, out var nombre)
                        ? nombre : "Producto no disponible",
                    x.Cantidad,
                    Precio = x.PrecioUnitario,
                    x.Subtotal,
                })
                .ToList();

            orden.Columns["IdProducto"].HeaderText = "Cod.";
            orden.Columns["Cantidad"].HeaderText = "Cant.";
            orden.Columns["Precio"].DefaultCellStyle.Format = "N2";
            orden.Columns["Subtotal"].DefaultCellStyle.Format = "N2";

            orden.ReadOnly = true;
            orden.AllowUserToAddRows = false;
            orden.MultiSelect = false;
            orden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            Pedido calculo = new Pedido
            {
                TasaImpuesto = actual == null ? 0.18m : actual.TasaImpuesto,
            };

            decimal valorDescuento;

            if (decimal.TryParse(descuento.Text, out valorDescuento))
                calculo.Descuento = valorDescuento;

            (bool resultado, string mensaje) = PedidoService.Calcular(calculo, detalles);

            lblImpuesto.Text = "Impuesto (" + (calculo.TasaImpuesto * 100m).ToString("0.##") + " %" + ")";
            txtSubtotal.Text = "S/ " + calculo.Subtotal.ToString("0.00");

            if (!resultado)
            {
                txtImpuesto.Text = "—";
                txtTotal.Text = "—";
                txtTotal.AccessibleDescription = mensaje;
                return;
            }

            txtImpuesto.Text = "S/ " + calculo.Impuesto.ToString("0.00");
            txtTotal.Text = "S/ " + calculo.Total.ToString("0.00");
            txtTotal.AccessibleDescription = "";
        }

        private void CargarPedido()
        {
            int id;

            if (!int.TryParse(idPedido.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show(
                    "Ingrese un numero de pedido valido.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            var encontrado = svc.BuscarPorId(id);

            if (encontrado == null)
            {
                MessageBox.Show(
                    "Pedido no encontrado.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            actual = encontrado;
            mesa.SelectedValue = actual.IdMesa;
            cliente.SelectedIndex = 0;
            if (actual.DniCliente != null)
                cliente.SelectedValue = actual.DniCliente;
            descuento.Text = actual.Descuento.ToString("0.00");
            estadoPedido.Text = actual.EstadoPedido;
            estadoPago.Text = actual.EstadoPago;
            detalles = svc.Detalles(id);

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

            RefrescarOrden();
            AplicarEstadoEdicion();
        }

        private void AplicarEstadoEdicion()
        {
            bool cerrado = actual != null
                && (actual.EstadoPedido == "Entregado" || actual.EstadoPedido == "Cancelado");

            bool editable = !cerrado;

            mesa.Enabled = actual == null;
            cliente.Enabled = actual == null;
            descuento.Enabled = editable;
            productos.Enabled = editable;
            cantidad.Enabled = editable;
            btnAgregar.Enabled = editable;
            btnCambiar.Enabled = editable;
            btnQuitar.Enabled = editable;
            btnGuardar.Enabled = actual == null;
            btnActualizar.Enabled = actual != null && editable;

            estadoPedido.Text = actual == null ? "En preparacion" : actual.EstadoPedido;
            estadoPago.Text = actual == null ? "Pendiente" : actual.EstadoPago;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (productos.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Seleccione un producto disponible.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                short cantidadNueva;

                if (!short.TryParse(cantidad.Text, out cantidadNueva) || cantidadNueva <= 0)
                {
                    MessageBox.Show(
                        "La cantidad debe ser un entero positivo.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int idProducto = Convert.ToInt32(productos.CurrentRow.Cells["IdProducto"].Value);

                if (detalles.Any(x => x.IdProducto == idProducto && x.Activo))
                {
                    MessageBox.Show(
                        "El producto ya se encuentra en el detalle. Seleccionelo para cambiar su cantidad.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                var producto = catalogo.BuscarPorId(idProducto);

                if (producto == null || !producto.Activo || !producto.Disponible)
                {
                    MessageBox.Show(
                        "El producto ya no esta disponible.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    CargarCatalogos();
                    return;
                }

                detalles.Add(new DetallePedido
                {
                    IdProducto = producto.IdProducto,
                    Cantidad = cantidadNueva,
                    PrecioUnitario = producto.Precio,
                    Subtotal = cantidadNueva * producto.Precio,
                    Activo = true,
                });

                RefrescarOrden();
            });
        }

        private void btnCambiar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (orden.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Seleccione un detalle de la orden.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                short nuevaCantidad;

                if (!short.TryParse(cantidad.Text, out nuevaCantidad) || nuevaCantidad <= 0)
                {
                    MessageBox.Show(
                        "La cantidad debe ser un entero positivo.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int idProducto = Convert.ToInt32(orden.CurrentRow.Cells["IdProducto"].Value);
                var detalle = detalles.FirstOrDefault(x => x.IdProducto == idProducto && x.Activo);

                if (detalle == null)
                    return;

                detalle.Cantidad = nuevaCantidad;
                detalle.Subtotal = nuevaCantidad * detalle.PrecioUnitario;
                RefrescarOrden();
            });
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (orden.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Seleccione el detalle que desea retirar.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                int idProducto = Convert.ToInt32(orden.CurrentRow.Cells["IdProducto"].Value);
                var detalle = detalles.FirstOrDefault(x => x.IdProducto == idProducto && x.Activo);

                if (detalle != null)
                    detalle.Activo = false;

                RefrescarOrden();
            });
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(CargarPedido);
        }

        private void idPedido_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnCargar.PerformClick();
            }
        }

        private void descuento_TextChanged(object sender, EventArgs e)
        {
            FrmPrincipal.Run(RefrescarOrden);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(Nuevo);
        }

        private void Nuevo()
        {
            actual = null;
            detalles.Clear();
            idPedido.Clear();
            descuento.Text = "0";
            CargarCatalogos();
            FrmPrincipal.Audit(lblCreadoPor, lblCreadoEl, lblModificadoPor, lblModificadoEl,
                null, DateTime.MinValue, null, null);
            RefrescarOrden();
            AplicarEstadoEdicion();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual != null)
                {
                    MessageBox.Show(
                        "Pulse Nuevo para registrar otro pedido o Actualizar pedido para modificar el seleccionado.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                decimal valorDescuento;

                if (
                    mesa.SelectedValue == null
                    || !decimal.TryParse(descuento.Text, out valorDescuento)
                )
                {
                    MessageBox.Show(
                        "Complete la cabecera del pedido e ingrese un descuento valido.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Pedido pedido = new Pedido
                {
                    DniCliente = (string)cliente.SelectedValue,
                    IdMesa = (int)mesa.SelectedValue,
                    Descuento = valorDescuento,
                    TasaImpuesto = 0.18m,
                };

                (bool resultado, string mensaje) = svc.Guardar(
                    pedido,
                    detalles,
                    operador,
                    out int idGuardado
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

                idPedido.Text = idGuardado.ToString();
                CargarPedido();

                MessageBox.Show(
                    "Pedido guardado correctamente.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual == null)
                {
                    MessageBox.Show(
                        "Cargue el pedido que desea actualizar.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                decimal valorDescuento;

                if (
                    mesa.SelectedValue == null
                    || !decimal.TryParse(descuento.Text, out valorDescuento)
                )
                {
                    MessageBox.Show(
                        "Complete la cabecera del pedido e ingrese un descuento valido.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Pedido pedido = new Pedido
                {
                    IdPedido = actual.IdPedido,
                    DniCliente = (string)cliente.SelectedValue,
                    IdMesa = (int)mesa.SelectedValue,
                    Descuento = valorDescuento,
                    TasaImpuesto = actual.TasaImpuesto,
                };

                (bool resultado, string mensaje) = svc.Guardar(
                    pedido,
                    detalles,
                    operador,
                    out int idGuardado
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

                idPedido.Text = idGuardado.ToString();
                CargarPedido();

                MessageBox.Show(
                    "Pedido actualizado correctamente.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }
    }
}
