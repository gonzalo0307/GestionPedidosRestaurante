using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmMesas
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblDatosMesa;
        private Panel lblDatosMesaRegla;
        private Label lblNumero;
        private Panel marcoNumero;
        private TextBox numero;
        private Label lblCapacidad;
        private Panel marcoCapacidad;
        private TextBox capacidad;
        private Label lblEstado;
        private Panel marcoEstado;
        private TextBox estado;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnCancelar;
        private Button btnActualizar;
        private Label lblBuscar;
        private Panel marcoBuscar;
        private TextBox buscar;
        private Button btnBuscar;
        private DataGridView grid;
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
            this.Text = "Mesas";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 47);
            this.lblTitulo.Text = "Mesas";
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
            this.lblSubtitulo.Text = "Capacidad y estado de las mesas";
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = Color.FromArgb(223, 234, 243);
            this.lblSubtitulo.Padding = new Padding(28, 0, 0, 0);
            this.lblSubtitulo.BackColor = Color.FromArgb(23, 59, 81);
            this.lblSubtitulo.TabIndex = 1;

            this.Controls.Add(this.lblSubtitulo);

            this.lblDatosMesa = new System.Windows.Forms.Label();
            this.lblDatosMesa.Name = "lblDatosMesa";
            this.lblDatosMesa.Location = new Point(26, 93);
            this.lblDatosMesa.Size = new Size(980, 30);
            this.lblDatosMesa.Text = "Datos de la mesa";
            this.lblDatosMesa.AutoSize = false;
            this.lblDatosMesa.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDatosMesa.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblDatosMesa.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblDatosMesa.TabIndex = 2;

            this.Controls.Add(this.lblDatosMesa);

            this.lblDatosMesaRegla = new System.Windows.Forms.Panel();
            this.lblDatosMesaRegla.Name = "lblDatosMesaRegla";
            this.lblDatosMesaRegla.Location = new Point(26, 124);
            this.lblDatosMesaRegla.Size = new Size(980, 1);
            this.lblDatosMesaRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblDatosMesaRegla.TabIndex = 3;
            this.lblDatosMesaRegla.TabStop = false;
            this.Controls.Add(this.lblDatosMesaRegla);

            this.lblNumero = new System.Windows.Forms.Label();
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Location = new Point(26, 131);
            this.lblNumero.Size = new Size(299, 18);
            this.lblNumero.Text = "Numero";
            this.lblNumero.AutoSize = false;
            this.lblNumero.TextAlign = ContentAlignment.MiddleLeft;
            this.lblNumero.Font = new Font("Segoe UI", 10F);
            this.lblNumero.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblNumero.TabIndex = 4;

            this.Controls.Add(this.lblNumero);

            this.marcoNumero = new System.Windows.Forms.Panel();
            this.marcoNumero.Name = "marcoNumero";
            this.marcoNumero.Location = new Point(26, 156);
            this.marcoNumero.Size = new Size(299, 32);
            this.marcoNumero.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoNumero.TabIndex = 5;
            this.Controls.Add(this.marcoNumero);

            this.numero = new System.Windows.Forms.TextBox();
            this.numero.Name = "numero";
            this.numero.Location = new Point(7, 4);
            this.numero.Size = new Size(285, 26);
            this.numero.Font = new Font("Segoe UI", 11F);
            this.numero.ForeColor = Color.FromArgb(23, 49, 69);
            this.numero.BackColor = Color.FromArgb(253, 254, 255);
            this.numero.AccessibleName = "Numero";
            this.numero.AutoSize = false;
            this.numero.BorderStyle = BorderStyle.None;
            this.numero.ReadOnly = false;
            this.numero.Margin = new Padding(0);
            this.numero.Text = "";
            this.numero.TabIndex = 6;
            this.marcoNumero.Controls.Add(this.numero);

            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Location = new Point(368, 131);
            this.lblCapacidad.Size = new Size(299, 18);
            this.lblCapacidad.Text = "Capacidad";
            this.lblCapacidad.AutoSize = false;
            this.lblCapacidad.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCapacidad.Font = new Font("Segoe UI", 10F);
            this.lblCapacidad.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCapacidad.TabIndex = 7;

            this.Controls.Add(this.lblCapacidad);

            this.marcoCapacidad = new System.Windows.Forms.Panel();
            this.marcoCapacidad.Name = "marcoCapacidad";
            this.marcoCapacidad.Location = new Point(368, 156);
            this.marcoCapacidad.Size = new Size(299, 32);
            this.marcoCapacidad.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoCapacidad.TabIndex = 8;
            this.Controls.Add(this.marcoCapacidad);

            this.capacidad = new System.Windows.Forms.TextBox();
            this.capacidad.Name = "capacidad";
            this.capacidad.Location = new Point(7, 4);
            this.capacidad.Size = new Size(285, 26);
            this.capacidad.Font = new Font("Segoe UI", 11F);
            this.capacidad.ForeColor = Color.FromArgb(23, 49, 69);
            this.capacidad.BackColor = Color.FromArgb(253, 254, 255);
            this.capacidad.AccessibleName = "Capacidad";
            this.capacidad.AutoSize = false;
            this.capacidad.BorderStyle = BorderStyle.None;
            this.capacidad.ReadOnly = false;
            this.capacidad.Margin = new Padding(0);
            this.capacidad.Text = "";
            this.capacidad.TabIndex = 9;
            this.marcoCapacidad.Controls.Add(this.capacidad);

            this.lblEstado = new System.Windows.Forms.Label();
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Location = new Point(707, 131);
            this.lblEstado.Size = new Size(299, 18);
            this.lblEstado.Text = "Estado";
            this.lblEstado.AutoSize = false;
            this.lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            this.lblEstado.Font = new Font("Segoe UI", 10F);
            this.lblEstado.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblEstado.TabIndex = 10;

            this.Controls.Add(this.lblEstado);

            this.marcoEstado = new System.Windows.Forms.Panel();
            this.marcoEstado.Name = "marcoEstado";
            this.marcoEstado.Location = new Point(707, 156);
            this.marcoEstado.Size = new Size(299, 32);
            this.marcoEstado.BackColor = Color.FromArgb(217, 230, 240);
            this.marcoEstado.TabIndex = 11;
            this.Controls.Add(this.marcoEstado);

            this.estado = new System.Windows.Forms.TextBox();
            this.estado.Name = "estado";
            this.estado.Location = new Point(7, 4);
            this.estado.Size = new Size(285, 26);
            this.estado.Font = new Font("Segoe UI", 11F);
            this.estado.ForeColor = Color.FromArgb(23, 49, 69);
            this.estado.BackColor = Color.FromArgb(217, 230, 240);
            this.estado.AccessibleName = "Estado";
            this.estado.AutoSize = false;
            this.estado.BorderStyle = BorderStyle.None;
            this.estado.ReadOnly = true;
            this.estado.Margin = new Padding(0);
            this.estado.Text = "";
            this.estado.TabIndex = 12;
            this.marcoEstado.Controls.Add(this.estado);

            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Location = new Point(26, 205);
            this.btnNuevo.Size = new Size(189, 35);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnNuevo.BackColor = Color.FromArgb(253, 254, 255);
            this.btnNuevo.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.TabIndex = 13;
            this.Controls.Add(this.btnNuevo);

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Location = new Point(224, 205);
            this.btnGuardar.Size = new Size(189, 35);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnGuardar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnGuardar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.TabIndex = 14;
            this.Controls.Add(this.btnGuardar);

            this.btnModificar = new System.Windows.Forms.Button();
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Location = new Point(422, 205);
            this.btnModificar.Size = new Size(189, 35);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.FlatStyle = FlatStyle.Flat;
            this.btnModificar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnModificar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnModificar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.TabIndex = 15;
            this.Controls.Add(this.btnModificar);

            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Location = new Point(620, 205);
            this.btnCancelar.Size = new Size(189, 35);
            this.btnCancelar.Text = "Cancelar";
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
            this.btnActualizar.Location = new Point(817, 205);
            this.btnActualizar.Size = new Size(189, 35);
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.FlatStyle = FlatStyle.Flat;
            this.btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnActualizar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnActualizar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnActualizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.TabIndex = 17;
            this.Controls.Add(this.btnActualizar);

            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Location = new Point(26, 254);
            this.lblBuscar.Size = new Size(485, 18);
            this.lblBuscar.Text = "Buscar mesa por numero";
            this.lblBuscar.AutoSize = false;
            this.lblBuscar.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBuscar.Font = new Font("Segoe UI", 10F);
            this.lblBuscar.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblBuscar.TabIndex = 18;

            this.Controls.Add(this.lblBuscar);

            this.marcoBuscar = new System.Windows.Forms.Panel();
            this.marcoBuscar.Name = "marcoBuscar";
            this.marcoBuscar.Location = new Point(26, 276);
            this.marcoBuscar.Size = new Size(485, 32);
            this.marcoBuscar.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoBuscar.TabIndex = 19;
            this.Controls.Add(this.marcoBuscar);

            this.buscar = new System.Windows.Forms.TextBox();
            this.buscar.Name = "buscar";
            this.buscar.Location = new Point(7, 4);
            this.buscar.Size = new Size(471, 26);
            this.buscar.Font = new Font("Segoe UI", 11F);
            this.buscar.ForeColor = Color.FromArgb(23, 49, 69);
            this.buscar.BackColor = Color.FromArgb(253, 254, 255);
            this.buscar.AccessibleName = "Buscar mesa por numero";
            this.buscar.AutoSize = false;
            this.buscar.BorderStyle = BorderStyle.None;
            this.buscar.ReadOnly = false;
            this.buscar.Margin = new Padding(0);
            this.buscar.TabIndex = 20;
            this.marcoBuscar.Controls.Add(this.buscar);

            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new Point(536, 275);
            this.btnBuscar.Size = new Size(156, 35);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.FlatStyle = FlatStyle.Flat;
            this.btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnBuscar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnBuscar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.TabIndex = 21;
            this.Controls.Add(this.btnBuscar);

            this.grid = new System.Windows.Forms.DataGridView();
            this.grid.Name = "grid";
            this.grid.Location = new Point(26, 338);
            this.grid.Size = new Size(980, 203);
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
            this.grid.ColumnHeadersHeight = 30;
            this.grid.RowTemplate.Height = 28;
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

            this.lblAuditoria = new System.Windows.Forms.Label();
            this.lblAuditoria.Name = "lblAuditoria";
            this.lblAuditoria.Location = new Point(26, 570);
            this.lblAuditoria.Size = new Size(980, 30);
            this.lblAuditoria.Text = "Auditoria · Solo lectura";
            this.lblAuditoria.AutoSize = false;
            this.lblAuditoria.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAuditoria.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblAuditoria.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblAuditoria.TabIndex = 23;

            this.Controls.Add(this.lblAuditoria);

            this.lblAuditoriaRegla = new System.Windows.Forms.Panel();
            this.lblAuditoriaRegla.Name = "lblAuditoriaRegla";
            this.lblAuditoriaRegla.Location = new Point(26, 602);
            this.lblAuditoriaRegla.Size = new Size(980, 1);
            this.lblAuditoriaRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblAuditoriaRegla.TabIndex = 24;
            this.lblAuditoriaRegla.TabStop = false;
            this.Controls.Add(this.lblAuditoriaRegla);

            this.lblCreadoPorTitulo = new System.Windows.Forms.Label();
            this.lblCreadoPorTitulo.Name = "lblCreadoPorTitulo";
            this.lblCreadoPorTitulo.Location = new Point(26, 609);
            this.lblCreadoPorTitulo.Size = new Size(234, 19);
            this.lblCreadoPorTitulo.Text = "Creado por";
            this.lblCreadoPorTitulo.AutoSize = false;
            this.lblCreadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoPorTitulo.TabIndex = 25;

            this.Controls.Add(this.lblCreadoPorTitulo);

            this.lblCreadoPor = new System.Windows.Forms.Label();
            this.lblCreadoPor.Name = "lblCreadoPor";
            this.lblCreadoPor.Location = new Point(26, 630);
            this.lblCreadoPor.Size = new Size(234, 32);
            this.lblCreadoPor.Text = "—";
            this.lblCreadoPor.AutoSize = false;
            this.lblCreadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoPor.TabIndex = 26;
            this.Controls.Add(this.lblCreadoPor);

            this.lblCreadoElTitulo = new System.Windows.Forms.Label();
            this.lblCreadoElTitulo.Name = "lblCreadoElTitulo";
            this.lblCreadoElTitulo.Location = new Point(275, 609);
            this.lblCreadoElTitulo.Size = new Size(234, 19);
            this.lblCreadoElTitulo.Text = "Creado el";
            this.lblCreadoElTitulo.AutoSize = false;
            this.lblCreadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoElTitulo.TabIndex = 27;

            this.Controls.Add(this.lblCreadoElTitulo);

            this.lblCreadoEl = new System.Windows.Forms.Label();
            this.lblCreadoEl.Name = "lblCreadoEl";
            this.lblCreadoEl.Location = new Point(275, 630);
            this.lblCreadoEl.Size = new Size(234, 32);
            this.lblCreadoEl.Text = "—";
            this.lblCreadoEl.AutoSize = false;
            this.lblCreadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoEl.TabIndex = 28;
            this.Controls.Add(this.lblCreadoEl);

            this.lblModificadoPorTitulo = new System.Windows.Forms.Label();
            this.lblModificadoPorTitulo.Name = "lblModificadoPorTitulo";
            this.lblModificadoPorTitulo.Location = new Point(524, 609);
            this.lblModificadoPorTitulo.Size = new Size(234, 19);
            this.lblModificadoPorTitulo.Text = "Modificado por";
            this.lblModificadoPorTitulo.AutoSize = false;
            this.lblModificadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoPorTitulo.TabIndex = 29;

            this.Controls.Add(this.lblModificadoPorTitulo);

            this.lblModificadoPor = new System.Windows.Forms.Label();
            this.lblModificadoPor.Name = "lblModificadoPor";
            this.lblModificadoPor.Location = new Point(524, 630);
            this.lblModificadoPor.Size = new Size(234, 32);
            this.lblModificadoPor.Text = "—";
            this.lblModificadoPor.AutoSize = false;
            this.lblModificadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoPor.TabIndex = 30;
            this.Controls.Add(this.lblModificadoPor);

            this.lblModificadoElTitulo = new System.Windows.Forms.Label();
            this.lblModificadoElTitulo.Name = "lblModificadoElTitulo";
            this.lblModificadoElTitulo.Location = new Point(772, 609);
            this.lblModificadoElTitulo.Size = new Size(234, 19);
            this.lblModificadoElTitulo.Text = "Modificado el";
            this.lblModificadoElTitulo.AutoSize = false;
            this.lblModificadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoElTitulo.TabIndex = 31;

            this.Controls.Add(this.lblModificadoElTitulo);

            this.lblModificadoEl = new System.Windows.Forms.Label();
            this.lblModificadoEl.Name = "lblModificadoEl";
            this.lblModificadoEl.Location = new Point(772, 630);
            this.lblModificadoEl.Size = new Size(234, 32);
            this.lblModificadoEl.Text = "—";
            this.lblModificadoEl.AutoSize = false;
            this.lblModificadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoEl.TabIndex = 32;
            this.Controls.Add(this.lblModificadoEl);

            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            this.buscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.buscar_KeyDown);
            this.grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellClick);

            this.ResumeLayout(false);
        }
    }
}
