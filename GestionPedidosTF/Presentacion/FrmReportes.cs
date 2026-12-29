using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Datos.DTOs;
using Negocio;

namespace Presentacion
{
    public partial class FrmReportes : Form
    {
        private readonly ReporteService svc = new ReporteService();
        private IList datos;
        private readonly Size tamanoBase;
        private readonly int alturaTablaBase;

        public FrmReportes()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(grid, "FrmReportes");
            tipo.DrawItem += AspectoPantallas.DibujarOpcion;
            marcoTxtIndicador1.Paint += AspectoPantallas.DibujarBorde;
            marcoTxtIndicador2.Paint += AspectoPantallas.DibujarBorde;
            marcoTxtIndicador3.Paint += AspectoPantallas.DibujarBorde;
            grafico.Paint += AspectoPantallas.DibujarBorde;
            tamanoBase = ClientSize;
            alturaTablaBase = grid.Height;

            desde.Value = DateTime.Today.AddMonths(-1);
            hasta.Value = DateTime.Today;

            tipo.SelectedIndex = 0;
        }

        private void tipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lblIndicador1 == null || tamanoBase.IsEmpty)
                return;

            lblIndicador1.Visible = true;
            marcoTxtIndicador1.Visible = true;
            lblIndicador2.Visible = true;
            marcoTxtIndicador2.Visible = true;
            lblIndicador3.Visible = true;
            marcoTxtIndicador3.Visible = true;

            grafico.Visible = tipo.SelectedItem != null
                && (string)tipo.SelectedItem == "Ventas por tipo de producto";

            string reporte = tipo.SelectedItem == null ? "" : (string)tipo.SelectedItem;

            if (reporte == "Ventas por periodo")
            {
                lblSubtitulo.Text = "Pedidos entregados agrupados por fecha de entrega";
                lblIndicador1.Text = "Pedidos entregados";
                lblIndicador2.Text = "Total vendido";
                lblIndicador3.Text = "Ticket promedio";
                grid.Width = lblDetalleReporte.Width;
            }
            else if (reporte == "Productos mas solicitados")
            {
                lblSubtitulo.Text = "Unidades de pedidos entregados e importes antes del descuento";
                lblIndicador1.Text = "Productos en el ranking";
                lblIndicador2.Text = "Unidades vendidas";
                lblIndicador3.Text = "Importe antes de descuento";
                grid.Width = lblDetalleReporte.Width;
            }
            else if (reporte == "Pedidos por estado")
            {
                lblSubtitulo.Text = "Estado actual de los pedidos del periodo, segun su fecha de registro";
                lblIndicador1.Text = "Total de pedidos";
                lblIndicador2.Visible = false;
                marcoTxtIndicador2.Visible = false;
                lblIndicador3.Visible = false;
                marcoTxtIndicador3.Visible = false;
                grid.Width = lblDetalleReporte.Width;
            }
            else
            {
                lblSubtitulo.Text = "Pedidos entregados · Importe despues del descuento y antes del impuesto";
                lblIndicador1.Text = "Unidades vendidas";
                lblIndicador2.Text = "Importe por tipo acumulado";
                lblIndicador3.Visible = false;
                marcoTxtIndicador3.Visible = false;
                grid.Width = grafico.Left - grid.Left - ScaleVista(13);
            }

            int diferenciaAltura = 0;
            if (reporte == "Productos mas solicitados")
                diferenciaAltura = 18;
            else if (reporte == "Pedidos por estado")
                diferenciaAltura = 3;
            else if (reporte == "Ventas por tipo de producto")
                diferenciaAltura = 20;

            ClientSize = new Size(tamanoBase.Width, tamanoBase.Height + ScaleVista(diferenciaAltura));
            grid.Height = alturaTablaBase;
            if (reporte == "Productos mas solicitados")
                grid.Height += ScaleVista(8);
            else if (reporte == "Pedidos por estado")
                grid.Height -= ScaleVista(14);
            else if (reporte == "Ventas por tipo de producto")
                grid.Height += ScaleVista(3);
            grafico.Height = grid.Height;

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.MultiSelect = false;
            grid.BackgroundColor = Color.White;

            if (datos != null)
            {
                datos = null;
                grid.DataSource = null;
                txtIndicador1.Clear();
                txtIndicador2.Clear();
                txtIndicador3.Clear();
                grafico.Invalidate();
                btnConsultar.PerformClick();
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(() =>
            {
                switch ((string)tipo.SelectedItem)
                {
                    case "Ventas por periodo":
                        datos = svc.VentasPorPeriodo(desde.Value, hasta.Value);
                        break;
                    case "Productos mas solicitados":
                        datos = svc.ProductosMasSolicitados(desde.Value, hasta.Value);
                        break;
                    case "Pedidos por estado":
                        datos = svc.PedidosPorEstado(desde.Value, hasta.Value);
                        break;
                    case "Ventas por tipo de producto":
                        datos = svc.VentasPorTipoProducto(desde.Value, hasta.Value);
                        break;
                    default:
                        MessageBox.Show("Seleccione un tipo de reporte valido.", "Reportes",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                MostrarDatos();
            });
        }

        private int ScaleVista(int valor)
        {
            return (int)Math.Round(valor * tamanoBase.Width / 590.0);
        }

        private void MostrarDatos()
        {
            grid.DataSource = datos;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;

            foreach (DataGridViewColumn columna in grid.Columns)
            {
                if (columna.ValueType == typeof(decimal))
                    columna.DefaultCellStyle.Format = "N2";
            }

            txtIndicador1.Text = "0";
            txtIndicador2.Text = "S/ 0.00";
            txtIndicador3.Text = "S/ 0.00";

            if (datos is List<VentasPorPeriodoDTO> ventas && ventas.Count > 0)
            {
                VentasPorPeriodoDTO total = ventas[ventas.Count - 1];
                decimal ticketPromedio = total.Pedidos == 0 ? 0m : total.Total / total.Pedidos;

                txtIndicador1.Text = total.Pedidos.ToString();
                txtIndicador2.Text = "S/ " + total.Total.ToString("0.00");
                txtIndicador3.Text = "S/ " + ticketPromedio.ToString("0.00");
            }
            else if (datos is List<ProductoMasSolicitadoDTO> ranking)
            {
                txtIndicador1.Text = ranking.Count.ToString();
                txtIndicador2.Text = ranking.Sum(fila => fila.UnidadesVendidas).ToString();
                txtIndicador3.Text = "S/ " + ranking.Sum(fila => fila.Importe).ToString("0.00");
            }
            else if (datos is List<PedidosPorEstadoDTO> estados && estados.Count > 0)
            {
                txtIndicador1.Text = estados[estados.Count - 1].Cantidad.ToString();
            }
            else if (datos is List<VentasPorTipoProductoDTO> tipos && tipos.Count > 0)
            {
                VentasPorTipoProductoDTO total = tipos[tipos.Count - 1];
                txtIndicador1.Text = total.Unidades.ToString();
                txtIndicador2.Text = "S/ " + total.ImporteNeto.ToString("0.00");
            }

            grid.ClearSelection();
            grafico.Invalidate();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
                return;

            btnConsultar.PerformClick();
        }

        private void grafico_Paint(object sender, PaintEventArgs e)
        {
            var tipos = datos as List<VentasPorTipoProductoDTO>;
            if (tipos == null || tipos.Count < 2)
                return;

            Graphics lienzo = e.Graphics;

            decimal plato = tipos[0].ImporteNeto;
            decimal bebida = tipos[1].ImporteNeto;
            decimal maximo = Math.Max(plato, bebida);
            decimal paso = 1m;
            if (maximo > 0m)
            {
                decimal orden = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)maximo / 3)));
                decimal aproximado = maximo / (3m * orden);
                paso = (aproximado >= 8m ? 10m : aproximado >= 3.5m ? 5m : aproximado >= 1.5m ? 2m : 1m) * orden;
            }

            decimal limite = Math.Max(paso, maximo * 1.15m);
            int izquierda = ScaleVista(38);
            int derecha = grafico.ClientSize.Width - ScaleVista(17);
            int superior = ScaleVista(32);
            int inferior = grafico.ClientSize.Height - ScaleVista(25);
            int altura = inferior - superior;
            int ancho = ScaleVista(46);
            int centroPlato = izquierda + (derecha - izquierda) / 4;
            int centroBebida = izquierda + (derecha - izquierda) * 3 / 4;
            var texto = Color.FromArgb(23, 49, 69);

            using (var fuenteTitulo = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (var fuente = new Font("Segoe UI", 9F))
            using (var fuenteValor = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var guia = new Pen(Color.FromArgb(204, 219, 231)))
            using (var barraPlato = new SolidBrush(Color.FromArgb(38, 87, 116)))
            using (var barraBebida = new SolidBrush(Color.FromArgb(132, 174, 196)))
            {
                TextRenderer.DrawText(lienzo, "Importe neto (S/)", fuenteTitulo,
                    new Point(ScaleVista(10), ScaleVista(7)), texto, TextFormatFlags.NoPadding);

                for (decimal marca = 0m; marca <= limite; marca += paso)
                {
                    int y = inferior - (int)Math.Round(marca / limite * altura);
                    lienzo.DrawLine(guia, izquierda, y, derecha, y);
                    TextRenderer.DrawText(lienzo, marca.ToString("0.##"), fuente,
                        new Rectangle(0, y - ScaleVista(5), izquierda - ScaleVista(5), ScaleVista(12)),
                        texto, TextFormatFlags.Right | TextFormatFlags.NoPadding);
                }

                DibujarBarra(lienzo, plato, limite, altura, centroPlato, inferior, ancho,
                    "Plato", barraPlato, fuente, fuenteValor, texto);
                DibujarBarra(lienzo, bebida, limite, altura, centroBebida, inferior, ancho,
                    "Bebida", barraBebida, fuente, fuenteValor, texto);
            }
        }

        private void DibujarBarra(Graphics lienzo, decimal importe, decimal limite, int altura,
            int centro, int baseY, int ancho, string nombre, Brush color, Font fuente,
            Font fuenteValor, Color texto)
        {
            int alto = (int)Math.Round(importe / limite * altura);
            int x = centro - ancho / 2;
            int y = baseY - alto;
            lienzo.FillRectangle(color, x, y, ancho, alto);
            var opciones = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(lienzo, importe.ToString("0.00"), fuenteValor,
                new Rectangle(x, y - ScaleVista(12), ancho, ScaleVista(11)), texto, opciones);
            TextRenderer.DrawText(lienzo, nombre, fuente,
                new Rectangle(x, baseY + ScaleVista(5), ancho, ScaleVista(12)), texto, opciones);
        }
    }
}
