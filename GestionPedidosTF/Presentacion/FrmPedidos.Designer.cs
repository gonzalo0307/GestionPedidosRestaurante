using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmPedidos
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblCabecera;
        private Panel lblCabeceraRegla;
        private Label lblMesa;
        private ComboBox mesa;
        private Label lblCliente;
        private ComboBox cliente;
        private Label lblDescuento;
        private Panel marcoDescuento;
        private TextBox descuento;
        private Label lblEstado;
        private Panel marcoEstadoPedido;
        private TextBox estadoPedido;
        private Label lblEstadoPago;
        private Panel marcoEstadoPago;
        private TextBox estadoPago;
        private Label lblProductos;
        private Panel lblProductosRegla;
        private Label lblOrden;
        private Panel lblOrdenRegla;
        private DataGridView productos;
        private DataGridView orden;
        private Label lblCantidad;
        private Panel marcoCantidad;
        private TextBox cantidad;
        private Button btnAgregar;
        private Button btnCambiar;
        private Button btnQuitar;
        private Label lblSubtotal;
        private Panel marcoTxtSubtotal;
        private TextBox txtSubtotal;
        private Label lblImpuesto;
        private Panel marcoTxtImpuesto;
        private TextBox txtImpuesto;
        private Label lblTotal;
        private Panel marcoTxtTotal;
        private TextBox txtTotal;
        private Button btnGuardar;
        private Label lblNumeroPedido;
        private Panel marcoIdPedido;
        private TextBox idPedido;
        private Button btnCargar;
        private Button btnActualizar;
        private Button btnNuevo;
        private Label lblAuditoria;
        private Panel lblAuditoriaRegla;
        private Label lblCreadoPorTitulo;
        private Label lblCreadoPor;
        private Label lblCreadoElTitulo;
        private Label lblCreadoEl;
        private Label lblModificadoPorTitulo;
        private Label lblModificadoPor;
        private Label lblModificadoElTitulo;
        private Label lblModificadoEl;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1032, 690);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(237, 243, 248);
            this.Text = "Registro de pedidos";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 47);
            this.lblTitulo.Text = "Registro de pedidos";
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(255, 255, 255);
            this.lblTitulo.Padding = new Padding(26, 0, 0, 0);
            this.lblTitulo.BackColor = Color.FromArgb(23, 59, 81);
            this.lblTitulo.AccessibleRole = AccessibleRole.StaticText;
            this.lblTitulo.TabIndex = 0;

            this.Controls.Add(this.lblTitulo);

            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Location = new Point(0, 47);
            this.lblSubtitulo.Size = new Size(1032, 28);
            this.lblSubtitulo.Text = "Seleccione una mesa y agregue los productos de la orden";
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = Color.FromArgb(223, 234, 243);
            this.lblSubtitulo.Padding = new Padding(28, 0, 0, 0);
            this.lblSubtitulo.BackColor = Color.FromArgb(23, 59, 81);
            this.lblSubtitulo.TabIndex = 1;

            this.Controls.Add(this.lblSubtitulo);

            this.lblCabecera = new System.Windows.Forms.Label();
            this.lblCabecera.Name = "lblCabecera";
            this.lblCabecera.Location = new Point(26, 89);
            this.lblCabecera.Size = new Size(980, 30);
            this.lblCabecera.Text = "Cabecera del pedido";
            this.lblCabecera.AutoSize = false;
            this.lblCabecera.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCabecera.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblCabecera.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCabecera.TabIndex = 2;

            this.Controls.Add(this.lblCabecera);

            this.lblCabeceraRegla = new System.Windows.Forms.Panel();
            this.lblCabeceraRegla.Name = "lblCabeceraRegla";
            this.lblCabeceraRegla.Location = new Point(26, 121);
            this.lblCabeceraRegla.Size = new Size(980, 1);
            this.lblCabeceraRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblCabeceraRegla.TabIndex = 3;
            this.lblCabeceraRegla.TabStop = false;
            this.Controls.Add(this.lblCabeceraRegla);

            this.lblMesa = new System.Windows.Forms.Label();
            this.lblMesa.Name = "lblMesa";
            this.lblMesa.Location = new Point(26, 124);
            this.lblMesa.Size = new Size(144, 18);
            this.lblMesa.Text = "Mesa";
            this.lblMesa.AutoSize = false;
            this.lblMesa.TextAlign = ContentAlignment.MiddleLeft;
            this.lblMesa.Font = new Font("Segoe UI", 10F);
            this.lblMesa.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblMesa.TabIndex = 4;

            this.Controls.Add(this.lblMesa);

            this.mesa = new System.Windows.Forms.ComboBox();
            this.mesa.Name = "mesa";
            this.mesa.Location = new Point(26, 149);
            this.mesa.Size = new Size(144, 32);
            this.mesa.Font = new Font("Segoe UI", 11F);
            this.mesa.ForeColor = Color.FromArgb(23, 49, 69);
            this.mesa.BackColor = Color.FromArgb(253, 254, 255);
            this.mesa.AccessibleName = "Mesa";
            this.mesa.FlatStyle = FlatStyle.Flat;
            this.mesa.DrawMode = DrawMode.OwnerDrawFixed;
            this.mesa.ItemHeight = 23;
            this.mesa.DropDownStyle = ComboBoxStyle.DropDownList;
            this.mesa.TabIndex = 5;
            this.Controls.Add(this.mesa);

            this.lblCliente = new System.Windows.Forms.Label();
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Location = new Point(180, 124);
            this.lblCliente.Size = new Size(245, 18);
            this.lblCliente.Text = "Cliente (opcional)";
            this.lblCliente.AutoSize = false;
            this.lblCliente.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCliente.Font = new Font("Segoe UI", 10F);
            this.lblCliente.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCliente.TabIndex = 6;

            this.Controls.Add(this.lblCliente);

            this.cliente = new System.Windows.Forms.ComboBox();
            this.cliente.Name = "cliente";
            this.cliente.Location = new Point(180, 149);
            this.cliente.Size = new Size(245, 32);
            this.cliente.Font = new Font("Segoe UI", 11F);
            this.cliente.ForeColor = Color.FromArgb(23, 49, 69);
            this.cliente.BackColor = Color.FromArgb(253, 254, 255);
            this.cliente.AccessibleName = "Cliente (opcional)";
            this.cliente.FlatStyle = FlatStyle.Flat;
            this.cliente.DrawMode = DrawMode.OwnerDrawFixed;
            this.cliente.ItemHeight = 23;
            this.cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cliente.TabIndex = 7;
            this.Controls.Add(this.cliente);

            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Location = new Point(436, 124);
            this.lblDescuento.Size = new Size(135, 18);
            this.lblDescuento.Text = "Descuento S/";
            this.lblDescuento.AutoSize = false;
            this.lblDescuento.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDescuento.Font = new Font("Segoe UI", 10F);
            this.lblDescuento.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblDescuento.TabIndex = 8;

            this.Controls.Add(this.lblDescuento);

            this.marcoDescuento = new System.Windows.Forms.Panel();
            this.marcoDescuento.Name = "marcoDescuento";
            this.marcoDescuento.Location = new Point(436, 149);
            this.marcoDescuento.Size = new Size(135, 32);
            this.marcoDescuento.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoDescuento.TabIndex = 9;
            this.Controls.Add(this.marcoDescuento);

            this.descuento = new System.Windows.Forms.TextBox();
            this.descuento.Name = "descuento";
            this.descuento.Location = new Point(7, 4);
            this.descuento.Size = new Size(121, 26);
            this.descuento.Font = new Font("Segoe UI", 11F);
            this.descuento.ForeColor = Color.FromArgb(23, 49, 69);
            this.descuento.BackColor = Color.FromArgb(253, 254, 255);
            this.descuento.AccessibleName = "Descuento S/";
            this.descuento.AutoSize = false;
            this.descuento.BorderStyle = BorderStyle.None;
            this.descuento.ReadOnly = false;
            this.descuento.Margin = new Padding(0);
            this.descuento.Text = "0";
            this.descuento.TabIndex = 10;
            this.marcoDescuento.Controls.Add(this.descuento);

            this.lblEstado = new System.Windows.Forms.Label();
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Location = new Point(583, 124);
            this.lblEstado.Size = new Size(203, 18);
            this.lblEstado.Text = "Estado del pedido";
            this.lblEstado.AutoSize = false;
            this.lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEstado.Font = new Font("Segoe UI", 10F);
            this.lblEstado.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblEstado.TabIndex = 11;

            this.Controls.Add(this.lblEstado);

            this.marcoEstadoPedido = new System.Windows.Forms.Panel();
            this.marcoEstadoPedido.Name = "marcoEstadoPedido";
            this.marcoEstadoPedido.Location = new Point(583, 149);
            this.marcoEstadoPedido.Size = new Size(203, 32);
            this.marcoEstadoPedido.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoEstadoPedido.TabIndex = 12;
            this.Controls.Add(this.marcoEstadoPedido);

            this.estadoPedido = new System.Windows.Forms.TextBox();
            this.estadoPedido.Name = "estadoPedido";
            this.estadoPedido.Location = new Point(7, 4);
            this.estadoPedido.Size = new Size(189, 26);
            this.estadoPedido.Font = new Font("Segoe UI", 11F);
            this.estadoPedido.ForeColor = Color.FromArgb(23, 49, 69);
            this.estadoPedido.BackColor = Color.FromArgb(217, 230, 240);
            this.estadoPedido.AccessibleName = "Estado del pedido";
            this.estadoPedido.AutoSize = false;
            this.estadoPedido.BorderStyle = BorderStyle.None;
            this.estadoPedido.ReadOnly = true;
            this.estadoPedido.Margin = new Padding(0);
            this.estadoPedido.Text = "En preparacion";
            this.estadoPedido.TabIndex = 13;
            this.marcoEstadoPedido.Controls.Add(this.estadoPedido);

            this.lblEstadoPago = new System.Windows.Forms.Label();
            this.lblEstadoPago.Name = "lblEstadoPago";
            this.lblEstadoPago.Location = new Point(798, 124);
            this.lblEstadoPago.Size = new Size(208, 18);
            this.lblEstadoPago.Text = "Estado del pago";
            this.lblEstadoPago.AutoSize = false;
            this.lblEstadoPago.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEstadoPago.Font = new Font("Segoe UI", 10F);
            this.lblEstadoPago.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblEstadoPago.TabIndex = 14;

            this.Controls.Add(this.lblEstadoPago);

            this.marcoEstadoPago = new System.Windows.Forms.Panel();
            this.marcoEstadoPago.Name = "marcoEstadoPago";
            this.marcoEstadoPago.Location = new Point(798, 149);
            this.marcoEstadoPago.Size = new Size(208, 32);
            this.marcoEstadoPago.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoEstadoPago.TabIndex = 15;
            this.Controls.Add(this.marcoEstadoPago);

            this.estadoPago = new System.Windows.Forms.TextBox();
            this.estadoPago.Name = "estadoPago";
            this.estadoPago.Location = new Point(7, 4);
            this.estadoPago.Size = new Size(194, 26);
            this.estadoPago.Font = new Font("Segoe UI", 11F);
            this.estadoPago.ForeColor = Color.FromArgb(23, 49, 69);
            this.estadoPago.BackColor = Color.FromArgb(217, 230, 240);
            this.estadoPago.AccessibleName = "Estado del pago";
            this.estadoPago.AutoSize = false;
            this.estadoPago.BorderStyle = BorderStyle.None;
            this.estadoPago.ReadOnly = true;
            this.estadoPago.Margin = new Padding(0);
            this.estadoPago.Text = "Pendiente";
            this.estadoPago.TabIndex = 16;
            this.marcoEstadoPago.Controls.Add(this.estadoPago);

            this.lblProductos = new System.Windows.Forms.Label();
            this.lblProductos.Name = "lblProductos";
            this.lblProductos.Location = new Point(26, 192);
            this.lblProductos.Size = new Size(472, 30);
            this.lblProductos.Text = "Productos disponibles";
            this.lblProductos.AutoSize = false;
            this.lblProductos.TextAlign = ContentAlignment.MiddleLeft;
            this.lblProductos.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblProductos.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblProductos.TabIndex = 17;

            this.Controls.Add(this.lblProductos);

            this.lblProductosRegla = new System.Windows.Forms.Panel();
            this.lblProductosRegla.Name = "lblProductosRegla";
            this.lblProductosRegla.Location = new Point(26, 224);
            this.lblProductosRegla.Size = new Size(472, 1);
            this.lblProductosRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblProductosRegla.TabIndex = 18;
            this.lblProductosRegla.TabStop = false;
            this.Controls.Add(this.lblProductosRegla);

            this.lblOrden = new System.Windows.Forms.Label();
            this.lblOrden.Name = "lblOrden";
            this.lblOrden.Location = new Point(518, 192);
            this.lblOrden.Size = new Size(488, 30);
            this.lblOrden.Text = "Detalle de la orden";
            this.lblOrden.AutoSize = false;
            this.lblOrden.TextAlign = ContentAlignment.MiddleLeft;
            this.lblOrden.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblOrden.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblOrden.TabIndex = 19;

            this.Controls.Add(this.lblOrden);

            this.lblOrdenRegla = new System.Windows.Forms.Panel();
            this.lblOrdenRegla.Name = "lblOrdenRegla";
            this.lblOrdenRegla.Location = new Point(518, 224);
            this.lblOrdenRegla.Size = new Size(488, 1);
            this.lblOrdenRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblOrdenRegla.TabIndex = 20;
            this.lblOrdenRegla.TabStop = false;
            this.Controls.Add(this.lblOrdenRegla);

            this.productos = new System.Windows.Forms.DataGridView();
            this.productos.Name = "productos";
            this.productos.Location = new Point(26, 233);
            this.productos.Size = new Size(472, 140);
            this.productos.ReadOnly = true;
            this.productos.MultiSelect = false;
            this.productos.RowHeadersVisible = false;
            this.productos.AllowUserToAddRows = false;
            this.productos.AllowUserToDeleteRows = false;
            this.productos.AllowUserToResizeRows = false;
            this.productos.AllowUserToResizeColumns = false;
            this.productos.EnableHeadersVisualStyles = false;
            this.productos.BackgroundColor = Color.FromArgb(253, 254, 255);
            this.productos.BorderStyle = BorderStyle.None;
            this.productos.GridColor = Color.FromArgb(204, 219, 231);
            this.productos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.productos.ColumnHeadersHeight = 28;
            this.productos.RowTemplate.Height = 26;
            this.productos.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            this.productos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.productos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.productos.ScrollBars = ScrollBars.Vertical;
            this.productos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.productos.Font = new Font("Segoe UI", 11F);
            this.productos.DefaultCellStyle.BackColor = Color.FromArgb(253, 254, 255);
            this.productos.DefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.productos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 237, 249);
            this.productos.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 49, 69);
            this.productos.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            this.productos.DefaultCellStyle.Padding = new Padding(5, 4, 0, 0);
            this.productos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(217, 230, 240);
            this.productos.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.productos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.productos.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            this.productos.TabIndex = 21;
            this.Controls.Add(this.productos);

            this.orden = new System.Windows.Forms.DataGridView();
            this.orden.Name = "orden";
            this.orden.Location = new Point(518, 233);
            this.orden.Size = new Size(488, 140);
            this.orden.ReadOnly = true;
            this.orden.MultiSelect = false;
            this.orden.RowHeadersVisible = false;
            this.orden.AllowUserToAddRows = false;
            this.orden.AllowUserToDeleteRows = false;
            this.orden.AllowUserToResizeRows = false;
            this.orden.AllowUserToResizeColumns = false;
            this.orden.EnableHeadersVisualStyles = false;
            this.orden.BackgroundColor = Color.FromArgb(253, 254, 255);
            this.orden.BorderStyle = BorderStyle.None;
            this.orden.GridColor = Color.FromArgb(204, 219, 231);
            this.orden.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.orden.ColumnHeadersHeight = 28;
            this.orden.RowTemplate.Height = 28;
            this.orden.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            this.orden.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.orden.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.orden.ScrollBars = ScrollBars.Vertical;
            this.orden.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.orden.Font = new Font("Segoe UI", 11F);
            this.orden.DefaultCellStyle.BackColor = Color.FromArgb(253, 254, 255);
            this.orden.DefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.orden.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 237, 249);
            this.orden.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 49, 69);
            this.orden.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            this.orden.DefaultCellStyle.Padding = new Padding(5, 4, 0, 0);
            this.orden.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(217, 230, 240);
            this.orden.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.orden.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.orden.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            this.orden.TabIndex = 22;
            this.Controls.Add(this.orden);

            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Location = new Point(26, 380);
            this.lblCantidad.Size = new Size(88, 18);
            this.lblCantidad.Text = "Cantidad";
            this.lblCantidad.AutoSize = false;
            this.lblCantidad.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCantidad.Font = new Font("Segoe UI", 10F);
            this.lblCantidad.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCantidad.TabIndex = 23;

            this.Controls.Add(this.lblCantidad);

            this.marcoCantidad = new System.Windows.Forms.Panel();
            this.marcoCantidad.Name = "marcoCantidad";
            this.marcoCantidad.Location = new Point(26, 404);
            this.marcoCantidad.Size = new Size(88, 32);
            this.marcoCantidad.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoCantidad.TabIndex = 24;
            this.Controls.Add(this.marcoCantidad);

            this.cantidad = new System.Windows.Forms.TextBox();
            this.cantidad.Name = "cantidad";
            this.cantidad.Location = new Point(7, 4);
            this.cantidad.Size = new Size(74, 26);
            this.cantidad.Font = new Font("Segoe UI", 11F);
            this.cantidad.ForeColor = Color.FromArgb(23, 49, 69);
            this.cantidad.BackColor = Color.FromArgb(253, 254, 255);
            this.cantidad.AccessibleName = "Cantidad";
            this.cantidad.AutoSize = false;
            this.cantidad.BorderStyle = BorderStyle.None;
            this.cantidad.ReadOnly = false;
            this.cantidad.Margin = new Padding(0);
            this.cantidad.Text = "1";
            this.cantidad.TabIndex = 25;
            this.marcoCantidad.Controls.Add(this.cantidad);

            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Location = new Point(128, 404);
            this.btnAgregar.Size = new Size(117, 35);
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.FlatStyle = FlatStyle.Flat;
            this.btnAgregar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnAgregar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnAgregar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.TabIndex = 26;
            this.Controls.Add(this.btnAgregar);

            this.btnCambiar = new System.Windows.Forms.Button();
            this.btnCambiar.Name = "btnCambiar";
            this.btnCambiar.Location = new Point(518, 404);
            this.btnCambiar.Size = new Size(156, 35);
            this.btnCambiar.Text = "Cambiar cantidad";
            this.btnCambiar.FlatStyle = FlatStyle.Flat;
            this.btnCambiar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnCambiar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnCambiar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnCambiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCambiar.UseVisualStyleBackColor = false;
            this.btnCambiar.TabIndex = 27;
            this.Controls.Add(this.btnCambiar);

            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Location = new Point(690, 404);
            this.btnQuitar.Size = new Size(138, 35);
            this.btnQuitar.Text = "Quitar detalle";
            this.btnQuitar.FlatStyle = FlatStyle.Flat;
            this.btnQuitar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnQuitar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnQuitar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnQuitar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnQuitar.UseVisualStyleBackColor = false;
            this.btnQuitar.TabIndex = 28;
            this.Controls.Add(this.btnQuitar);

            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Location = new Point(26, 450);
            this.lblSubtotal.Size = new Size(161, 18);
            this.lblSubtotal.Text = "Subtotal";
            this.lblSubtotal.AutoSize = false;
            this.lblSubtotal.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtotal.Font = new Font("Segoe UI", 10F);
            this.lblSubtotal.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblSubtotal.TabIndex = 29;

            this.Controls.Add(this.lblSubtotal);

            this.marcoTxtSubtotal = new System.Windows.Forms.Panel();
            this.marcoTxtSubtotal.Name = "marcoTxtSubtotal";
            this.marcoTxtSubtotal.Location = new Point(26, 474);
            this.marcoTxtSubtotal.Size = new Size(161, 32);
            this.marcoTxtSubtotal.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoTxtSubtotal.TabIndex = 30;
            this.Controls.Add(this.marcoTxtSubtotal);

            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.Location = new Point(7, 4);
            this.txtSubtotal.Size = new Size(147, 26);
            this.txtSubtotal.Font = new Font("Segoe UI", 11F);
            this.txtSubtotal.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtSubtotal.BackColor = Color.FromArgb(217, 230, 240);
            this.txtSubtotal.AccessibleName = "Subtotal";
            this.txtSubtotal.AutoSize = false;
            this.txtSubtotal.BorderStyle = BorderStyle.None;
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Margin = new Padding(0);
            this.txtSubtotal.Text = "0.00";
            this.txtSubtotal.TabIndex = 31;
            this.marcoTxtSubtotal.Controls.Add(this.txtSubtotal);

            this.lblImpuesto = new System.Windows.Forms.Label();
            this.lblImpuesto.Name = "lblImpuesto";
            this.lblImpuesto.Location = new Point(205, 450);
            this.lblImpuesto.Size = new Size(161, 18);
            this.lblImpuesto.Text = "Impuesto (18 %)";
            this.lblImpuesto.AutoSize = false;
            this.lblImpuesto.TextAlign = ContentAlignment.MiddleLeft;
            this.lblImpuesto.Font = new Font("Segoe UI", 10F);
            this.lblImpuesto.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblImpuesto.TabIndex = 32;

            this.Controls.Add(this.lblImpuesto);

            this.marcoTxtImpuesto = new System.Windows.Forms.Panel();
            this.marcoTxtImpuesto.Name = "marcoTxtImpuesto";
            this.marcoTxtImpuesto.Location = new Point(205, 474);
            this.marcoTxtImpuesto.Size = new Size(161, 32);
            this.marcoTxtImpuesto.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoTxtImpuesto.TabIndex = 33;
            this.Controls.Add(this.marcoTxtImpuesto);

            this.txtImpuesto = new System.Windows.Forms.TextBox();
            this.txtImpuesto.Name = "txtImpuesto";
            this.txtImpuesto.Location = new Point(7, 4);
            this.txtImpuesto.Size = new Size(147, 26);
            this.txtImpuesto.Font = new Font("Segoe UI", 11F);
            this.txtImpuesto.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtImpuesto.BackColor = Color.FromArgb(217, 230, 240);
            this.txtImpuesto.AccessibleName = "Impuesto (18 %)";
            this.txtImpuesto.AutoSize = false;
            this.txtImpuesto.BorderStyle = BorderStyle.None;
            this.txtImpuesto.ReadOnly = true;
            this.txtImpuesto.Margin = new Padding(0);
            this.txtImpuesto.Text = "0.00";
            this.txtImpuesto.TabIndex = 34;
            this.marcoTxtImpuesto.Controls.Add(this.txtImpuesto);

            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Location = new Point(385, 450);
            this.lblTotal.Size = new Size(161, 18);
            this.lblTotal.Text = "Total";
            this.lblTotal.AutoSize = false;
            this.lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTotal.Font = new Font("Segoe UI", 10F);
            this.lblTotal.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblTotal.TabIndex = 35;

            this.Controls.Add(this.lblTotal);

            this.marcoTxtTotal = new System.Windows.Forms.Panel();
            this.marcoTxtTotal.Name = "marcoTxtTotal";
            this.marcoTxtTotal.Location = new Point(385, 474);
            this.marcoTxtTotal.Size = new Size(161, 32);
            this.marcoTxtTotal.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoTxtTotal.TabIndex = 36;
            this.Controls.Add(this.marcoTxtTotal);

            this.txtTotal = new System.Windows.Forms.TextBox();
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Location = new Point(7, 4);
            this.txtTotal.Size = new Size(147, 26);
            this.txtTotal.Font = new Font("Segoe UI", 11F);
            this.txtTotal.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtTotal.BackColor = Color.FromArgb(217, 230, 240);
            this.txtTotal.AccessibleName = "Total";
            this.txtTotal.AutoSize = false;
            this.txtTotal.BorderStyle = BorderStyle.None;
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Margin = new Padding(0);
            this.txtTotal.Text = "0.00";
            this.txtTotal.TabIndex = 37;
            this.marcoTxtTotal.Controls.Add(this.txtTotal);

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Location = new Point(782, 472);
            this.btnGuardar.Size = new Size(224, 35);
            this.btnGuardar.Text = "Guardar pedido";
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnGuardar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnGuardar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.TabIndex = 38;
            this.Controls.Add(this.btnGuardar);

            this.lblNumeroPedido = new System.Windows.Forms.Label();
            this.lblNumeroPedido.Name = "lblNumeroPedido";
            this.lblNumeroPedido.Location = new Point(26, 514);
            this.lblNumeroPedido.Size = new Size(194, 18);
            this.lblNumeroPedido.Text = "N.° pedido para editar";
            this.lblNumeroPedido.AutoSize = false;
            this.lblNumeroPedido.TextAlign = ContentAlignment.MiddleLeft;
            this.lblNumeroPedido.Font = new Font("Segoe UI", 10F);
            this.lblNumeroPedido.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblNumeroPedido.TabIndex = 39;

            this.Controls.Add(this.lblNumeroPedido);

            this.marcoIdPedido = new System.Windows.Forms.Panel();
            this.marcoIdPedido.Name = "marcoIdPedido";
            this.marcoIdPedido.Location = new Point(26, 539);
            this.marcoIdPedido.Size = new Size(194, 32);
            this.marcoIdPedido.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoIdPedido.TabIndex = 40;
            this.Controls.Add(this.marcoIdPedido);

            this.idPedido = new System.Windows.Forms.TextBox();
            this.idPedido.Name = "idPedido";
            this.idPedido.Location = new Point(7, 4);
            this.idPedido.Size = new Size(180, 26);
            this.idPedido.Font = new Font("Segoe UI", 11F);
            this.idPedido.ForeColor = Color.FromArgb(23, 49, 69);
            this.idPedido.BackColor = Color.FromArgb(253, 254, 255);
            this.idPedido.AccessibleName = "N.° pedido para editar";
            this.idPedido.AutoSize = false;
            this.idPedido.BorderStyle = BorderStyle.None;
            this.idPedido.ReadOnly = false;
            this.idPedido.Margin = new Padding(0);
            this.idPedido.Text = "";
            this.idPedido.TabIndex = 41;
            this.marcoIdPedido.Controls.Add(this.idPedido);

            this.btnCargar = new System.Windows.Forms.Button();
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Location = new Point(240, 539);
            this.btnCargar.Size = new Size(149, 35);
            this.btnCargar.Text = "Cargar pedido";
            this.btnCargar.FlatStyle = FlatStyle.Flat;
            this.btnCargar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnCargar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnCargar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnCargar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCargar.UseVisualStyleBackColor = false;
            this.btnCargar.TabIndex = 42;
            this.Controls.Add(this.btnCargar);

            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Location = new Point(399, 539);
            this.btnActualizar.Size = new Size(147, 35);
            this.btnActualizar.Text = "Actualizar pedido";
            this.btnActualizar.FlatStyle = FlatStyle.Flat;
            this.btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnActualizar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnActualizar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.TabIndex = 43;
            this.Controls.Add(this.btnActualizar);

            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Location = new Point(558, 539);
            this.btnNuevo.Size = new Size(147, 35);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnNuevo.BackColor = Color.FromArgb(253, 254, 255);
            this.btnNuevo.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.TabIndex = 44;
            this.Controls.Add(this.btnNuevo);

            this.lblAuditoria = new System.Windows.Forms.Label();
            this.lblAuditoria.Name = "lblAuditoria";
            this.lblAuditoria.Location = new Point(26, 581);
            this.lblAuditoria.Size = new Size(980, 30);
            this.lblAuditoria.Text = "Auditoria · Solo lectura";
            this.lblAuditoria.AutoSize = false;
            this.lblAuditoria.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAuditoria.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblAuditoria.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblAuditoria.TabIndex = 45;

            this.Controls.Add(this.lblAuditoria);

            this.lblAuditoriaRegla = new System.Windows.Forms.Panel();
            this.lblAuditoriaRegla.Name = "lblAuditoriaRegla";
            this.lblAuditoriaRegla.Location = new Point(26, 612);
            this.lblAuditoriaRegla.Size = new Size(980, 1);
            this.lblAuditoriaRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblAuditoriaRegla.TabIndex = 46;
            this.lblAuditoriaRegla.TabStop = false;
            this.Controls.Add(this.lblAuditoriaRegla);

            this.lblCreadoPorTitulo = new System.Windows.Forms.Label();
            this.lblCreadoPorTitulo.Name = "lblCreadoPorTitulo";
            this.lblCreadoPorTitulo.Location = new Point(26, 620);
            this.lblCreadoPorTitulo.Size = new Size(234, 19);
            this.lblCreadoPorTitulo.Text = "Creado por";
            this.lblCreadoPorTitulo.AutoSize = false;
            this.lblCreadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoPorTitulo.TabIndex = 47;

            this.Controls.Add(this.lblCreadoPorTitulo);

            this.lblCreadoPor = new System.Windows.Forms.Label();
            this.lblCreadoPor.Name = "lblCreadoPor";
            this.lblCreadoPor.Location = new Point(26, 640);
            this.lblCreadoPor.Size = new Size(234, 32);
            this.lblCreadoPor.Text = "—";
            this.lblCreadoPor.AutoSize = false;
            this.lblCreadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoPor.TabIndex = 48;
            this.Controls.Add(this.lblCreadoPor);

            this.lblCreadoElTitulo = new System.Windows.Forms.Label();
            this.lblCreadoElTitulo.Name = "lblCreadoElTitulo";
            this.lblCreadoElTitulo.Location = new Point(275, 620);
            this.lblCreadoElTitulo.Size = new Size(234, 19);
            this.lblCreadoElTitulo.Text = "Creado el";
            this.lblCreadoElTitulo.AutoSize = false;
            this.lblCreadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoElTitulo.TabIndex = 49;

            this.Controls.Add(this.lblCreadoElTitulo);

            this.lblCreadoEl = new System.Windows.Forms.Label();
            this.lblCreadoEl.Name = "lblCreadoEl";
            this.lblCreadoEl.Location = new Point(275, 640);
            this.lblCreadoEl.Size = new Size(234, 32);
            this.lblCreadoEl.Text = "—";
            this.lblCreadoEl.AutoSize = false;
            this.lblCreadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoEl.TabIndex = 50;
            this.Controls.Add(this.lblCreadoEl);

            this.lblModificadoPorTitulo = new System.Windows.Forms.Label();
            this.lblModificadoPorTitulo.Name = "lblModificadoPorTitulo";
            this.lblModificadoPorTitulo.Location = new Point(524, 620);
            this.lblModificadoPorTitulo.Size = new Size(234, 19);
            this.lblModificadoPorTitulo.Text = "Modificado por";
            this.lblModificadoPorTitulo.AutoSize = false;
            this.lblModificadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoPorTitulo.TabIndex = 51;

            this.Controls.Add(this.lblModificadoPorTitulo);

            this.lblModificadoPor = new System.Windows.Forms.Label();
            this.lblModificadoPor.Name = "lblModificadoPor";
            this.lblModificadoPor.Location = new Point(524, 640);
            this.lblModificadoPor.Size = new Size(234, 32);
            this.lblModificadoPor.Text = "—";
            this.lblModificadoPor.AutoSize = false;
            this.lblModificadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoPor.TabIndex = 52;
            this.Controls.Add(this.lblModificadoPor);

            this.lblModificadoElTitulo = new System.Windows.Forms.Label();
            this.lblModificadoElTitulo.Name = "lblModificadoElTitulo";
            this.lblModificadoElTitulo.Location = new Point(772, 620);
            this.lblModificadoElTitulo.Size = new Size(234, 19);
            this.lblModificadoElTitulo.Text = "Modificado el";
            this.lblModificadoElTitulo.AutoSize = false;
            this.lblModificadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoElTitulo.TabIndex = 53;

            this.Controls.Add(this.lblModificadoElTitulo);

            this.lblModificadoEl = new System.Windows.Forms.Label();
            this.lblModificadoEl.Name = "lblModificadoEl";
            this.lblModificadoEl.Location = new Point(772, 640);
            this.lblModificadoEl.Size = new Size(234, 32);
            this.lblModificadoEl.Text = "—";
            this.lblModificadoEl.AutoSize = false;
            this.lblModificadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoEl.TabIndex = 54;
            this.Controls.Add(this.lblModificadoEl);

            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            this.btnCambiar.Click += new System.EventHandler(this.btnCambiar_Click);
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            this.descuento.TextChanged += new System.EventHandler(this.descuento_TextChanged);
            this.idPedido.KeyDown += new System.Windows.Forms.KeyEventHandler(this.idPedido_KeyDown);

            this.ResumeLayout(false);
        }
    }
}
