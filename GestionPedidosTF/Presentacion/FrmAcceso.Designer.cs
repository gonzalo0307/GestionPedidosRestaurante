using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    partial class FrmAcceso
    {
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblInicioSesion;
        private Panel reglaInicio;
        private Label lblUsuario;
        private Panel marcoTxtUsuario;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private Panel marcoTxtContrasena;
        private TextBox txtContrasena;
        private Button btnIngresar;
        private Label lblDemo;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1032, 649);
            this.AutoScroll = true;
            this.Font = new Font("Segoe UI", 10.5F);
            this.BackColor = Color.FromArgb(237, 243, 251);
            this.Text = "Acceso al sistema";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Location = new Point(0, 0);
            this.lblTitulo.Size = new Size(1032, 51);
            this.lblTitulo.Text = "Acceso al sistema";
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.FromArgb(255, 255, 255);
            this.lblTitulo.Padding = new Padding(26, 0, 0, 0);
            this.lblTitulo.BackColor = Color.FromArgb(18, 56, 89);
            this.lblTitulo.AccessibleRole = AccessibleRole.StaticText;
            this.lblTitulo.TabIndex = 0;

            this.Controls.Add(this.lblTitulo);

            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Location = new Point(0, 51);
            this.lblSubtitulo.Size = new Size(1032, 28);
            this.lblSubtitulo.Text = "Ingrese sus credenciales de operador";
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = Color.FromArgb(223, 234, 243);
            this.lblSubtitulo.Padding = new Padding(28, 0, 0, 0);
            this.lblSubtitulo.BackColor = Color.FromArgb(18, 56, 89);
            this.lblSubtitulo.TabIndex = 1;

            this.Controls.Add(this.lblSubtitulo);

            this.lblInicioSesion = new System.Windows.Forms.Label();
            this.lblInicioSesion.Name = "lblInicioSesion";
            this.lblInicioSesion.Location = new Point(322, 177);
            this.lblInicioSesion.Size = new Size(401, 35);
            this.lblInicioSesion.Text = "Iniciar sesion";
            this.lblInicioSesion.AutoSize = false;
            this.lblInicioSesion.TextAlign = ContentAlignment.MiddleLeft;
            this.lblInicioSesion.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblInicioSesion.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblInicioSesion.TabIndex = 2;

            this.Controls.Add(this.lblInicioSesion);

            this.reglaInicio = new System.Windows.Forms.Panel();
            this.reglaInicio.Name = "reglaInicio";
            this.reglaInicio.Location = new Point(318, 217);
            this.reglaInicio.Size = new Size(404, 1);
            this.reglaInicio.BackColor = Color.FromArgb(204, 219, 231);
            this.reglaInicio.TabIndex = 3;
            this.reglaInicio.TabStop = false;
            this.Controls.Add(this.reglaInicio);

            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Location = new Point(332, 252);
            this.lblUsuario.Size = new Size(114, 26);
            this.lblUsuario.Text = "Usuario";
            this.lblUsuario.AutoSize = false;
            this.lblUsuario.TextAlign = ContentAlignment.MiddleLeft;
            this.lblUsuario.Font = new Font("Segoe UI", 11F);
            this.lblUsuario.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblUsuario.TabIndex = 4;

            this.Controls.Add(this.lblUsuario);

            this.marcoTxtUsuario = new System.Windows.Forms.Panel();
            this.marcoTxtUsuario.Name = "marcoTxtUsuario";
            this.marcoTxtUsuario.Location = new Point(450, 247);
            this.marcoTxtUsuario.Size = new Size(257, 32);
            this.marcoTxtUsuario.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoTxtUsuario.TabIndex = 5;
            this.Controls.Add(this.marcoTxtUsuario);

            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Location = new Point(7, 4);
            this.txtUsuario.Size = new Size(243, 26);
            this.txtUsuario.Font = new Font("Segoe UI", 11F);
            this.txtUsuario.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtUsuario.BackColor = Color.FromArgb(253, 254, 255);
            this.txtUsuario.AccessibleName = "Usuario";
            this.txtUsuario.AutoSize = false;
            this.txtUsuario.BorderStyle = BorderStyle.None;
            this.txtUsuario.ReadOnly = false;
            this.txtUsuario.Margin = new Padding(0);
            this.txtUsuario.TabIndex = 6;
            this.marcoTxtUsuario.Controls.Add(this.txtUsuario);

            this.lblContrasena = new System.Windows.Forms.Label();
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Location = new Point(332, 308);
            this.lblContrasena.Size = new Size(114, 26);
            this.lblContrasena.Text = "Contrasena";
            this.lblContrasena.AutoSize = false;
            this.lblContrasena.TextAlign = ContentAlignment.MiddleLeft;
            this.lblContrasena.Font = new Font("Segoe UI", 11F);
            this.lblContrasena.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblContrasena.TabIndex = 7;

            this.Controls.Add(this.lblContrasena);

            this.marcoTxtContrasena = new System.Windows.Forms.Panel();
            this.marcoTxtContrasena.Name = "marcoTxtContrasena";
            this.marcoTxtContrasena.Location = new Point(450, 304);
            this.marcoTxtContrasena.Size = new Size(257, 32);
            this.marcoTxtContrasena.BackColor = Color.FromArgb(253, 254, 255);
            this.marcoTxtContrasena.TabIndex = 8;
            this.Controls.Add(this.marcoTxtContrasena);

            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.Location = new Point(7, 4);
            this.txtContrasena.Size = new Size(243, 26);
            this.txtContrasena.Font = new Font("Segoe UI", 11F);
            this.txtContrasena.ForeColor = Color.FromArgb(23, 49, 69);
            this.txtContrasena.BackColor = Color.FromArgb(253, 254, 255);
            this.txtContrasena.AccessibleName = "Contrasena";
            this.txtContrasena.AutoSize = false;
            this.txtContrasena.BorderStyle = BorderStyle.None;
            this.txtContrasena.ReadOnly = false;
            this.txtContrasena.Margin = new Padding(0);
            this.txtContrasena.UseSystemPasswordChar = true;
            this.txtContrasena.TabIndex = 9;
            this.marcoTxtContrasena.Controls.Add(this.txtContrasena);

            this.btnIngresar = new System.Windows.Forms.Button();
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Location = new Point(450, 371);
            this.btnIngresar.Size = new Size(259, 40);
            this.btnIngresar.Text = "INGRESAR";
            this.btnIngresar.FlatStyle = FlatStyle.Flat;
            this.btnIngresar.FlatAppearance.BorderColor = Color.FromArgb(18, 56, 89);
            this.btnIngresar.BackColor = Color.FromArgb(18, 56, 89);
            this.btnIngresar.ForeColor = Color.FromArgb(255, 255, 255);
            this.btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnIngresar.UseVisualStyleBackColor = false;
            this.btnIngresar.TabIndex = 10;
            this.Controls.Add(this.btnIngresar);

            this.lblDemo = new System.Windows.Forms.Label();
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.Location = new Point(332, 430);
            this.lblDemo.Size = new Size(450, 32);
            this.lblDemo.Text = "Acceso de demostracion: admin / admin123";
            this.lblDemo.AutoSize = false;
            this.lblDemo.TextAlign = ContentAlignment.MiddleLeft;
            this.lblDemo.Font = new Font("Segoe UI", 10.5F);
            this.lblDemo.ForeColor = Color.FromArgb(23, 49, 69);
            this.lblDemo.TabIndex = 11;

            this.Controls.Add(this.lblDemo);

            this.txtContrasena.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtContrasena_KeyDown);
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            this.AcceptButton = this.btnIngresar;

            this.ResumeLayout(false);
        }
    }
}
