using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmSeguimiento
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblFiltros;
        private Panel lblFiltrosRegla;
        private Label lblDesde;
        private DateTimePicker desde;
        private Label lblHasta;
        private DateTimePicker hasta;
        private Label lblEstadoPedido;
        private ComboBox estado;
        private Label lblEstadoPago;
        private ComboBox pago;
        private Button btnBuscar;
        private DataGridView grid;
        private Button btnListo;
        private Button btnEntregar;
        private Button btnCancelar;
        private Button btnActualizar;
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
            this.Text = "Seguimiento de pedidos";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 47);
            this.lblTitulo.Text = "Seguimiento de pedidos";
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
            this.lblSubtitulo.Text = "Estados de atencion y pago por mesa";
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

            this.lblDesde = new System.Windows.Forms.Label();
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Location = new Point(26, 130);
            this.lblDesde.Size = new Size(175, 18);
            this.lblDesde.Text = "Desde";
            this.lblDesde.AutoSize = false;
            this.lblDesde.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDesde.Font = new Font("Segoe UI", 10F);
            this.lblDesde.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblDesde.TabIndex = 4;

            this.Controls.Add(this.lblDesde);

            this.desde = new System.Windows.Forms.DateTimePicker();
            this.desde.Name = "desde";
            this.desde.Location = new Point(26, 154);
            this.desde.Size = new Size(175, 32);
            this.desde.Font = new Font("Segoe UI", 11F);
            this.desde.ForeColor = Color.FromArgb(23, 49, 69);
            this.desde.BackColor = Color.FromArgb(253, 254, 255);
            this.desde.AccessibleName = "Desde";
            this.desde.Format = DateTimePickerFormat.Custom;
            this.desde.CustomFormat = "dd/MM/yyyy";
            this.desde.TabIndex = 5;
            this.Controls.Add(this.desde);

            this.lblHasta = new System.Windows.Forms.Label();
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Location = new Point(222, 130);
            this.lblHasta.Size = new Size(175, 18);
            this.lblHasta.Text = "Hasta";
            this.lblHasta.AutoSize = false;
            this.lblHasta.TextAlign = ContentAlignment.MiddleLeft;
            this.lblHasta.Font = new Font("Segoe UI", 10F);
            this.lblHasta.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblHasta.TabIndex = 6;

            this.Controls.Add(this.lblHasta);

            this.hasta = new System.Windows.Forms.DateTimePicker();
            this.hasta.Name = "hasta";
            this.hasta.Location = new Point(222, 154);
            this.hasta.Size = new Size(175, 32);
            this.hasta.Font = new Font("Segoe UI", 11F);
            this.hasta.ForeColor = Color.FromArgb(23, 49, 69);
            this.hasta.BackColor = Color.FromArgb(253, 254, 255);
            this.hasta.AccessibleName = "Hasta";
            this.hasta.Format = DateTimePickerFormat.Custom;
            this.hasta.CustomFormat = "dd/MM/yyyy";
            this.hasta.TabIndex = 7;
            this.Controls.Add(this.hasta);

            this.lblEstadoPedido = new System.Windows.Forms.Label();
            this.lblEstadoPedido.Name = "lblEstadoPedido";
            this.lblEstadoPedido.Location = new Point(418, 130);
            this.lblEstadoPedido.Size = new Size(177, 18);
            this.lblEstadoPedido.Text = "Estado del pedido";
            this.lblEstadoPedido.AutoSize = false;
            this.lblEstadoPedido.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEstadoPedido.Font = new Font("Segoe UI", 10F);
            this.lblEstadoPedido.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblEstadoPedido.TabIndex = 8;

            this.Controls.Add(this.lblEstadoPedido);

            this.estado = new System.Windows.Forms.ComboBox();
            this.estado.Name = "estado";
            this.estado.Location = new Point(418, 154);
            this.estado.Size = new Size(177, 32);
            this.estado.Font = new Font("Segoe UI", 11F);
            this.estado.ForeColor = Color.FromArgb(23, 49, 69);
            this.estado.BackColor = Color.FromArgb(253, 254, 255);
            this.estado.AccessibleName = "Estado del pedido";
            this.estado.FlatStyle = FlatStyle.Flat;
            this.estado.DrawMode = DrawMode.OwnerDrawFixed;
            this.estado.ItemHeight = 23;
            this.estado.DropDownStyle = ComboBoxStyle.DropDownList;
            this.estado.Items.AddRange(new object[] { "Todos", "En preparacion", "Listo", "Entregado", "Cancelado"});
            this.estado.TabIndex = 9;
            this.Controls.Add(this.estado);

            this.lblEstadoPago = new System.Windows.Forms.Label();
            this.lblEstadoPago.Name = "lblEstadoPago";
            this.lblEstadoPago.Location = new Point(614, 130);
            this.lblEstadoPago.Size = new Size(177, 18);
            this.lblEstadoPago.Text = "Estado del pago";
            this.lblEstadoPago.AutoSize = false;
            this.lblEstadoPago.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEstadoPago.Font = new Font("Segoe UI", 10F);
            this.lblEstadoPago.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblEstadoPago.TabIndex = 10;

            this.Controls.Add(this.lblEstadoPago);

            this.pago = new System.Windows.Forms.ComboBox();
            this.pago.Name = "pago";
            this.pago.Location = new Point(614, 154);
            this.pago.Size = new Size(177, 32);
            this.pago.Font = new Font("Segoe UI", 11F);
            this.pago.ForeColor = Color.FromArgb(23, 49, 69);
            this.pago.BackColor = Color.FromArgb(253, 254, 255);
            this.pago.AccessibleName = "Estado del pago";
            this.pago.FlatStyle = FlatStyle.Flat;
            this.pago.DrawMode = DrawMode.OwnerDrawFixed;
            this.pago.ItemHeight = 23;
            this.pago.DropDownStyle = ComboBoxStyle.DropDownList;
            this.pago.Items.AddRange(new object[] { "Todos", "Pendiente", "Pagado", "No aplica"});
            this.pago.TabIndex = 11;
            this.Controls.Add(this.pago);

            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new Point(822, 154);
            this.btnBuscar.Size = new Size(184, 35);
            this.btnBuscar.Text = "Consultar";
            this.btnBuscar.FlatStyle = FlatStyle.Flat;
            this.btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnBuscar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnBuscar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.TabIndex = 12;
            this.Controls.Add(this.btnBuscar);

            this.grid = new System.Windows.Forms.DataGridView();
            this.grid.Name = "grid";
            this.grid.Location = new Point(26, 217);
            this.grid.Size = new Size(980, 205);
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
            this.grid.ColumnHeadersHeight = 35;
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
            this.grid.TabIndex = 13;
            this.Controls.Add(this.grid);

            this.btnListo = new System.Windows.Forms.Button();
            this.btnListo.Name = "btnListo";
            this.btnListo.Location = new Point(26, 443);
            this.btnListo.Size = new Size(206, 35);
            this.btnListo.Text = "Marcar listo";
            this.btnListo.FlatStyle = FlatStyle.Flat;
            this.btnListo.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnListo.BackColor = Color.FromArgb(23, 59, 81);
            this.btnListo.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnListo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnListo.UseVisualStyleBackColor = false;
            this.btnListo.TabIndex = 14;
            this.Controls.Add(this.btnListo);

            this.btnEntregar = new System.Windows.Forms.Button();
            this.btnEntregar.Name = "btnEntregar";
            this.btnEntregar.Location = new Point(247, 443);
            this.btnEntregar.Size = new Size(206, 35);
            this.btnEntregar.Text = "Entregar";
            this.btnEntregar.FlatStyle = FlatStyle.Flat;
            this.btnEntregar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnEntregar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnEntregar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnEntregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnEntregar.UseVisualStyleBackColor = false;
            this.btnEntregar.TabIndex = 15;
            this.Controls.Add(this.btnEntregar);

            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Location = new Point(467, 443);
            this.btnCancelar.Size = new Size(206, 35);
            this.btnCancelar.Text = "Cancelar pedido";
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnCancelar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnCancelar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.TabIndex = 16;
            this.Controls.Add(this.btnCancelar);

            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Location = new Point(688, 443);
            this.btnActualizar.Size = new Size(206, 35);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.FlatStyle = FlatStyle.Flat;
            this.btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnActualizar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnActualizar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.TabIndex = 17;
            this.Controls.Add(this.btnActualizar);

            this.lblAuditoria = new System.Windows.Forms.Label();
            this.lblAuditoria.Name = "lblAuditoria";
            this.lblAuditoria.Location = new Point(26, 513);
            this.lblAuditoria.Size = new Size(980, 30);
            this.lblAuditoria.Text = "Auditoria · Solo lectura";
            this.lblAuditoria.AutoSize = false;
            this.lblAuditoria.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAuditoria.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblAuditoria.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblAuditoria.TabIndex = 18;

            this.Controls.Add(this.lblAuditoria);

            this.lblAuditoriaRegla = new System.Windows.Forms.Panel();
            this.lblAuditoriaRegla.Name = "lblAuditoriaRegla";
            this.lblAuditoriaRegla.Location = new Point(26, 544);
            this.lblAuditoriaRegla.Size = new Size(980, 1);
            this.lblAuditoriaRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblAuditoriaRegla.TabIndex = 19;
            this.lblAuditoriaRegla.TabStop = false;
            this.Controls.Add(this.lblAuditoriaRegla);

            this.lblCreadoPorTitulo = new System.Windows.Forms.Label();
            this.lblCreadoPorTitulo.Name = "lblCreadoPorTitulo";
            this.lblCreadoPorTitulo.Location = new Point(26, 551);
            this.lblCreadoPorTitulo.Size = new Size(234, 19);
            this.lblCreadoPorTitulo.Text = "Creado por";
            this.lblCreadoPorTitulo.AutoSize = false;
            this.lblCreadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoPorTitulo.TabIndex = 20;

            this.Controls.Add(this.lblCreadoPorTitulo);

            this.lblCreadoPor = new System.Windows.Forms.Label();
            this.lblCreadoPor.Name = "lblCreadoPor";
            this.lblCreadoPor.Location = new Point(26, 572);
            this.lblCreadoPor.Size = new Size(234, 32);
            this.lblCreadoPor.Text = "—";
            this.lblCreadoPor.AutoSize = false;
            this.lblCreadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoPor.TabIndex = 21;
            this.Controls.Add(this.lblCreadoPor);

            this.lblCreadoElTitulo = new System.Windows.Forms.Label();
            this.lblCreadoElTitulo.Name = "lblCreadoElTitulo";
            this.lblCreadoElTitulo.Location = new Point(275, 551);
            this.lblCreadoElTitulo.Size = new Size(234, 19);
            this.lblCreadoElTitulo.Text = "Creado el";
            this.lblCreadoElTitulo.AutoSize = false;
            this.lblCreadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoElTitulo.TabIndex = 22;

            this.Controls.Add(this.lblCreadoElTitulo);

            this.lblCreadoEl = new System.Windows.Forms.Label();
            this.lblCreadoEl.Name = "lblCreadoEl";
            this.lblCreadoEl.Location = new Point(275, 572);
            this.lblCreadoEl.Size = new Size(234, 32);
            this.lblCreadoEl.Text = "—";
            this.lblCreadoEl.AutoSize = false;
            this.lblCreadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoEl.TabIndex = 23;
            this.Controls.Add(this.lblCreadoEl);

            this.lblModificadoPorTitulo = new System.Windows.Forms.Label();
            this.lblModificadoPorTitulo.Name = "lblModificadoPorTitulo";
            this.lblModificadoPorTitulo.Location = new Point(524, 551);
            this.lblModificadoPorTitulo.Size = new Size(234, 19);
            this.lblModificadoPorTitulo.Text = "Modificado por";
            this.lblModificadoPorTitulo.AutoSize = false;
            this.lblModificadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoPorTitulo.TabIndex = 24;

            this.Controls.Add(this.lblModificadoPorTitulo);

            this.lblModificadoPor = new System.Windows.Forms.Label();
            this.lblModificadoPor.Name = "lblModificadoPor";
            this.lblModificadoPor.Location = new Point(524, 572);
            this.lblModificadoPor.Size = new Size(234, 32);
            this.lblModificadoPor.Text = "—";
            this.lblModificadoPor.AutoSize = false;
            this.lblModificadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoPor.TabIndex = 25;
            this.Controls.Add(this.lblModificadoPor);

            this.lblModificadoElTitulo = new System.Windows.Forms.Label();
            this.lblModificadoElTitulo.Name = "lblModificadoElTitulo";
            this.lblModificadoElTitulo.Location = new Point(772, 551);
            this.lblModificadoElTitulo.Size = new Size(234, 19);
            this.lblModificadoElTitulo.Text = "Modificado el";
            this.lblModificadoElTitulo.AutoSize = false;
            this.lblModificadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoElTitulo.TabIndex = 26;

            this.Controls.Add(this.lblModificadoElTitulo);

            this.lblModificadoEl = new System.Windows.Forms.Label();
            this.lblModificadoEl.Name = "lblModificadoEl";
            this.lblModificadoEl.Location = new Point(772, 572);
            this.lblModificadoEl.Size = new Size(234, 32);
            this.lblModificadoEl.Text = "—";
            this.lblModificadoEl.AutoSize = false;
            this.lblModificadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoEl.TabIndex = 27;
            this.Controls.Add(this.lblModificadoEl);

            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            this.btnListo.Click += new System.EventHandler(this.btnListo_Click);
            this.btnEntregar.Click += new System.EventHandler(this.btnEntregar_Click);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);

            this.ResumeLayout(false);
        }
    }
}
