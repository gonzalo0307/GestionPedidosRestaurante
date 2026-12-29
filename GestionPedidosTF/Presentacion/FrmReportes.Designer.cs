using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmReportes
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblFiltros;
        private Panel lblFiltrosRegla;
        private Label lblReporte;
        private ComboBox tipo;
        private Label lblDesde;
        private DateTimePicker desde;
        private Label lblHasta;
        private DateTimePicker hasta;
        private Button btnConsultar;
        private Label lblIndicador1;
        private Panel marcoTxtIndicador1;
        private TextBox txtIndicador1;
        private Label lblIndicador2;
        private Panel marcoTxtIndicador2;
        private TextBox txtIndicador2;
        private Label lblIndicador3;
        private Panel marcoTxtIndicador3;
        private TextBox txtIndicador3;
        private Label lblDetalleReporte;
        private Panel lblDetalleReporteRegla;
        private DataGridView grid;
        private Panel grafico;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1032, 644);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(237, 243, 248);
            this.Text = "Reportes del restaurante";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 47);
            this.lblTitulo.Text = "Reportes del restaurante";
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
            this.lblSubtitulo.Text = "Pedidos entregados agrupados por fecha de entrega";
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
            this.lblFiltros.Location = new Point(24, 107);
            this.lblFiltros.Size = new Size(990, 30);
            this.lblFiltros.Text = "Filtros de consulta";
            this.lblFiltros.AutoSize = false;
            this.lblFiltros.TextAlign = ContentAlignment.MiddleLeft;
            this.lblFiltros.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblFiltros.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblFiltros.TabIndex = 2;

            this.Controls.Add(this.lblFiltros);

            this.lblFiltrosRegla = new System.Windows.Forms.Panel();
            this.lblFiltrosRegla.Name = "lblFiltrosRegla";
            this.lblFiltrosRegla.Location = new Point(24, 138);
            this.lblFiltrosRegla.Size = new Size(990, 1);
            this.lblFiltrosRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblFiltrosRegla.TabIndex = 3;
            this.lblFiltrosRegla.TabStop = false;
            this.Controls.Add(this.lblFiltrosRegla);

            this.lblReporte = new System.Windows.Forms.Label();
            this.lblReporte.Name = "lblReporte";
            this.lblReporte.Location = new Point(24, 149);
            this.lblReporte.Size = new Size(364, 18);
            this.lblReporte.Text = "Tipo de reporte";
            this.lblReporte.AutoSize = false;
            this.lblReporte.TextAlign = ContentAlignment.MiddleLeft;
            this.lblReporte.Font = new Font("Segoe UI", 10F);
            this.lblReporte.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblReporte.TabIndex = 4;

            this.Controls.Add(this.lblReporte);

            this.tipo = new System.Windows.Forms.ComboBox();
            this.tipo.Name = "tipo";
            this.tipo.Location = new Point(24, 173);
            this.tipo.Size = new Size(364, 32);
            this.tipo.Font = new Font("Segoe UI", 11F);
            this.tipo.ForeColor = Color.FromArgb(23, 49, 69);
            this.tipo.BackColor = Color.FromArgb(253, 254, 255);
            this.tipo.AccessibleName = "Tipo de reporte";
            this.tipo.FlatStyle = FlatStyle.Flat;
            this.tipo.DrawMode = DrawMode.OwnerDrawFixed;
            this.tipo.ItemHeight = 23;
            this.tipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.tipo.Items.Add("Ventas por periodo");
            this.tipo.Items.Add("Productos mas solicitados");
            this.tipo.Items.Add("Pedidos por estado");
            this.tipo.Items.Add("Ventas por tipo de producto");
            this.tipo.TabIndex = 5;
            this.Controls.Add(this.tipo);

            this.lblDesde = new System.Windows.Forms.Label();
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Location = new Point(410, 149);
            this.lblDesde.Size = new Size(150, 18);
            this.lblDesde.Text = "Desde";
            this.lblDesde.AutoSize = false;
            this.lblDesde.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDesde.Font = new Font("Segoe UI", 10F);
            this.lblDesde.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblDesde.TabIndex = 6;

            this.Controls.Add(this.lblDesde);

            this.desde = new System.Windows.Forms.DateTimePicker();
            this.desde.Name = "desde";
            this.desde.Location = new Point(410, 173);
            this.desde.Size = new Size(150, 32);
            this.desde.Font = new Font("Segoe UI", 11F);
            this.desde.ForeColor = Color.FromArgb(23, 49, 69);
            this.desde.BackColor = Color.FromArgb(253, 254, 255);
            this.desde.AccessibleName = "Desde";
            this.desde.Format = DateTimePickerFormat.Custom;
            this.desde.CustomFormat = "dd/MM/yyyy";
            this.desde.TabIndex = 7;
            this.Controls.Add(this.desde);

            this.lblHasta = new System.Windows.Forms.Label();
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Location = new Point(579, 149);
            this.lblHasta.Size = new Size(152, 18);
            this.lblHasta.Text = "Hasta";
            this.lblHasta.AutoSize = false;
            this.lblHasta.TextAlign = ContentAlignment.MiddleLeft;
            this.lblHasta.Font = new Font("Segoe UI", 10F);
            this.lblHasta.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblHasta.TabIndex = 8;

            this.Controls.Add(this.lblHasta);

            this.hasta = new System.Windows.Forms.DateTimePicker();
            this.hasta.Name = "hasta";
            this.hasta.Location = new Point(579, 173);
            this.hasta.Size = new Size(152, 32);
            this.hasta.Font = new Font("Segoe UI", 11F);
            this.hasta.ForeColor = Color.FromArgb(23, 49, 69);
            this.hasta.BackColor = Color.FromArgb(253, 254, 255);
            this.hasta.AccessibleName = "Hasta";
            this.hasta.Format = DateTimePickerFormat.Custom;
            this.hasta.CustomFormat = "dd/MM/yyyy";
            this.hasta.TabIndex = 9;
            this.Controls.Add(this.hasta);

            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Location = new Point(756, 172);
            this.btnConsultar.Size = new Size(259, 35);
            this.btnConsultar.Text = "Generar reporte";
            this.btnConsultar.FlatStyle = FlatStyle.Flat;
            this.btnConsultar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnConsultar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnConsultar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnConsultar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnConsultar.UseVisualStyleBackColor = false;
            this.btnConsultar.TabIndex = 10;
            this.Controls.Add(this.btnConsultar);

            this.lblIndicador1 = new System.Windows.Forms.Label();
            this.lblIndicador1.Name = "lblIndicador1";
            this.lblIndicador1.Location = new Point(24, 236);
            this.lblIndicador1.Size = new Size(322, 18);
            this.lblIndicador1.Text = "";
            this.lblIndicador1.AutoSize = false;
            this.lblIndicador1.TextAlign = ContentAlignment.MiddleLeft;
            this.lblIndicador1.Font = new Font("Segoe UI", 10F);
            this.lblIndicador1.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblIndicador1.TabIndex = 11;

            this.Controls.Add(this.lblIndicador1);

            this.marcoTxtIndicador1 = new System.Windows.Forms.Panel();
            this.marcoTxtIndicador1.Name = "marcoTxtIndicador1";
            this.marcoTxtIndicador1.Location = new Point(24, 261);
            this.marcoTxtIndicador1.Size = new Size(322, 32);
            this.marcoTxtIndicador1.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoTxtIndicador1.TabIndex = 12;
            this.Controls.Add(this.marcoTxtIndicador1);

            this.txtIndicador1 = new System.Windows.Forms.TextBox();
            this.txtIndicador1.Name = "txtIndicador1";
            this.txtIndicador1.Location = new Point(7, 4);
            this.txtIndicador1.Size = new Size(308, 26);
            this.txtIndicador1.Font = new Font("Segoe UI", 11F);
            this.txtIndicador1.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtIndicador1.BackColor = Color.FromArgb(217, 230, 240);
            this.txtIndicador1.AccessibleName = "";
            this.txtIndicador1.AutoSize = false;
            this.txtIndicador1.BorderStyle = BorderStyle.None;
            this.txtIndicador1.ReadOnly = true;
            this.txtIndicador1.Margin = new Padding(0);
            this.txtIndicador1.TabIndex = 13;
            this.marcoTxtIndicador1.Controls.Add(this.txtIndicador1);

            this.lblIndicador2 = new System.Windows.Forms.Label();
            this.lblIndicador2.Name = "lblIndicador2";
            this.lblIndicador2.Location = new Point(357, 236);
            this.lblIndicador2.Size = new Size(322, 18);
            this.lblIndicador2.Text = "";
            this.lblIndicador2.AutoSize = false;
            this.lblIndicador2.TextAlign = ContentAlignment.MiddleLeft;
            this.lblIndicador2.Font = new Font("Segoe UI", 10F);
            this.lblIndicador2.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblIndicador2.TabIndex = 14;

            this.Controls.Add(this.lblIndicador2);

            this.marcoTxtIndicador2 = new System.Windows.Forms.Panel();
            this.marcoTxtIndicador2.Name = "marcoTxtIndicador2";
            this.marcoTxtIndicador2.Location = new Point(357, 261);
            this.marcoTxtIndicador2.Size = new Size(322, 32);
            this.marcoTxtIndicador2.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoTxtIndicador2.TabIndex = 15;
            this.Controls.Add(this.marcoTxtIndicador2);

            this.txtIndicador2 = new System.Windows.Forms.TextBox();
            this.txtIndicador2.Name = "txtIndicador2";
            this.txtIndicador2.Location = new Point(7, 4);
            this.txtIndicador2.Size = new Size(308, 26);
            this.txtIndicador2.Font = new Font("Segoe UI", 11F);
            this.txtIndicador2.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtIndicador2.BackColor = Color.FromArgb(217, 230, 240);
            this.txtIndicador2.AccessibleName = "";
            this.txtIndicador2.AutoSize = false;
            this.txtIndicador2.BorderStyle = BorderStyle.None;
            this.txtIndicador2.ReadOnly = true;
            this.txtIndicador2.Margin = new Padding(0);
            this.txtIndicador2.TabIndex = 16;
            this.marcoTxtIndicador2.Controls.Add(this.txtIndicador2);

            this.lblIndicador3 = new System.Windows.Forms.Label();
            this.lblIndicador3.Name = "lblIndicador3";
            this.lblIndicador3.Location = new Point(691, 236);
            this.lblIndicador3.Size = new Size(322, 18);
            this.lblIndicador3.Text = "";
            this.lblIndicador3.AutoSize = false;
            this.lblIndicador3.TextAlign = ContentAlignment.MiddleLeft;
            this.lblIndicador3.Font = new Font("Segoe UI", 10F);
            this.lblIndicador3.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblIndicador3.TabIndex = 17;

            this.Controls.Add(this.lblIndicador3);

            this.marcoTxtIndicador3 = new System.Windows.Forms.Panel();
            this.marcoTxtIndicador3.Name = "marcoTxtIndicador3";
            this.marcoTxtIndicador3.Location = new Point(691, 261);
            this.marcoTxtIndicador3.Size = new Size(322, 32);
            this.marcoTxtIndicador3.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoTxtIndicador3.TabIndex = 18;
            this.Controls.Add(this.marcoTxtIndicador3);

            this.txtIndicador3 = new System.Windows.Forms.TextBox();
            this.txtIndicador3.Name = "txtIndicador3";
            this.txtIndicador3.Location = new Point(7, 4);
            this.txtIndicador3.Size = new Size(308, 26);
            this.txtIndicador3.Font = new Font("Segoe UI", 11F);
            this.txtIndicador3.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtIndicador3.BackColor = Color.FromArgb(217, 230, 240);
            this.txtIndicador3.AccessibleName = "";
            this.txtIndicador3.AutoSize = false;
            this.txtIndicador3.BorderStyle = BorderStyle.None;
            this.txtIndicador3.ReadOnly = true;
            this.txtIndicador3.Margin = new Padding(0);
            this.txtIndicador3.TabIndex = 19;
            this.marcoTxtIndicador3.Controls.Add(this.txtIndicador3);

            this.lblDetalleReporte = new System.Windows.Forms.Label();
            this.lblDetalleReporte.Name = "lblDetalleReporte";
            this.lblDetalleReporte.Location = new Point(24, 326);
            this.lblDetalleReporte.Size = new Size(990, 30);
            this.lblDetalleReporte.Text = "Detalle del reporte";
            this.lblDetalleReporte.AutoSize = false;
            this.lblDetalleReporte.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDetalleReporte.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblDetalleReporte.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblDetalleReporte.TabIndex = 20;

            this.Controls.Add(this.lblDetalleReporte);

            this.lblDetalleReporteRegla = new System.Windows.Forms.Panel();
            this.lblDetalleReporteRegla.Name = "lblDetalleReporteRegla";
            this.lblDetalleReporteRegla.Location = new Point(24, 357);
            this.lblDetalleReporteRegla.Size = new Size(990, 1);
            this.lblDetalleReporteRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblDetalleReporteRegla.TabIndex = 21;
            this.lblDetalleReporteRegla.TabStop = false;
            this.Controls.Add(this.lblDetalleReporteRegla);

            this.grid = new System.Windows.Forms.DataGridView();
            this.grid.Name = "grid";
            this.grid.Location = new Point(24, 369);
            this.grid.Size = new Size(990, 248);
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
            this.grid.ColumnHeadersHeight = 37;
            this.grid.RowTemplate.Height = 35;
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
            this.grid.TabIndex = 22;
            this.Controls.Add(this.grid);

            this.grafico = new System.Windows.Forms.Panel();
            this.grafico.Name = "grafico";
            this.grafico.Location = new Point(560, 369);
            this.grafico.Size = new Size(455, 248);
            this.grafico.BackColor = Color.FromArgb(253, 254, 255);
            this.grafico.TabIndex = 23;
            this.Controls.Add(this.grafico);

            this.tipo.SelectedIndexChanged += new System.EventHandler(this.tipo_SelectedIndexChanged);
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            this.grafico.Paint += new System.Windows.Forms.PaintEventHandler(this.grafico_Paint);
            this.Load += new System.EventHandler(this.FrmReportes_Load);

            this.ResumeLayout(false);
        }
    }
}
