using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public partial class FrmProductos : Form
    {
        private readonly ProductoService svc = new ProductoService();
        private readonly string operador;
        private Producto actual;
        private bool verInactivos;

        private sealed class ProductoFila
        {
            public int IdProducto { get; set; }
            public string Nombre { get; set; }
            public string Categoria { get; set; }
            public string Tipo { get; set; }
            public decimal Precio { get; set; }
            public string Disponible { get; set; }
            public string Activo { get; set; }

            [Browsable(false)]
            public Producto Registro { get; set; }
        }

        public FrmProductos()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(grid, "FrmProductos");
            tipo.DrawItem += AspectoPantallas.DibujarOpcion;
            d1.DrawItem += AspectoPantallas.DibujarOpcion;
            marcoNombre.Paint += AspectoPantallas.DibujarBorde;
            marcoCategoria.Paint += AspectoPantallas.DibujarBorde;
            marcoPrecio.Paint += AspectoPantallas.DibujarBorde;
            marcoD2.Paint += AspectoPantallas.DibujarBorde;
            marcoFiltro.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblCreadoEl.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoPor.Paint += AspectoPantallas.DibujarBorde;
            lblModificadoEl.Paint += AspectoPantallas.DibujarBorde;
        }

        public FrmProductos(string nombreOperador)
            : this()
        {
            operador = nombreOperador;

            tipo.SelectedIndex = 0;
            Cargar();
        }

        private void Cargar()
        {
            bool? estadoActivo = verInactivos ? false : true;
            MostrarCatalogo(svc.Listar(filtro.Text, estadoActivo));

            btnVerInactivos.Text = verInactivos ? "Ver activos" : "Ver inactivos";
            btnNuevo.Enabled = !verInactivos;
            btnGuardar.Enabled = !verInactivos && actual == null;
            btnModificar.Enabled = actual != null;
            btnBaja.Enabled = actual != null && actual.Activo;
        }

        private void MostrarCatalogo(List<Producto> productos)
        {
            grid.DataSource = productos.Select(producto => new ProductoFila
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                Categoria = producto.Categoria,
                Tipo = producto.TipoProducto == "P" ? "Plato" : "Bebida",
                Precio = producto.Precio,
                Disponible = producto.Disponible ? "Si" : "No",
                Activo = producto.Activo ? "Si" : "No",
                Registro = producto
            }).ToList();

            grid.Columns["Categoria"].HeaderText = "Categoria";
            grid.Columns["Precio"].HeaderText = "Precio S/";
        }

        private void Limpiar()
        {
            actual = null;
            nombre.Clear();
            categoria.Clear();
            precio.Clear();
            d1.Text = "";
            d2.Clear();
            tipo.Enabled = true;
            tipo.SelectedIndex = 0;
            disponible.Checked = true;
            lblActivo.Text = "Activo: Si · Solo lectura";

            lblCreadoPor.Text = "—";
            lblCreadoEl.Text = "—";
            lblModificadoPor.Text = "—";
            lblModificadoEl.Text = "—";

            btnNuevo.Enabled = !verInactivos;
            btnGuardar.Enabled = !verInactivos;
            btnModificar.Enabled = false;
            btnBaja.Enabled = false;
            nombre.Focus();
        }

        private void tipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tipo.SelectedIndex == 0)
            {
                lblDetalle1.Text = "Tipo de plato";
                lblDetalle2.Text = "Preparacion (min)";
                d1.Items.Clear();
                d1.Items.AddRange(new object[] { "Criollo", "Marino", "Entrada", "Postre" });
            }
            else if (tipo.SelectedIndex == 1)
            {
                lblDetalle1.Text = "Tipo de bebida";
                lblDetalle2.Text = "Presentacion";
                d1.Items.Clear();
                d1.Items.AddRange(new object[] { "Gaseosa", "Agua", "Jugo", "Refresco" });
            }

            if (actual == null)
                lblActivo.Text = "Activo: Si · Solo lectura";
            else
                lblActivo.Text = "Activo: " + (actual.Activo ? "Si" : "No") + " · Solo lectura";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(Cargar);
        }

        private void filtro_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            }
        }

        private void btnVerInactivos_Click(object sender, EventArgs e)
        {
            verInactivos = !verInactivos;
            Limpiar();
            FrmPrincipal.Run(Cargar);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual != null)
                {
                    MessageBox.Show(
                        "Pulse Nuevo para registrar otro producto o Modificar para actualizar el seleccionado.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                decimal valorPrecio;

                if (!decimal.TryParse(precio.Text, out valorPrecio))
                {
                    MessageBox.Show(
                        "Ingrese un precio valido.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Producto producto = new Producto
                {
                    Nombre = nombre.Text.Trim(),
                    Categoria = categoria.Text.Trim(),
                    TipoProducto = tipo.SelectedIndex == 0 ? "P" : "B",
                    Precio = valorPrecio,
                    Disponible = disponible.Checked,
                };

                (bool resultado, string mensaje) = svc.Guardar(
                    producto,
                    d1.Text.Trim(),
                    d2.Text.Trim(),
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Cargar();
                Limpiar();

                MessageBox.Show(
                    "Producto registrado correctamente.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual == null)
                {
                    MessageBox.Show(
                        "Seleccione el producto que desea modificar.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                decimal valorPrecio;

                if (!decimal.TryParse(precio.Text, out valorPrecio))
                {
                    MessageBox.Show(
                        "Ingrese un precio valido.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Producto producto = new Producto
                {
                    IdProducto = actual.IdProducto,
                    Nombre = nombre.Text.Trim(),
                    Categoria = categoria.Text.Trim(),
                    TipoProducto = actual.TipoProducto,
                    Precio = valorPrecio,
                    Disponible = disponible.Checked,
                };

                (bool resultado, string mensaje) = svc.Guardar(
                    producto,
                    d1.Text.Trim(),
                    d2.Text.Trim(),
                    operador
                );

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Cargar();
                Limpiar();

                MessageBox.Show(
                    "Producto actualizado correctamente.",
                    "Gestion de pedidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                if (actual == null)
                {
                    MessageBox.Show(
                        "Seleccione un producto.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (!actual.Activo)
                {
                    MessageBox.Show(
                        "El producto seleccionado ya esta inactivo.",
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                if (!FrmPrincipal.Confirmar("¿Desea desactivar este producto? Se conservara su historial."))
                    return;

                (bool resultado, string mensaje) = svc.DarDeBaja(actual.IdProducto, operador);

                if (!resultado)
                {
                    MessageBox.Show(
                        mensaje,
                        "Gestion de pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                Cargar();
                Limpiar();
            });
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var fila = grid.Rows[e.RowIndex].DataBoundItem as ProductoFila;
            if (fila == null)
                return;
            actual = fila.Registro;
            nombre.Text = actual.Nombre;
            categoria.Text = actual.Categoria;
            precio.Text = actual.Precio.ToString("0.00");
            tipo.SelectedIndex = actual.TipoProducto == "P" ? 0 : 1;
            tipo.Enabled = false;
            disponible.Checked = actual.Disponible;
            lblActivo.Text = "Activo: " + (actual.Activo ? "Si" : "No") + " · Solo lectura";

            if (actual.TipoProducto == "P")
            {
                var plato = svc.BuscarPlato(actual.IdProducto);
                d1.Text = plato == null ? "" : plato.TipoPlato;
                d2.Text = plato == null ? "" : plato.PreparacionMin.ToString();
            }
            else
            {
                var bebida = svc.BuscarBebida(actual.IdProducto);
                d1.Text = bebida == null ? "" : bebida.TipoBebida;
                d2.Text = bebida == null ? "" : bebida.Presentacion;
            }

            FrmPrincipal.Audit(
                lblCreadoPor,
                lblCreadoEl,
                lblModificadoPor,
                lblModificadoEl,
                actual.CreatedBy,
                actual.CreatedAt,
                actual.ModifiedBy,
                actual.ModifiedAt
            );

            btnNuevo.Enabled = !verInactivos;
            btnGuardar.Enabled = false;
            btnModificar.Enabled = true;
            btnBaja.Enabled = actual.Activo;
        }
    }
}
