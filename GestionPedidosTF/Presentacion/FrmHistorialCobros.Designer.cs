using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmHistorialCobros
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblFiltros;
        private Panel lblFiltrosRegla;
        private Label lblDesde;
        private DateTimePicker desde;
        private Label lblHasta;
        private DateTimePicker hasta;
        private Label lblPedido;
        private Panel marcoPedido;
        private TextBox pedido;
        private Button btnConsultar;
        private Label lblResultados;
        private Panel lblResultadosRegla;
        private DataGridView tabla;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1032, 690);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(237, 243, 248);
            this.Text = "Historial de cobros";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 47);
            this.lblTitulo.Text = "Historial de cobros";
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
            this.lblSubtitulo.Text = "Consulte los pagos registrados por fecha o numero de pedido";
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
            this.lblDesde.Location = new Point(26, 131);
            this.lblDesde.Size = new Size(172, 18);
            this.lblDesde.Text = "Desde";
            this.lblDesde.AutoSize = false;
            this.lblDesde.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDesde.Font = new Font("Segoe UI", 10F);
            this.lblDesde.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblDesde.TabIndex = 4;

            this.Controls.Add(this.lblDesde);

            this.desde = new System.Windows.Forms.DateTimePicker();
            this.desde.Name = "desde";
            this.desde.Location = new Point(26, 156);
            this.desde.Size = new Size(172, 32);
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
            this.lblHasta.Location = new Point(215, 131);
            this.lblHasta.Size = new Size(172, 18);
            this.lblHasta.Text = "Hasta";
            this.lblHasta.AutoSize = false;
            this.lblHasta.TextAlign = ContentAlignment.MiddleLeft;
            this.lblHasta.Font = new Font("Segoe UI", 10F);
            this.lblHasta.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblHasta.TabIndex = 6;

            this.Controls.Add(this.lblHasta);

            this.hasta = new System.Windows.Forms.DateTimePicker();
            this.hasta.Name = "hasta";
            this.hasta.Location = new Point(215, 156);
            this.hasta.Size = new Size(172, 32);
            this.hasta.Font = new Font("Segoe UI", 11F);
            this.hasta.ForeColor = Color.FromArgb(23, 49, 69);
            this.hasta.BackColor = Color.FromArgb(253, 254, 255);
            this.hasta.AccessibleName = "Hasta";
            this.hasta.Format = DateTimePickerFormat.Custom;
            this.hasta.CustomFormat = "dd/MM/yyyy";
            this.hasta.TabIndex = 7;
            this.Controls.Add(this.hasta);

            this.lblPedido = new System.Windows.Forms.Label();
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Location = new Point(404, 131);
            this.lblPedido.Size = new Size(184, 18);
            this.lblPedido.Text = "N.° pedido (opcional)";
            this.lblPedido.AutoSize = false;
            this.lblPedido.TextAlign = ContentAlignment.MiddleLeft;
            this.lblPedido.Font = new Font("Segoe UI", 10F);
            this.lblPedido.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblPedido.TabIndex = 8;

            this.Controls.Add(this.lblPedido);

            this.marcoPedido = new System.Windows.Forms.Panel();
            this.marcoPedido.Name = "marcoPedido";
            this.marcoPedido.Location = new Point(404, 156);
            this.marcoPedido.Size = new Size(184, 32);
            this.marcoPedido.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoPedido.TabIndex = 9;
            this.Controls.Add(this.marcoPedido);

            this.pedido = new System.Windows.Forms.TextBox();
            this.pedido.Name = "pedido";
            this.pedido.Location = new Point(7, 4);
            this.pedido.Size = new Size(170, 26);
            this.pedido.Font = new Font("Segoe UI", 11F);
            this.pedido.ForeColor = Color.FromArgb(23, 49, 69);
            this.pedido.BackColor = Color.FromArgb(253, 254, 255);
            this.pedido.AccessibleName = "N.° pedido (opcional)";
            this.pedido.AutoSize = false;
            this.pedido.BorderStyle = BorderStyle.None;
            this.pedido.ReadOnly = false;
            this.pedido.Margin = new Padding(0);
            this.pedido.TabIndex = 10;
            this.marcoPedido.Controls.Add(this.pedido);

            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Location = new Point(607, 154);
            this.btnConsultar.Size = new Size(184, 35);
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.FlatStyle = FlatStyle.Flat;
            this.btnConsultar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnConsultar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnConsultar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnConsultar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.TabIndex = 11;
            this.Controls.Add(this.btnConsultar);

            this.lblResultados = new System.Windows.Forms.Label();
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Location = new Point(26, 224);
            this.lblResultados.Size = new Size(980, 30);
            this.lblResultados.Text = "Cobros registrados";
            this.lblResultados.AutoSize = false;
            this.lblResultados.TextAlign = ContentAlignment.MiddleLeft;
            this.lblResultados.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblResultados.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblResultados.TabIndex = 12;

            this.Controls.Add(this.lblResultados);

            this.lblResultadosRegla = new System.Windows.Forms.Panel();
            this.lblResultadosRegla.Name = "lblResultadosRegla";
            this.lblResultadosRegla.Location = new Point(26, 256);
            this.lblResultadosRegla.Size = new Size(980, 1);
            this.lblResultadosRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblResultadosRegla.TabIndex = 13;
            this.lblResultadosRegla.TabStop = false;
            this.Controls.Add(this.lblResultadosRegla);

            this.tabla = new System.Windows.Forms.DataGridView();
            this.tabla.Name = "tabla";
            this.tabla.Location = new Point(26, 266);
            this.tabla.Size = new Size(980, 290);
            this.tabla.ReadOnly = true;
            this.tabla.MultiSelect = false;
            this.tabla.RowHeadersVisible = false;
            this.tabla.AllowUserToAddRows = false;
            this.tabla.AllowUserToDeleteRows = false;
            this.tabla.AllowUserToResizeRows = false;
            this.tabla.AllowUserToResizeColumns = false;
            this.tabla.EnableHeadersVisualStyles = false;
            this.tabla.BackgroundColor = Color.FromArgb(253, 254, 255);
            this.tabla.BorderStyle = BorderStyle.None;
            this.tabla.GridColor = Color.FromArgb(204, 219, 231);
            this.tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tabla.ColumnHeadersHeight = 37;
            this.tabla.RowTemplate.Height = 35;
            this.tabla.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            this.tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.tabla.ScrollBars = ScrollBars.Vertical;
            this.tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.tabla.Font = new Font("Segoe UI", 11F);
            this.tabla.DefaultCellStyle.BackColor = Color.FromArgb(253, 254, 255);
            this.tabla.DefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 237, 249);
            this.tabla.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 49, 69);
            this.tabla.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            this.tabla.DefaultCellStyle.Padding = new Padding(5, 4, 0, 0);
            this.tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(217, 230, 240);
            this.tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.tabla.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            this.tabla.TabIndex = 14;
            this.Controls.Add(this.tabla);

            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);

            this.ResumeLayout(false);
        }
    }
}
