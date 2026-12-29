using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmClientes
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblDatosCliente;
        private Panel lblDatosClienteRegla;
        private Label lblDni;
        private Panel marcoDni;
        private TextBox dni;
        private Label lblNombre;
        private Panel marcoNombre;
        private TextBox nombre;
        private Label lblTelefono;
        private Panel marcoTel;
        private TextBox tel;
        private Label lblCorreo;
        private Panel marcoCorreo;
        private TextBox correo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnBuscar;
        private Button btnCancelar;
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
            this.ClientSize = new Size(1032, 609);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(236, 243, 253);
            this.Text = "Clientes";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 32);
            this.lblTitulo.Text = "Clientes";
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTitulo.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(255, 255, 255);
            this.lblTitulo.Padding = new Padding(26, 0, 0, 0);
            this.lblTitulo.BackColor = Color.FromArgb(7, 68, 105);
            this.lblTitulo.AccessibleRole = AccessibleRole.StaticText;
            this.lblTitulo.TabIndex = 0;

            this.Controls.Add(this.lblTitulo);

            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Location = new Point(0, 32);
            this.lblSubtitulo.Size = new Size(1032, 28);
            this.lblSubtitulo.Text = "Registro y gestion de clientes";
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = Color.FromArgb(223, 234, 243);
            this.lblSubtitulo.Padding = new Padding(28, 0, 0, 0);
            this.lblSubtitulo.BackColor = Color.FromArgb(7, 68, 105);
            this.lblSubtitulo.TabIndex = 1;

            this.Controls.Add(this.lblSubtitulo);

            this.lblDatosCliente = new System.Windows.Forms.Label();
            this.lblDatosCliente.Name = "lblDatosCliente";
            this.lblDatosCliente.Location = new Point(26, 74);
            this.lblDatosCliente.Size = new Size(976, 30);
            this.lblDatosCliente.Text = "Datos del cliente";
            this.lblDatosCliente.AutoSize = false;
            this.lblDatosCliente.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDatosCliente.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblDatosCliente.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblDatosCliente.TabIndex = 2;

            this.Controls.Add(this.lblDatosCliente);

            this.lblDatosClienteRegla = new System.Windows.Forms.Panel();
            this.lblDatosClienteRegla.Name = "lblDatosClienteRegla";
            this.lblDatosClienteRegla.Location = new Point(26, 105);
            this.lblDatosClienteRegla.Size = new Size(976, 1);
            this.lblDatosClienteRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblDatosClienteRegla.TabIndex = 3;
            this.lblDatosClienteRegla.TabStop = false;
            this.Controls.Add(this.lblDatosClienteRegla);

            this.lblDni = new System.Windows.Forms.Label();
            this.lblDni.Name = "lblDni";
            this.lblDni.Location = new Point(35, 114);
            this.lblDni.Size = new Size(448, 18);
            this.lblDni.Text = "DNI";
            this.lblDni.AutoSize = false;
            this.lblDni.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDni.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblDni.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblDni.TabIndex = 4;

            this.Controls.Add(this.lblDni);

            this.marcoDni = new System.Windows.Forms.Panel();
            this.marcoDni.Name = "marcoDni";
            this.marcoDni.Location = new Point(35, 136);
            this.marcoDni.Size = new Size(448, 32);
            this.marcoDni.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoDni.TabIndex = 5;
            this.Controls.Add(this.marcoDni);

            this.dni = new System.Windows.Forms.TextBox();
            this.dni.Name = "dni";
            this.dni.Location = new Point(7, 4);
            this.dni.Size = new Size(434, 26);
            this.dni.Font = new Font("Segoe UI", 11F);
            this.dni.ForeColor = Color.FromArgb(23, 49, 69);
            this.dni.BackColor = Color.FromArgb(253, 254, 255);
            this.dni.AccessibleName = "DNI";
            this.dni.AutoSize = false;
            this.dni.BorderStyle = BorderStyle.None;
            this.dni.ReadOnly = false;
            this.dni.Margin = new Padding(0);
            this.dni.Text = "";
            this.dni.TabIndex = 6;
            this.marcoDni.Controls.Add(this.dni);

            this.lblNombre = new System.Windows.Forms.Label();
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Location = new Point(537, 114);
            this.lblNombre.Size = new Size(462, 18);
            this.lblNombre.Text = "Nombre";
            this.lblNombre.AutoSize = false;
            this.lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            this.lblNombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblNombre.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblNombre.TabIndex = 7;

            this.Controls.Add(this.lblNombre);

            this.marcoNombre = new System.Windows.Forms.Panel();
            this.marcoNombre.Name = "marcoNombre";
            this.marcoNombre.Location = new Point(537, 136);
            this.marcoNombre.Size = new Size(462, 32);
            this.marcoNombre.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoNombre.TabIndex = 8;
            this.Controls.Add(this.marcoNombre);

            this.nombre = new System.Windows.Forms.TextBox();
            this.nombre.Name = "nombre";
            this.nombre.Location = new Point(7, 4);
            this.nombre.Size = new Size(448, 26);
            this.nombre.Font = new Font("Segoe UI", 11F);
            this.nombre.ForeColor = Color.FromArgb(23, 49, 69);
            this.nombre.BackColor = Color.FromArgb(253, 254, 255);
            this.nombre.AccessibleName = "Nombre";
            this.nombre.AutoSize = false;
            this.nombre.BorderStyle = BorderStyle.None;
            this.nombre.ReadOnly = false;
            this.nombre.Margin = new Padding(0);
            this.nombre.Text = "";
            this.nombre.TabIndex = 9;
            this.marcoNombre.Controls.Add(this.nombre);

            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Location = new Point(35, 184);
            this.lblTelefono.Size = new Size(448, 18);
            this.lblTelefono.Text = "Telefono";
            this.lblTelefono.AutoSize = false;
            this.lblTelefono.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTelefono.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTelefono.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblTelefono.TabIndex = 10;

            this.Controls.Add(this.lblTelefono);

            this.marcoTel = new System.Windows.Forms.Panel();
            this.marcoTel.Name = "marcoTel";
            this.marcoTel.Location = new Point(35, 206);
            this.marcoTel.Size = new Size(448, 32);
            this.marcoTel.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoTel.TabIndex = 11;
            this.Controls.Add(this.marcoTel);

            this.tel = new System.Windows.Forms.TextBox();
            this.tel.Name = "tel";
            this.tel.Location = new Point(7, 4);
            this.tel.Size = new Size(434, 26);
            this.tel.Font = new Font("Segoe UI", 11F);
            this.tel.ForeColor = Color.FromArgb(23, 49, 69);
            this.tel.BackColor = Color.FromArgb(253, 254, 255);
            this.tel.AccessibleName = "Telefono";
            this.tel.AutoSize = false;
            this.tel.BorderStyle = BorderStyle.None;
            this.tel.ReadOnly = false;
            this.tel.Margin = new Padding(0);
            this.tel.Text = "";
            this.tel.TabIndex = 12;
            this.marcoTel.Controls.Add(this.tel);

            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Location = new Point(537, 184);
            this.lblCorreo.Size = new Size(462, 18);
            this.lblCorreo.Text = "Correo";
            this.lblCorreo.AutoSize = false;
            this.lblCorreo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCorreo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCorreo.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCorreo.TabIndex = 13;

            this.Controls.Add(this.lblCorreo);

            this.marcoCorreo = new System.Windows.Forms.Panel();
            this.marcoCorreo.Name = "marcoCorreo";
            this.marcoCorreo.Location = new Point(537, 206);
            this.marcoCorreo.Size = new Size(462, 32);
            this.marcoCorreo.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoCorreo.TabIndex = 14;
            this.Controls.Add(this.marcoCorreo);

            this.correo = new System.Windows.Forms.TextBox();
            this.correo.Name = "correo";
            this.correo.Location = new Point(7, 4);
            this.correo.Size = new Size(448, 26);
            this.correo.Font = new Font("Segoe UI", 11F);
            this.correo.ForeColor = Color.FromArgb(23, 49, 69);
            this.correo.BackColor = Color.FromArgb(253, 254, 255);
            this.correo.AccessibleName = "Correo";
            this.correo.AutoSize = false;
            this.correo.BorderStyle = BorderStyle.None;
            this.correo.ReadOnly = false;
            this.correo.Margin = new Padding(0);
            this.correo.Text = "";
            this.correo.TabIndex = 15;
            this.marcoCorreo.Controls.Add(this.correo);

            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Location = new Point(35, 262);
            this.btnNuevo.Size = new Size(192, 35);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnNuevo.BackColor = Color.FromArgb(253, 254, 255);
            this.btnNuevo.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.TabIndex = 16;
            this.Controls.Add(this.btnNuevo);

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Location = new Point(240, 262);
            this.btnGuardar.Size = new Size(184, 35);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(7, 68, 105);
            this.btnGuardar.BackColor = Color.FromArgb(7, 68, 105);
            this.btnGuardar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.TabIndex = 17;
            this.Controls.Add(this.btnGuardar);

            this.btnModificar = new System.Windows.Forms.Button();
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Location = new Point(436, 262);
            this.btnModificar.Size = new Size(177, 35);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.FlatStyle = FlatStyle.Flat;
            this.btnModificar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnModificar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnModificar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.TabIndex = 18;
            this.Controls.Add(this.btnModificar);

            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new Point(625, 262);
            this.btnBuscar.Size = new Size(180, 35);
            this.btnBuscar.Text = "Buscar DNI";
            this.btnBuscar.FlatStyle = FlatStyle.Flat;
            this.btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnBuscar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnBuscar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.TabIndex = 19;
            this.Controls.Add(this.btnBuscar);

            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Location = new Point(819, 262);
            this.btnCancelar.Size = new Size(180, 35);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnCancelar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnCancelar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.TabIndex = 20;
            this.Controls.Add(this.btnCancelar);

            this.grid = new System.Windows.Forms.DataGridView();
            this.grid.Name = "grid";
            this.grid.Location = new Point(35, 318);
            this.grid.Size = new Size(964, 112);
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
            this.grid.TabIndex = 21;
            this.Controls.Add(this.grid);



            this.lblAuditoria = new System.Windows.Forms.Label();
            this.lblAuditoria.Name = "lblAuditoria";
            this.lblAuditoria.Location = new Point(26, 472);
            this.lblAuditoria.Size = new Size(978, 30);
            this.lblAuditoria.Text = "Auditoria · Solo lectura";
            this.lblAuditoria.AutoSize = false;
            this.lblAuditoria.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAuditoria.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblAuditoria.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblAuditoria.TabIndex = 23;

            this.Controls.Add(this.lblAuditoria);

            this.lblAuditoriaRegla = new System.Windows.Forms.Panel();
            this.lblAuditoriaRegla.Name = "lblAuditoriaRegla";
            this.lblAuditoriaRegla.Location = new Point(26, 504);
            this.lblAuditoriaRegla.Size = new Size(978, 1);
            this.lblAuditoriaRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblAuditoriaRegla.TabIndex = 24;
            this.lblAuditoriaRegla.TabStop = false;
            this.Controls.Add(this.lblAuditoriaRegla);

            this.lblCreadoPorTitulo = new System.Windows.Forms.Label();
            this.lblCreadoPorTitulo.Name = "lblCreadoPorTitulo";
            this.lblCreadoPorTitulo.Location = new Point(26, 511);
            this.lblCreadoPorTitulo.Size = new Size(233, 19);
            this.lblCreadoPorTitulo.Text = "Creado por";
            this.lblCreadoPorTitulo.AutoSize = false;
            this.lblCreadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoPorTitulo.TabIndex = 25;

            this.Controls.Add(this.lblCreadoPorTitulo);

            this.lblCreadoPor = new System.Windows.Forms.Label();
            this.lblCreadoPor.Name = "lblCreadoPor";
            this.lblCreadoPor.Location = new Point(26, 532);
            this.lblCreadoPor.Size = new Size(233, 32);
            this.lblCreadoPor.Text = "—";
            this.lblCreadoPor.AutoSize = false;
            this.lblCreadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoPor.BackColor = Color.FromArgb(253, 254, 255);
            this.lblCreadoPor.TabIndex = 26;
            this.Controls.Add(this.lblCreadoPor);

            this.lblCreadoElTitulo = new System.Windows.Forms.Label();
            this.lblCreadoElTitulo.Name = "lblCreadoElTitulo";
            this.lblCreadoElTitulo.Location = new Point(274, 511);
            this.lblCreadoElTitulo.Size = new Size(233, 19);
            this.lblCreadoElTitulo.Text = "Creado el";
            this.lblCreadoElTitulo.AutoSize = false;
            this.lblCreadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoElTitulo.TabIndex = 27;

            this.Controls.Add(this.lblCreadoElTitulo);

            this.lblCreadoEl = new System.Windows.Forms.Label();
            this.lblCreadoEl.Name = "lblCreadoEl";
            this.lblCreadoEl.Location = new Point(274, 532);
            this.lblCreadoEl.Size = new Size(233, 32);
            this.lblCreadoEl.Text = "—";
            this.lblCreadoEl.AutoSize = false;
            this.lblCreadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoEl.BackColor = Color.FromArgb(253, 254, 255);
            this.lblCreadoEl.TabIndex = 28;
            this.Controls.Add(this.lblCreadoEl);

            this.lblModificadoPorTitulo = new System.Windows.Forms.Label();
            this.lblModificadoPorTitulo.Name = "lblModificadoPorTitulo";
            this.lblModificadoPorTitulo.Location = new Point(523, 511);
            this.lblModificadoPorTitulo.Size = new Size(233, 19);
            this.lblModificadoPorTitulo.Text = "Modificado por";
            this.lblModificadoPorTitulo.AutoSize = false;
            this.lblModificadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoPorTitulo.TabIndex = 29;

            this.Controls.Add(this.lblModificadoPorTitulo);

            this.lblModificadoPor = new System.Windows.Forms.Label();
            this.lblModificadoPor.Name = "lblModificadoPor";
            this.lblModificadoPor.Location = new Point(523, 532);
            this.lblModificadoPor.Size = new Size(233, 32);
            this.lblModificadoPor.Text = "—";
            this.lblModificadoPor.AutoSize = false;
            this.lblModificadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoPor.BackColor = Color.FromArgb(253, 254, 255);
            this.lblModificadoPor.TabIndex = 30;
            this.Controls.Add(this.lblModificadoPor);

            this.lblModificadoElTitulo = new System.Windows.Forms.Label();
            this.lblModificadoElTitulo.Name = "lblModificadoElTitulo";
            this.lblModificadoElTitulo.Location = new Point(771, 511);
            this.lblModificadoElTitulo.Size = new Size(233, 19);
            this.lblModificadoElTitulo.Text = "Modificado el";
            this.lblModificadoElTitulo.AutoSize = false;
            this.lblModificadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoElTitulo.TabIndex = 31;

            this.Controls.Add(this.lblModificadoElTitulo);

            this.lblModificadoEl = new System.Windows.Forms.Label();
            this.lblModificadoEl.Name = "lblModificadoEl";
            this.lblModificadoEl.Location = new Point(771, 532);
            this.lblModificadoEl.Size = new Size(233, 32);
            this.lblModificadoEl.Text = "—";
            this.lblModificadoEl.AutoSize = false;
            this.lblModificadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoEl.BackColor = Color.FromArgb(253, 254, 255);
            this.lblModificadoEl.TabIndex = 32;
            this.Controls.Add(this.lblModificadoEl);

            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellClick);

            this.ResumeLayout(false);
        }
    }
}
