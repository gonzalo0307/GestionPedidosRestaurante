using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmPrincipal
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblOperador;
        private Button btnClientes;
        private Button btnProductos;
        private Button btnMesas;
        private Button btnPedidos;
        private Button btnSeguimiento;
        private Button btnHistorial;
        private Button btnCobros;
        private Button btnReportes;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1032, 690);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(237, 243, 248);
            this.Text = "Panel principal";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 47);
            this.lblTitulo.Text = "Panel principal";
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
            this.lblSubtitulo.Text = "Gestion de Pedidos de Restaurante";
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = Color.FromArgb(223, 234, 243);
            this.lblSubtitulo.Padding = new Padding(28, 0, 0, 0);
            this.lblSubtitulo.BackColor = Color.FromArgb(23, 59, 81);
            this.lblSubtitulo.TabIndex = 1;

            this.Controls.Add(this.lblSubtitulo);

            this.lblOperador = new System.Windows.Forms.Label();
            this.lblOperador.Name = "lblOperador";
            this.lblOperador.Location = new Point(26, 94);
            this.lblOperador.Size = new Size(508, 32);
            this.lblOperador.Text = "Operador: Administrador";
            this.lblOperador.AutoSize = false;
            this.lblOperador.TextAlign = ContentAlignment.MiddleLeft;
            this.lblOperador.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.lblOperador.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblOperador.TabIndex = 2;

            this.Controls.Add(this.lblOperador);

            this.btnClientes = new System.Windows.Forms.Button();
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Location = new Point(26, 182);
            this.btnClientes.Size = new Size(233, 114);
            this.btnClientes.Text = "CLIENTES";
            this.btnClientes.FlatStyle = FlatStyle.Flat;
            this.btnClientes.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnClientes.BackColor = Color.FromArgb(253, 254, 255);
            this.btnClientes.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnClientes.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnClientes.UseVisualStyleBackColor = false;
            this.btnClientes.TabIndex = 3;
            this.Controls.Add(this.btnClientes);

            this.btnProductos = new System.Windows.Forms.Button();
            this.btnProductos.Name = "btnProductos";
            this.btnProductos.Location = new Point(273, 182);
            this.btnProductos.Size = new Size(233, 114);
            this.btnProductos.Text = "PRODUCTOS";
            this.btnProductos.FlatStyle = FlatStyle.Flat;
            this.btnProductos.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnProductos.BackColor = Color.FromArgb(253, 254, 255);
            this.btnProductos.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnProductos.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnProductos.UseVisualStyleBackColor = false;
            this.btnProductos.TabIndex = 4;
            this.Controls.Add(this.btnProductos);

            this.btnMesas = new System.Windows.Forms.Button();
            this.btnMesas.Name = "btnMesas";
            this.btnMesas.Location = new Point(522, 182);
            this.btnMesas.Size = new Size(233, 114);
            this.btnMesas.Text = "MESAS";
            this.btnMesas.FlatStyle = FlatStyle.Flat;
            this.btnMesas.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnMesas.BackColor = Color.FromArgb(253, 254, 255);
            this.btnMesas.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnMesas.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnMesas.UseVisualStyleBackColor = false;
            this.btnMesas.TabIndex = 5;
            this.Controls.Add(this.btnMesas);

            this.btnPedidos = new System.Windows.Forms.Button();
            this.btnPedidos.Name = "btnPedidos";
            this.btnPedidos.Location = new Point(770, 182);
            this.btnPedidos.Size = new Size(233, 114);
            this.btnPedidos.Text = "PEDIDOS";
            this.btnPedidos.FlatStyle = FlatStyle.Flat;
            this.btnPedidos.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnPedidos.BackColor = Color.FromArgb(253, 254, 255);
            this.btnPedidos.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnPedidos.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnPedidos.UseVisualStyleBackColor = false;
            this.btnPedidos.TabIndex = 6;
            this.Controls.Add(this.btnPedidos);

            this.btnSeguimiento = new System.Windows.Forms.Button();
            this.btnSeguimiento.Name = "btnSeguimiento";
            this.btnSeguimiento.Location = new Point(26, 327);
            this.btnSeguimiento.Size = new Size(233, 114);
            this.btnSeguimiento.Text = "SEGUIMIENTO";
            this.btnSeguimiento.FlatStyle = FlatStyle.Flat;
            this.btnSeguimiento.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnSeguimiento.BackColor = Color.FromArgb(253, 254, 255);
            this.btnSeguimiento.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnSeguimiento.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnSeguimiento.UseVisualStyleBackColor = false;
            this.btnSeguimiento.TabIndex = 7;
            this.Controls.Add(this.btnSeguimiento);

            this.btnHistorial = new System.Windows.Forms.Button();
            this.btnHistorial.Name = "btnHistorial";
            this.btnHistorial.Location = new Point(273, 327);
            this.btnHistorial.Size = new Size(233, 114);
            this.btnHistorial.Text = "HISTORIAL";
            this.btnHistorial.FlatStyle = FlatStyle.Flat;
            this.btnHistorial.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnHistorial.BackColor = Color.FromArgb(253, 254, 255);
            this.btnHistorial.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnHistorial.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnHistorial.UseVisualStyleBackColor = false;
            this.btnHistorial.TabIndex = 8;
            this.Controls.Add(this.btnHistorial);

            this.btnCobros = new System.Windows.Forms.Button();
            this.btnCobros.Name = "btnCobros";
            this.btnCobros.Location = new Point(522, 327);
            this.btnCobros.Size = new Size(233, 114);
            this.btnCobros.Text = "COBROS";
            this.btnCobros.FlatStyle = FlatStyle.Flat;
            this.btnCobros.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnCobros.BackColor = Color.FromArgb(253, 254, 255);
            this.btnCobros.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnCobros.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnCobros.UseVisualStyleBackColor = false;
            this.btnCobros.TabIndex = 9;
            this.Controls.Add(this.btnCobros);

            this.btnReportes = new System.Windows.Forms.Button();
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Location = new Point(770, 327);
            this.btnReportes.Size = new Size(233, 114);
            this.btnReportes.Text = "REPORTES";
            this.btnReportes.FlatStyle = FlatStyle.Flat;
            this.btnReportes.FlatAppearance.BorderColor = Color.FromArgb(204, 219, 231);
            this.btnReportes.BackColor = Color.FromArgb(253, 254, 255);
            this.btnReportes.ForeColor = Color.FromArgb(23, 49, 69);
            this.btnReportes.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnReportes.UseVisualStyleBackColor = false;
            this.btnReportes.TabIndex = 10;
            this.Controls.Add(this.btnReportes);

            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
            this.btnMesas.Click += new System.EventHandler(this.btnMesas_Click);
            this.btnPedidos.Click += new System.EventHandler(this.btnPedidos_Click);
            this.btnSeguimiento.Click += new System.EventHandler(this.btnSeguimiento_Click);
            this.btnHistorial.Click += new System.EventHandler(this.btnHistorial_Click);
            this.btnCobros.Click += new System.EventHandler(this.btnCobros_Click);
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);

            this.ResumeLayout(false);
        }
    }
}
