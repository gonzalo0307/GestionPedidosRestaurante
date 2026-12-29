using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmProductos
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblDatosProducto;
        private Panel lblDatosProductoRegla;
        private Label lblNombre;
        private Panel marcoNombre;
        private TextBox nombre;
        private Label lblCategoria;
        private Panel marcoCategoria;
        private TextBox categoria;
        private Label lblTipo;
        private ComboBox tipo;
        private Label lblPrecio;
        private Panel marcoPrecio;
        private TextBox precio;
        private Label lblDetalle1;
        private ComboBox d1;
        private Label lblDetalle2;
        private Panel marcoD2;
        private TextBox d2;
        private Label lblAyudaTipo;
        private CheckBox disponible;
        private Label lblActivo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnModificar;
        private Button btnBaja;
        private Button btnCancelar;
        private Button btnVerInactivos;
        private Label lblBuscar;
        private Panel marcoFiltro;
        private TextBox filtro;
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
            this.ClientSize = new Size(1032, 644);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(237, 243, 248);
            this.Text = "Productos";
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 49);
            this.lblTitulo.Text = "Productos";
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
            this.lblSubtitulo.Location = new Point(0, 49);
            this.lblSubtitulo.Size = new Size(1032, 28);
            this.lblSubtitulo.Text = "Catalogo de platos y bebidas, precios y disponibilidad";
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = Color.FromArgb(223, 234, 243);
            this.lblSubtitulo.Padding = new Padding(28, 0, 0, 0);
            this.lblSubtitulo.BackColor = Color.FromArgb(23, 59, 81);
            this.lblSubtitulo.TabIndex = 1;

            this.Controls.Add(this.lblSubtitulo);

            this.lblDatosProducto = new System.Windows.Forms.Label();
            this.lblDatosProducto.Name = "lblDatosProducto";
            this.lblDatosProducto.Location = new Point(24, 91);
            this.lblDatosProducto.Size = new Size(985, 30);
            this.lblDatosProducto.Text = "Datos del producto";
            this.lblDatosProducto.AutoSize = false;
            this.lblDatosProducto.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDatosProducto.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblDatosProducto.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblDatosProducto.TabIndex = 2;

            this.Controls.Add(this.lblDatosProducto);

            this.lblDatosProductoRegla = new System.Windows.Forms.Panel();
            this.lblDatosProductoRegla.Name = "lblDatosProductoRegla";
            this.lblDatosProductoRegla.Location = new Point(24, 122);
            this.lblDatosProductoRegla.Size = new Size(985, 1);
            this.lblDatosProductoRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblDatosProductoRegla.TabIndex = 3;
            this.lblDatosProductoRegla.TabStop = false;
            this.Controls.Add(this.lblDatosProductoRegla);

            this.lblNombre = new System.Windows.Forms.Label();
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Location = new Point(30, 133);
            this.lblNombre.Size = new Size(282, 18);
            this.lblNombre.Text = "Nombre";
            this.lblNombre.AutoSize = false;
            this.lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            this.lblNombre.Font = new Font("Segoe UI", 10F);
            this.lblNombre.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblNombre.TabIndex = 4;

            this.Controls.Add(this.lblNombre);

            this.marcoNombre = new System.Windows.Forms.Panel();
            this.marcoNombre.Name = "marcoNombre";
            this.marcoNombre.Location = new Point(30, 158);
            this.marcoNombre.Size = new Size(282, 32);
            this.marcoNombre.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoNombre.TabIndex = 5;
            this.Controls.Add(this.marcoNombre);

            this.nombre = new System.Windows.Forms.TextBox();
            this.nombre.Name = "nombre";
            this.nombre.Location = new Point(7, 4);
            this.nombre.Size = new Size(268, 26);
            this.nombre.Font = new Font("Segoe UI", 11F);
            this.nombre.ForeColor = Color.FromArgb(23, 49, 69);
            this.nombre.BackColor = Color.FromArgb(253, 254, 255);
            this.nombre.AccessibleName = "Nombre";
            this.nombre.AutoSize = false;
            this.nombre.BorderStyle = BorderStyle.None;
            this.nombre.ReadOnly = false;
            this.nombre.Margin = new Padding(0);
            this.nombre.Text = "";
            this.nombre.TabIndex = 6;
            this.marcoNombre.Controls.Add(this.nombre);

            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Location = new Point(329, 133);
            this.lblCategoria.Size = new Size(212, 18);
            this.lblCategoria.Text = "Categoria";
            this.lblCategoria.AutoSize = false;
            this.lblCategoria.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCategoria.Font = new Font("Segoe UI", 10F);
            this.lblCategoria.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCategoria.TabIndex = 7;

            this.Controls.Add(this.lblCategoria);

            this.marcoCategoria = new System.Windows.Forms.Panel();
            this.marcoCategoria.Name = "marcoCategoria";
            this.marcoCategoria.Location = new Point(329, 158);
            this.marcoCategoria.Size = new Size(212, 32);
            this.marcoCategoria.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoCategoria.TabIndex = 8;
            this.Controls.Add(this.marcoCategoria);

            this.categoria = new System.Windows.Forms.TextBox();
            this.categoria.Name = "categoria";
            this.categoria.Location = new Point(7, 4);
            this.categoria.Size = new Size(198, 26);
            this.categoria.Font = new Font("Segoe UI", 11F);
            this.categoria.ForeColor = Color.FromArgb(23, 49, 69);
            this.categoria.BackColor = Color.FromArgb(253, 254, 255);
            this.categoria.AccessibleName = "Categoria";
            this.categoria.AutoSize = false;
            this.categoria.BorderStyle = BorderStyle.None;
            this.categoria.ReadOnly = false;
            this.categoria.Margin = new Padding(0);
            this.categoria.Text = "";
            this.categoria.TabIndex = 9;
            this.marcoCategoria.Controls.Add(this.categoria);

            this.lblTipo = new System.Windows.Forms.Label();
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Location = new Point(558, 133);
            this.lblTipo.Size = new Size(214, 18);
            this.lblTipo.Text = "Tipo de producto";
            this.lblTipo.AutoSize = false;
            this.lblTipo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTipo.Font = new Font("Segoe UI", 10F);
            this.lblTipo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblTipo.TabIndex = 10;

            this.Controls.Add(this.lblTipo);

            this.tipo = new System.Windows.Forms.ComboBox();
            this.tipo.Name = "tipo";
            this.tipo.Location = new Point(558, 158);
            this.tipo.Size = new Size(214, 32);
            this.tipo.Font = new Font("Segoe UI", 11F);
            this.tipo.ForeColor = Color.FromArgb(23, 49, 69);
            this.tipo.BackColor = Color.FromArgb(253, 254, 255);
            this.tipo.AccessibleName = "Tipo de producto";
            this.tipo.FlatStyle = FlatStyle.Flat;
            this.tipo.DrawMode = DrawMode.OwnerDrawFixed;
            this.tipo.ItemHeight = 23;
            this.tipo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.tipo.Items.Add("Plato");
            this.tipo.Items.Add("Bebida");
            this.tipo.TabIndex = 11;
            this.Controls.Add(this.tipo);

            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Location = new Point(791, 133);
            this.lblPrecio.Size = new Size(212, 18);
            this.lblPrecio.Text = "Precio S/";
            this.lblPrecio.AutoSize = false;
            this.lblPrecio.TextAlign = ContentAlignment.MiddleLeft;
            this.lblPrecio.Font = new Font("Segoe UI", 10F);
            this.lblPrecio.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblPrecio.TabIndex = 12;

            this.Controls.Add(this.lblPrecio);

            this.marcoPrecio = new System.Windows.Forms.Panel();
            this.marcoPrecio.Name = "marcoPrecio";
            this.marcoPrecio.Location = new Point(791, 158);
            this.marcoPrecio.Size = new Size(212, 32);
            this.marcoPrecio.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoPrecio.TabIndex = 13;
            this.Controls.Add(this.marcoPrecio);

            this.precio = new System.Windows.Forms.TextBox();
            this.precio.Name = "precio";
            this.precio.Location = new Point(7, 4);
            this.precio.Size = new Size(198, 26);
            this.precio.Font = new Font("Segoe UI", 11F);
            this.precio.ForeColor = Color.FromArgb(23, 49, 69);
            this.precio.BackColor = Color.FromArgb(253, 254, 255);
            this.precio.AccessibleName = "Precio S/";
            this.precio.AutoSize = false;
            this.precio.BorderStyle = BorderStyle.None;
            this.precio.ReadOnly = false;
            this.precio.Margin = new Padding(0);
            this.precio.Text = "";
            this.precio.TabIndex = 14;
            this.marcoPrecio.Controls.Add(this.precio);

            this.lblDetalle1 = new System.Windows.Forms.Label();
            this.lblDetalle1.Name = "lblDetalle1";
            this.lblDetalle1.Location = new Point(30, 196);
            this.lblDetalle1.Size = new Size(254, 18);
            this.lblDetalle1.Text = "Tipo de plato";
            this.lblDetalle1.AutoSize = false;
            this.lblDetalle1.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDetalle1.Font = new Font("Segoe UI", 10F);
            this.lblDetalle1.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblDetalle1.TabIndex = 15;

            this.Controls.Add(this.lblDetalle1);

            this.d1 = new System.Windows.Forms.ComboBox();
            this.d1.Name = "d1";
            this.d1.Location = new Point(30, 220);
            this.d1.Size = new Size(254, 32);
            this.d1.Font = new Font("Segoe UI", 11F);
            this.d1.ForeColor = Color.FromArgb(23, 49, 69);
            this.d1.BackColor = Color.FromArgb(253, 254, 255);
            this.d1.AccessibleName = "Tipo de plato";
            this.d1.FlatStyle = FlatStyle.Flat;
            this.d1.DrawMode = DrawMode.OwnerDrawFixed;
            this.d1.ItemHeight = 23;
            this.d1.DropDownStyle = ComboBoxStyle.DropDown;
            this.d1.Text = "";
            this.d1.TabIndex = 16;
            this.Controls.Add(this.d1);

            this.lblDetalle2 = new System.Windows.Forms.Label();
            this.lblDetalle2.Name = "lblDetalle2";
            this.lblDetalle2.Location = new Point(303, 196);
            this.lblDetalle2.Size = new Size(220, 18);
            this.lblDetalle2.Text = "Preparacion (min)";
            this.lblDetalle2.AutoSize = false;
            this.lblDetalle2.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDetalle2.Font = new Font("Segoe UI", 10F);
            this.lblDetalle2.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblDetalle2.TabIndex = 17;

            this.Controls.Add(this.lblDetalle2);

            this.marcoD2 = new System.Windows.Forms.Panel();
            this.marcoD2.Name = "marcoD2";
            this.marcoD2.Location = new Point(303, 220);
            this.marcoD2.Size = new Size(220, 32);
            this.marcoD2.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoD2.TabIndex = 18;
            this.Controls.Add(this.marcoD2);

            this.d2 = new System.Windows.Forms.TextBox();
            this.d2.Name = "d2";
            this.d2.Location = new Point(7, 4);
            this.d2.Size = new Size(206, 26);
            this.d2.Font = new Font("Segoe UI", 11F);
            this.d2.ForeColor = Color.FromArgb(23, 49, 69);
            this.d2.BackColor = Color.FromArgb(253, 254, 255);
            this.d2.AccessibleName = "Preparacion (min)";
            this.d2.AutoSize = false;
            this.d2.BorderStyle = BorderStyle.None;
            this.d2.ReadOnly = false;
            this.d2.Margin = new Padding(0);
            this.d2.Text = "";
            this.d2.TabIndex = 19;
            this.marcoD2.Controls.Add(this.d2);

            this.lblAyudaTipo = new System.Windows.Forms.Label();
            this.lblAyudaTipo.Name = "lblAyudaTipo";
            this.lblAyudaTipo.Location = new Point(546, 224);
            this.lblAyudaTipo.Size = new Size(455, 28);
            this.lblAyudaTipo.Text = "Para Bebida se muestran Tipo de bebida y Presentacion.";
            this.lblAyudaTipo.AutoSize = false;
            this.lblAyudaTipo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAyudaTipo.Font = new Font("Segoe UI", 9.5F);
            this.lblAyudaTipo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblAyudaTipo.TabIndex = 20;

            this.Controls.Add(this.lblAyudaTipo);

            this.disponible = new System.Windows.Forms.CheckBox();
            this.disponible.Name = "disponible";
            this.disponible.Location = new Point(30, 256);
            this.disponible.Size = new Size(156, 32);
            this.disponible.Font = new Font("Segoe UI", 10.5F);
            this.disponible.Text = "Disponible";
            this.disponible.Checked = true;
            this.disponible.TabIndex = 21;
            this.Controls.Add(this.disponible);

            this.lblActivo = new System.Windows.Forms.Label();
            this.lblActivo.Name = "lblActivo";
            this.lblActivo.Location = new Point(200, 256);
            this.lblActivo.Size = new Size(348, 32);
            this.lblActivo.Text = "Activo: Si · Solo lectura";
            this.lblActivo.AutoSize = false;
            this.lblActivo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblActivo.Font = new Font("Segoe UI", 10F);
            this.lblActivo.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblActivo.TabIndex = 22;

            this.Controls.Add(this.lblActivo);

            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Location = new Point(30, 296);
            this.btnNuevo.Size = new Size(152, 35);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnNuevo.BackColor = Color.FromArgb(253, 254, 255);
            this.btnNuevo.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnNuevo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnNuevo.UseVisualStyleBackColor = false;
            this.btnNuevo.TabIndex = 23;
            this.Controls.Add(this.btnNuevo);

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Location = new Point(194, 296);
            this.btnGuardar.Size = new Size(152, 35);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.FlatStyle = FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderColor = Color.FromArgb(23, 59, 81);
            this.btnGuardar.BackColor = Color.FromArgb(23, 59, 81);
            this.btnGuardar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.TabIndex = 24;
            this.Controls.Add(this.btnGuardar);

            this.btnModificar = new System.Windows.Forms.Button();
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Location = new Point(359, 296);
            this.btnModificar.Size = new Size(152, 35);
            this.btnModificar.Text = "Modificar";
            this.btnModificar.FlatStyle = FlatStyle.Flat;
            this.btnModificar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnModificar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnModificar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.TabIndex = 25;
            this.Controls.Add(this.btnModificar);

            this.btnBaja = new System.Windows.Forms.Button();
            this.btnBaja.Name = "btnBaja";
            this.btnBaja.Location = new Point(523, 296);
            this.btnBaja.Size = new Size(152, 35);
            this.btnBaja.Text = "Desactivar";
            this.btnBaja.FlatStyle = FlatStyle.Flat;
            this.btnBaja.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnBaja.BackColor = Color.FromArgb(253, 254, 255);
            this.btnBaja.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnBaja.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBaja.UseVisualStyleBackColor = false;
            this.btnBaja.TabIndex = 26;
            this.Controls.Add(this.btnBaja);

            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Location = new Point(688, 296);
            this.btnCancelar.Size = new Size(152, 35);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnCancelar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnCancelar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.TabIndex = 27;
            this.Controls.Add(this.btnCancelar);

            this.btnVerInactivos = new System.Windows.Forms.Button();
            this.btnVerInactivos.Name = "btnVerInactivos";
            this.btnVerInactivos.Location = new Point(852, 296);
            this.btnVerInactivos.Size = new Size(152, 35);
            this.btnVerInactivos.Text = "Ver inactivos";
            this.btnVerInactivos.FlatStyle = FlatStyle.Flat;
            this.btnVerInactivos.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnVerInactivos.BackColor = Color.FromArgb(253, 254, 255);
            this.btnVerInactivos.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnVerInactivos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnVerInactivos.UseVisualStyleBackColor = false;
            this.btnVerInactivos.TabIndex = 28;
            this.Controls.Add(this.btnVerInactivos);

            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Location = new Point(30, 341);
            this.lblBuscar.Size = new Size(612, 18);
            this.lblBuscar.Text = "Buscar por nombre";
            this.lblBuscar.AutoSize = false;
            this.lblBuscar.TextAlign = ContentAlignment.MiddleLeft;
            this.lblBuscar.Font = new Font("Segoe UI", 10F);
            this.lblBuscar.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblBuscar.TabIndex = 29;

            this.Controls.Add(this.lblBuscar);

            this.marcoFiltro = new System.Windows.Forms.Panel();
            this.marcoFiltro.Name = "marcoFiltro";
            this.marcoFiltro.Location = new Point(30, 366);
            this.marcoFiltro.Size = new Size(612, 32);
            this.marcoFiltro.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoFiltro.TabIndex = 30;
            this.Controls.Add(this.marcoFiltro);

            this.filtro = new System.Windows.Forms.TextBox();
            this.filtro.Name = "filtro";
            this.filtro.Location = new Point(7, 4);
            this.filtro.Size = new Size(598, 26);
            this.filtro.Font = new Font("Segoe UI", 11F);
            this.filtro.ForeColor = Color.FromArgb(23, 49, 69);
            this.filtro.BackColor = Color.FromArgb(253, 254, 255);
            this.filtro.AccessibleName = "Buscar por nombre";
            this.filtro.AutoSize = false;
            this.filtro.BorderStyle = BorderStyle.None;
            this.filtro.ReadOnly = false;
            this.filtro.Margin = new Padding(0);
            this.filtro.Text = "";
            this.filtro.TabIndex = 31;
            this.marcoFiltro.Controls.Add(this.filtro);

            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new Point(658, 366);
            this.btnBuscar.Size = new Size(149, 35);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.FlatStyle = FlatStyle.Flat;
            this.btnBuscar.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnBuscar.BackColor = Color.FromArgb(253, 254, 255);
            this.btnBuscar.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.TabIndex = 32;
            this.Controls.Add(this.btnBuscar);

            this.grid = new System.Windows.Forms.DataGridView();
            this.grid.Name = "grid";
            this.grid.Location = new Point(30, 418);
            this.grid.Size = new Size(973, 121);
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
            this.grid.ColumnHeadersHeight = 24;
            this.grid.RowTemplate.Height = 23;
            this.grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            this.grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.grid.ScrollBars = ScrollBars.Vertical;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            this.grid.Font = new Font("Segoe UI", 10F);
            this.grid.DefaultCellStyle.BackColor = Color.FromArgb(253, 254, 255);
            this.grid.DefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 237, 249);
            this.grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 49, 69);
            this.grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.grid.DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            this.grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(217, 230, 240);
            this.grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(23, 49, 69);
            this.grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
            this.grid.TabIndex = 33;
            this.Controls.Add(this.grid);

            this.lblAuditoria = new System.Windows.Forms.Label();
            this.lblAuditoria.Name = "lblAuditoria";
            this.lblAuditoria.Location = new Point(24, 548);
            this.lblAuditoria.Size = new Size(985, 30);
            this.lblAuditoria.Text = "Auditoria · Solo lectura";
            this.lblAuditoria.AutoSize = false;
            this.lblAuditoria.TextAlign = ContentAlignment.MiddleLeft;
            this.lblAuditoria.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblAuditoria.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblAuditoria.TabIndex = 34;

            this.Controls.Add(this.lblAuditoria);

            this.lblAuditoriaRegla = new System.Windows.Forms.Panel();
            this.lblAuditoriaRegla.Name = "lblAuditoriaRegla";
            this.lblAuditoriaRegla.Location = new Point(24, 579);
            this.lblAuditoriaRegla.Size = new Size(985, 1);
            this.lblAuditoriaRegla.BackColor = Color.FromArgb(204, 219, 231);
            this.lblAuditoriaRegla.TabIndex = 35;
            this.lblAuditoriaRegla.TabStop = false;
            this.Controls.Add(this.lblAuditoriaRegla);

            this.lblCreadoPorTitulo = new System.Windows.Forms.Label();
            this.lblCreadoPorTitulo.Name = "lblCreadoPorTitulo";
            this.lblCreadoPorTitulo.Location = new Point(24, 586);
            this.lblCreadoPorTitulo.Size = new Size(235, 19);
            this.lblCreadoPorTitulo.Text = "Creado por";
            this.lblCreadoPorTitulo.AutoSize = false;
            this.lblCreadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoPorTitulo.TabIndex = 36;

            this.Controls.Add(this.lblCreadoPorTitulo);

            this.lblCreadoPor = new System.Windows.Forms.Label();
            this.lblCreadoPor.Name = "lblCreadoPor";
            this.lblCreadoPor.Location = new Point(24, 607);
            this.lblCreadoPor.Size = new Size(235, 32);
            this.lblCreadoPor.Text = "—";
            this.lblCreadoPor.AutoSize = false;
            this.lblCreadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoPor.TabIndex = 37;
            this.Controls.Add(this.lblCreadoPor);

            this.lblCreadoElTitulo = new System.Windows.Forms.Label();
            this.lblCreadoElTitulo.Name = "lblCreadoElTitulo";
            this.lblCreadoElTitulo.Location = new Point(274, 586);
            this.lblCreadoElTitulo.Size = new Size(235, 19);
            this.lblCreadoElTitulo.Text = "Creado el";
            this.lblCreadoElTitulo.AutoSize = false;
            this.lblCreadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblCreadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblCreadoElTitulo.TabIndex = 38;

            this.Controls.Add(this.lblCreadoElTitulo);

            this.lblCreadoEl = new System.Windows.Forms.Label();
            this.lblCreadoEl.Name = "lblCreadoEl";
            this.lblCreadoEl.Location = new Point(274, 607);
            this.lblCreadoEl.Size = new Size(235, 32);
            this.lblCreadoEl.Text = "—";
            this.lblCreadoEl.AutoSize = false;
            this.lblCreadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblCreadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblCreadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblCreadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblCreadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblCreadoEl.TabIndex = 39;
            this.Controls.Add(this.lblCreadoEl);

            this.lblModificadoPorTitulo = new System.Windows.Forms.Label();
            this.lblModificadoPorTitulo.Name = "lblModificadoPorTitulo";
            this.lblModificadoPorTitulo.Location = new Point(524, 586);
            this.lblModificadoPorTitulo.Size = new Size(235, 19);
            this.lblModificadoPorTitulo.Text = "Modificado por";
            this.lblModificadoPorTitulo.AutoSize = false;
            this.lblModificadoPorTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPorTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoPorTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoPorTitulo.TabIndex = 40;

            this.Controls.Add(this.lblModificadoPorTitulo);

            this.lblModificadoPor = new System.Windows.Forms.Label();
            this.lblModificadoPor.Name = "lblModificadoPor";
            this.lblModificadoPor.Location = new Point(524, 607);
            this.lblModificadoPor.Size = new Size(235, 32);
            this.lblModificadoPor.Text = "—";
            this.lblModificadoPor.AutoSize = false;
            this.lblModificadoPor.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoPor.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoPor.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoPor.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoPor.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoPor.TabIndex = 41;
            this.Controls.Add(this.lblModificadoPor);

            this.lblModificadoElTitulo = new System.Windows.Forms.Label();
            this.lblModificadoElTitulo.Name = "lblModificadoElTitulo";
            this.lblModificadoElTitulo.Location = new Point(774, 586);
            this.lblModificadoElTitulo.Size = new Size(235, 19);
            this.lblModificadoElTitulo.Text = "Modificado el";
            this.lblModificadoElTitulo.AutoSize = false;
            this.lblModificadoElTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoElTitulo.Font = new Font("Segoe UI", 10F);
            this.lblModificadoElTitulo.ForeColor = Color.FromArgb(76, 105, 126);
            this.lblModificadoElTitulo.TabIndex = 42;

            this.Controls.Add(this.lblModificadoElTitulo);

            this.lblModificadoEl = new System.Windows.Forms.Label();
            this.lblModificadoEl.Name = "lblModificadoEl";
            this.lblModificadoEl.Location = new Point(774, 607);
            this.lblModificadoEl.Size = new Size(235, 32);
            this.lblModificadoEl.Text = "—";
            this.lblModificadoEl.AutoSize = false;
            this.lblModificadoEl.TextAlign = ContentAlignment.MiddleLeft;
            this.lblModificadoEl.Font = new Font("Segoe UI", 10.5F);
            this.lblModificadoEl.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblModificadoEl.Padding = new Padding(7, 0, 0, 0);
            this.lblModificadoEl.BackColor = Color.FromArgb(217, 230, 240);
            this.lblModificadoEl.TabIndex = 43;
            this.Controls.Add(this.lblModificadoEl);

            this.tipo.SelectedIndexChanged += new System.EventHandler(this.tipo_SelectedIndexChanged);
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            this.btnBaja.Click += new System.EventHandler(this.btnBaja_Click);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnVerInactivos.Click += new System.EventHandler(this.btnVerInactivos_Click);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            this.filtro.KeyDown += new System.Windows.Forms.KeyEventHandler(this.filtro_KeyDown);
            this.grid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellClick);

            this.ResumeLayout(false);
        }
    }
}
