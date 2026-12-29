using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmCobros
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblFiltros;
        private Panel lblFiltrosRegla;
        private Label lblBuscar;
        private Panel marcoBuscar;
        private TextBox buscar;
        private Label lblCliente;
        private ComboBox cliente;
        private Button btnBuscar;
        private DataGridView grid;
        private Label lblDetalle;
        private Panel lblDetalleRegla;
        private Label lblPedidoSeleccionado;
        private Panel marcoPedidoSeleccionado;
        private TextBox pedidoSeleccionado;
        private Label lblTotal;
        private Panel marcoTotal;
        private TextBox total;
        private Label lblMetodo;
        private ComboBox metodo;
        private Label lblRecibido;
        private Panel marcoRecibido;
        private TextBox recibido;
        private Label lblCambio;
        private Panel marcoCambio;
        private TextBox cambio;
        private Button btnConfirmar;
        private Button btnLimpiar;
        private Button btnActualizar;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1032, 690);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(237, 243, 248);
            this.Text = "Registro de cobros";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 47);
            this.lblTitulo.Text = "Registro de cobros";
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
            this.lblSubtitulo.Text = "Pedidos entregados y pendientes de pago";
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = Color.FromArgb(223, 234, 243);
            this.lblSubtitulo.Padding = new Padding(28, 0, 0, 0);
            this.lblSubtitulo.BackColor = Color.FromArgb(23, 59, 81);
            this.lblSubtitulo.TabIndex = 1;

            this.Controls.Add(this.lblSubtitulo);

            this.lblFiltros = new System.Windows.Forms.Label();
            this.lblFiltros.Name = "lblFiltros";
            this.lblFiltros.Location = new Point(26, 93);
            this.lblFiltros.Size = new Size(980, 30);
            this.lblFiltros.Text = "Filtros";
            this.lblFiltros.AutoSize = false;
            this.lblFiltros.TextAlign = ContentAlignment.MiddleLeft;
            this.lblFiltros.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblFiltros.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblFiltros.TabIndex = 2;

            this.Controls.Add(this.lblFiltros);

            this.lblFiltrosRegla = new System.Windows.Forms.Panel();
            this.lblFiltrosRegla.Name = "lblFiltrosRegla";
            this.lblFiltrosRegla.Location = new Point(26, 124);
            this.lblFiltrosRegla.Size = new Size(980, 1);
            this.lblFiltrosRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblFiltrosRegla.TabIndex = 3;
            this.lblFiltrosRegla.TabStop = false;
            this.Controls.Add(this.lblFiltrosRegla);

            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Location = new Point(26, 126);
            this.lblBuscar.Size = new Size(196, 18);
            this.lblBuscar.Text = "N.° pedido";
            this.lblBuscar.AutoSize = false;
            this.lblBuscar.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBuscar.Font = new Font("Segoe UI", 10F);
            this.lblBuscar.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblBuscar.TabIndex = 4;

            this.Controls.Add(this.lblBuscar);

            this.marcoBuscar = new System.Windows.Forms.Panel();
            this.marcoBuscar.Name = "marcoBuscar";
            this.marcoBuscar.Location = new Point(26, 150);
            this.marcoBuscar.Size = new Size(196, 32);
            this.marcoBuscar.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoBuscar.TabIndex = 5;
            this.Controls.Add(this.marcoBuscar);

            this.buscar = new System.Windows.Forms.TextBox();
            this.buscar.Name = "buscar";
            this.buscar.Location = new Point(7, 4);
            this.buscar.Size = new Size(182, 26);
            this.buscar.Font = new Font("Segoe UI", 11F);
            this.buscar.ForeColor = Color.FromArgb(23, 49, 69);
            this.buscar.BackColor = Color.FromArgb(253, 254, 255);
            this.buscar.AccessibleName = "N.° pedido";
            this.buscar.AutoSize = false;
            this.buscar.BorderStyle = BorderStyle.None;
            this.buscar.ReadOnly = false;
            this.buscar.Margin = new Padding(0);
            this.buscar.TabIndex = 6;
            this.marcoBuscar.Controls.Add(this.buscar);

            this.lblCliente = new System.Windows.Forms.Label();
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Location = new Point(242, 126);
            this.lblCliente.Size = new Size(266, 18);
            this.lblCliente.Text = "Cliente";
            this.lblCliente.AutoSize = false;
            this.lblCliente.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCliente.Font = new Font("Segoe UI", 10F);
            this.lblCliente.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCliente.TabIndex = 7;

            this.Controls.Add(this.lblCliente);

            this.cliente = new System.Windows.Forms.ComboBox();
            this.cliente.Name = "cliente";
            this.cliente.Location = new Point(242, 150);
            this.cliente.Size = new Size(266, 32);
            this.cliente.Font = new Font("Segoe UI", 11F);
            this.cliente.ForeColor = Color.FromArgb(23, 49, 69);
            this.cliente.BackColor = Color.FromArgb(253, 254, 255);
            this.cliente.AccessibleName = "Cliente";
            this.cliente.FlatStyle = FlatStyle.Flat;
            this.cliente.DrawMode = DrawMode.OwnerDrawFixed;
            this.cliente.ItemHeight = 23;
            this.cliente.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cliente.TabIndex = 8;
            this.Controls.Add(this.cliente);

            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new Point(530, 150);
            this.btnBuscar.Size = new Size(184, 35);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.FlatStyle = FlatStyle.Flat;
            this.btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnBuscar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnBuscar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.TabIndex = 9;
            this.Controls.Add(this.btnBuscar);

            this.grid = new System.Windows.Forms.DataGridView();
            this.grid.Name = "grid";
            this.grid.Location = new Point(26, 222);
            this.grid.Size = new Size(980, 166);
            this.grid.ReadOnly = true;
            this.grid.MultiSelect = false;
            this.grid.RowHeadersVisible = false;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AllowUserToResizeColumns = false;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.BackgroundColor = Color.FromArgb(253, 254, 255);
            this.grid.BorderStyle = BorderStyle.None;
            this.grid.GridColor = Color.FromArgb(204, 219, 231);
            this.grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.ColumnHeadersHeight = 33;
            this.grid.RowTemplate.Height = 33;
            this.grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            this.grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.ScrollBars = ScrollBars.Vertical;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.grid.Font = new Font("Segoe UI", 11F);
            this.grid.DefaultCellStyle.BackColor = Color.FromArgb(253, 254, 255);
            this.grid.DefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 237, 249);
            this.grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 49, 69);
            this.grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            this.grid.DefaultCellStyle.Padding = new Padding(5, 4, 0, 0);
            this.grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(217, 230, 240);
            this.grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            this.grid.TabIndex = 10;
            this.Controls.Add(this.grid);

            this.lblDetalle = new System.Windows.Forms.Label();
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Location = new Point(26, 410);
            this.lblDetalle.Size = new Size(980, 30);
            this.lblDetalle.Text = "Detalle del cobro";
            this.lblDetalle.AutoSize = false;
            this.lblDetalle.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDetalle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblDetalle.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblDetalle.TabIndex = 11;

            this.Controls.Add(this.lblDetalle);

            this.lblDetalleRegla = new System.Windows.Forms.Panel();
            this.lblDetalleRegla.Name = "lblDetalleRegla";
            this.lblDetalleRegla.Location = new Point(26, 441);
            this.lblDetalleRegla.Size = new Size(980, 1);
            this.lblDetalleRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblDetalleRegla.TabIndex = 12;
            this.lblDetalleRegla.TabStop = false;
            this.Controls.Add(this.lblDetalleRegla);

            this.lblPedidoSeleccionado = new System.Windows.Forms.Label();
            this.lblPedidoSeleccionado.Name = "lblPedidoSeleccionado";
            this.lblPedidoSeleccionado.Location = new Point(26, 446);
            this.lblPedidoSeleccionado.Size = new Size(243, 18);
            this.lblPedidoSeleccionado.Text = "Pedido seleccionado";
            this.lblPedidoSeleccionado.AutoSize = false;
            this.lblPedidoSeleccionado.TextAlign = ContentAlignment.MiddleLeft;
            this.lblPedidoSeleccionado.Font = new Font("Segoe UI", 10F);
            this.lblPedidoSeleccionado.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblPedidoSeleccionado.TabIndex = 13;

            this.Controls.Add(this.lblPedidoSeleccionado);

            this.marcoPedidoSeleccionado = new System.Windows.Forms.Panel();
            this.marcoPedidoSeleccionado.Name = "marcoPedidoSeleccionado";
            this.marcoPedidoSeleccionado.Location = new Point(26, 471);
            this.marcoPedidoSeleccionado.Size = new Size(243, 32);
            this.marcoPedidoSeleccionado.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoPedidoSeleccionado.TabIndex = 14;
            this.Controls.Add(this.marcoPedidoSeleccionado);

            this.pedidoSeleccionado = new System.Windows.Forms.TextBox();
            this.pedidoSeleccionado.Name = "pedidoSeleccionado";
            this.pedidoSeleccionado.Location = new Point(7, 4);
            this.pedidoSeleccionado.Size = new Size(229, 26);
            this.pedidoSeleccionado.Font = new Font("Segoe UI", 11F);
            this.pedidoSeleccionado.ForeColor = Color.FromArgb(23, 49, 69);
            this.pedidoSeleccionado.BackColor = Color.FromArgb(217, 230, 240);
            this.pedidoSeleccionado.AccessibleName = "Pedido seleccionado";
            this.pedidoSeleccionado.AutoSize = false;
            this.pedidoSeleccionado.BorderStyle = BorderStyle.None;
            this.pedidoSeleccionado.ReadOnly = true;
            this.pedidoSeleccionado.Margin = new Padding(0);
            this.pedidoSeleccionado.TabIndex = 15;
            this.marcoPedidoSeleccionado.Controls.Add(this.pedidoSeleccionado);

            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Location = new Point(284, 446);
            this.lblTotal.Size = new Size(228, 18);
            this.lblTotal.Text = "Total a cobrar";
            this.lblTotal.AutoSize = false;
            this.lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTotal.Font = new Font("Segoe UI", 10F);
            this.lblTotal.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblTotal.TabIndex = 16;

            this.Controls.Add(this.lblTotal);

            this.marcoTotal = new System.Windows.Forms.Panel();
            this.marcoTotal.Name = "marcoTotal";
            this.marcoTotal.Location = new Point(284, 471);
            this.marcoTotal.Size = new Size(228, 32);
            this.marcoTotal.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoTotal.TabIndex = 17;
            this.Controls.Add(this.marcoTotal);

            this.total = new System.Windows.Forms.TextBox();
            this.total.Name = "total";
            this.total.Location = new Point(7, 4);
            this.total.Size = new Size(214, 26);
            this.total.Font = new Font("Segoe UI", 11F);
            this.total.ForeColor = Color.FromArgb(23, 49, 69);
            this.total.BackColor = Color.FromArgb(217, 230, 240);
            this.total.AccessibleName = "Total a cobrar";
            this.total.AutoSize = false;
            this.total.BorderStyle = BorderStyle.None;
            this.total.ReadOnly = true;
            this.total.Margin = new Padding(0);
            this.total.TabIndex = 18;
            this.marcoTotal.Controls.Add(this.total);

            this.lblMetodo = new System.Windows.Forms.Label();
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Location = new Point(527, 446);
            this.lblMetodo.Size = new Size(238, 18);
            this.lblMetodo.Text = "Metodo de pago";
            this.lblMetodo.AutoSize = false;
            this.lblMetodo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblMetodo.Font = new Font("Segoe UI", 10F);
            this.lblMetodo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblMetodo.TabIndex = 19;

            this.Controls.Add(this.lblMetodo);

            this.metodo = new System.Windows.Forms.ComboBox();
            this.metodo.Name = "metodo";
            this.metodo.Location = new Point(527, 471);
            this.metodo.Size = new Size(238, 32);
            this.metodo.Font = new Font("Segoe UI", 11F);
            this.metodo.ForeColor = Color.FromArgb(23, 49, 69);
            this.metodo.BackColor = Color.FromArgb(253, 254, 255);
            this.metodo.AccessibleName = "Metodo de pago";
            this.metodo.FlatStyle = FlatStyle.Flat;
            this.metodo.DrawMode = DrawMode.OwnerDrawFixed;
            this.metodo.ItemHeight = 23;
            this.metodo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.metodo.Items.AddRange(new object[] { "Efectivo", "Yape", "Plin"});
            this.metodo.TabIndex = 20;
            this.Controls.Add(this.metodo);

            this.lblRecibido = new System.Windows.Forms.Label();
            this.lblRecibido.Name = "lblRecibido";
            this.lblRecibido.Location = new Point(26, 513);
            this.lblRecibido.Size = new Size(243, 18);
            this.lblRecibido.Text = "Monto recibido S/";
            this.lblRecibido.AutoSize = false;
            this.lblRecibido.TextAlign = ContentAlignment.MiddleLeft;
            this.lblRecibido.Font = new Font("Segoe UI", 10F);
            this.lblRecibido.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblRecibido.TabIndex = 21;

            this.Controls.Add(this.lblRecibido);

            this.marcoRecibido = new System.Windows.Forms.Panel();
            this.marcoRecibido.Name = "marcoRecibido";
            this.marcoRecibido.Location = new Point(26, 537);
            this.marcoRecibido.Size = new Size(243, 32);
            this.marcoRecibido.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoRecibido.TabIndex = 22;
            this.Controls.Add(this.marcoRecibido);

            this.recibido = new System.Windows.Forms.TextBox();
            this.recibido.Name = "recibido";
            this.recibido.Location = new Point(7, 4);
            this.recibido.Size = new Size(229, 26);
            this.recibido.Font = new Font("Segoe UI", 11F);
            this.recibido.ForeColor = Color.FromArgb(23, 49, 69);
            this.recibido.BackColor = Color.FromArgb(253, 254, 255);
            this.recibido.AccessibleName = "Monto recibido S/";
            this.recibido.AutoSize = false;
            this.recibido.BorderStyle = BorderStyle.None;
            this.recibido.ReadOnly = false;
            this.recibido.Margin = new Padding(0);
            this.recibido.TabIndex = 23;
            this.marcoRecibido.Controls.Add(this.recibido);

            this.lblCambio = new System.Windows.Forms.Label();
            this.lblCambio.Name = "lblCambio";
            this.lblCambio.Location = new Point(284, 513);
            this.lblCambio.Size = new Size(228, 18);
            this.lblCambio.Text = "Cambio S/";
            this.lblCambio.AutoSize = false;
            this.lblCambio.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCambio.Font = new Font("Segoe UI", 10F);
            this.lblCambio.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCambio.TabIndex = 24;

            this.Controls.Add(this.lblCambio);

            this.marcoCambio = new System.Windows.Forms.Panel();
            this.marcoCambio.Name = "marcoCambio";
            this.marcoCambio.Location = new Point(284, 537);
            this.marcoCambio.Size = new Size(228, 32);
            this.marcoCambio.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoCambio.TabIndex = 25;
            this.Controls.Add(this.marcoCambio);

            this.cambio = new System.Windows.Forms.TextBox();
            this.cambio.Name = "cambio";
            this.cambio.Location = new Point(7, 4);
            this.cambio.Size = new Size(214, 26);
            this.cambio.Font = new Font("Segoe UI", 11F);
            this.cambio.ForeColor = Color.FromArgb(23, 49, 69);
            this.cambio.BackColor = Color.FromArgb(217, 230, 240);
            this.cambio.AccessibleName = "Cambio S/";
            this.cambio.AutoSize = false;
            this.cambio.BorderStyle = BorderStyle.None;
            this.cambio.ReadOnly = true;
            this.cambio.Margin = new Padding(0);
            this.cambio.TabIndex = 26;
            this.marcoCambio.Controls.Add(this.cambio);

            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Location = new Point(26, 597);
            this.btnConfirmar.Size = new Size(214, 35);
            this.btnConfirmar.Text = "Registrar cobro";
            this.btnConfirmar.FlatStyle = FlatStyle.Flat;
            this.btnConfirmar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnConfirmar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnConfirmar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnConfirmar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnConfirmar.UseVisualStyleBackColor = false;
            this.btnConfirmar.TabIndex = 27;
            this.Controls.Add(this.btnConfirmar);

            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Location = new Point(254, 597);
            this.btnLimpiar.Size = new Size(168, 35);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.FlatStyle = FlatStyle.Flat;
            this.btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnLimpiar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnLimpiar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.TabIndex = 28;
            this.Controls.Add(this.btnLimpiar);

            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Location = new Point(438, 597);
            this.btnActualizar.Size = new Size(149, 35);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.FlatStyle = FlatStyle.Flat;
            this.btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnActualizar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnActualizar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.TabIndex = 29;
            this.Controls.Add(this.btnActualizar);

            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            this.metodo.SelectedIndexChanged += new System.EventHandler(this.metodo_SelectedIndexChanged);
            this.recibido.TextChanged += new System.EventHandler(this.recibido_TextChanged);
            this.buscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.buscar_KeyDown);

            this.ResumeLayout(false);
        }
    }
}
