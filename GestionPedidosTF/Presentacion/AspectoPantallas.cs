using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion
{
    internal static class AspectoPantallas
    {
        private static readonly Dictionary<string, int[]> Anchos = new Dictionary<string, int[]>
        {
            { "FrmClientes", new[] { 96, 176, 111, 164 } },
            { "FrmProductos", new[] { 62, 115, 102, 63, 54, 74, 87 } },
            { "FrmMesas", new[] { 89, 118, 140, 213 } },
            { "FrmPedidosProductos", new[] { 44, 124, 48, 54 } },
            { "FrmPedidosOrden", new[] { 36, 90, 42, 49, 63 } },
            { "FrmSeguimiento", new[] { 67, 43, 127, 86, 97, 76, 63 } },
            { "FrmHistorialCobros", new[] { 62, 108, 63, 78, 62, 80, 106 } },
            { "FrmCobros", new[] { 73, 47, 117, 126, 100, 97 } },
            { "Ventas", new[] { 90, 77, 104, 99, 89, 108 } },
            { "Ranking", new[] { 59, 214, 136, 155 } },
            { "Estados", new[] { 232, 160, 172 } },
            { "Tipos", new[] { 79, 76, 134 } },
        };

        public static void ConfigurarTabla(DataGridView tabla, string vista)
        {
            tabla.Paint += DibujarTabla;
            tabla.DataBindingComplete += (sender, args) =>
            {
                int[] anchos;
                string clave = vista;

                if (vista == "FrmReportes")
                {
                    if (tabla.Columns.Contains("FechaEntrega"))
                        clave = "Ventas";
                    else if (tabla.Columns.Contains("Puesto"))
                        clave = "Ranking";
                    else if (tabla.Columns.Contains("Porcentaje"))
                        clave = "Estados";
                    else
                        clave = "Tipos";
                }

                if (!Anchos.TryGetValue(clave, out anchos))
                    return;

                foreach (DataGridViewColumn columna in tabla.Columns)
                {
                    if (columna.Name == "CreatedBy" || columna.Name == "CreatedAt"
                        || columna.Name == "ModifiedBy" || columna.Name == "ModifiedAt"
                        || columna.Name == "Registro")
                    {
                        columna.Visible = false;
                        continue;
                    }

                    columna.SortMode = DataGridViewColumnSortMode.NotSortable;

                    if (columna.Name == "IdPedido" || columna.Name == "IdProducto" || columna.Name == "Mesa")
                        columna.DefaultCellStyle.Format = columna.Name == "IdPedido" ? "0000" : "00";

                    columna.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
                    if (columna.ValueType == typeof(decimal) || columna.Name == "Precio")
                        columna.DefaultCellStyle.Format = "0.00";
                }

                var visibles = tabla.Columns.Cast<DataGridViewColumn>()
                    .Where(columna => columna.Visible).OrderBy(columna => columna.DisplayIndex).ToList();
                if (visibles.Count != anchos.Length)
                    return;

                int disponible = tabla.ClientSize.Width - 1;
                if (tabla.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + tabla.ColumnHeadersHeight
                    > tabla.ClientSize.Height)
                    disponible -= SystemInformation.VerticalScrollBarWidth;

                int acumulado = 0;
                int izquierda = 0;
                int suma = anchos.Sum();
                for (int i = 0; i < visibles.Count; i++)
                {
                    acumulado += anchos[i];
                    int derecha = disponible * acumulado / suma;
                    visibles[i].Width = Math.Max(visibles[i].MinimumWidth, derecha - izquierda);
                    izquierda = derecha;
                }
            };

            tabla.CellFormatting += (sender, args) =>
            {
                if (args.RowIndex < 0 || args.ColumnIndex < 0)
                    return;

                string columna = tabla.Columns[args.ColumnIndex].Name;
                if (vista == "FrmSeguimiento" && columna == "Fecha" && args.Value is DateTime fecha)
                {
                    tabla.Rows[args.RowIndex].Cells[args.ColumnIndex].ToolTipText =
                        fecha.ToString("dd/MM/yyyy HH:mm");
                }
                else if (columna == "Telefono" && string.IsNullOrWhiteSpace(Convert.ToString(args.Value)))
                {
                    args.Value = "—";
                    args.FormattingApplied = true;
                }
            };
        }

        public static void DibujarOpcion(object sender, DrawItemEventArgs e)
        {
            var lista = (ComboBox)sender;
            if (e.Index < 0)
                return;
            bool resaltado = lista.DroppedDown && (e.State & DrawItemState.Selected) != 0;
            Color fondo = resaltado ? Color.FromArgb(222, 237, 249) : lista.BackColor;
            using (var pincel = new SolidBrush(fondo))
                e.Graphics.FillRectangle(pincel, e.Bounds);
            var caja = new Rectangle(e.Bounds.X + 3, e.Bounds.Y, e.Bounds.Width - 4, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, lista.GetItemText(lista.Items[e.Index]), lista.Font,
                caja, lista.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }

        public static void DibujarBorde(object sender, PaintEventArgs e)
        {
            var control = (Control)sender;
            if (control.Width == 0 || control.Height == 0)
                return;
            using (var lapiz = new Pen(Color.FromArgb(204, 219, 231)))
                e.Graphics.DrawRectangle(lapiz, 0, 0, control.Width - 1, control.Height - 1);
        }

        private static void DibujarTabla(object sender, PaintEventArgs e)
        {
            var tabla = (DataGridView)sender;
            using (var lapiz = new Pen(tabla.GridColor))
            {
                int alto = tabla.ClientSize.Height - 1;
                int ancho = tabla.ClientSize.Width - 1;
                if (alto <= 0 || ancho <= 0)
                    return;
                e.Graphics.DrawRectangle(lapiz, 0, 0, ancho, alto);

                if (tabla.Rows.Count == 0)
                    return;
                int fondo = tabla.GetRowDisplayRectangle(tabla.Rows.Count - 1, true).Bottom;
                if (fondo <= tabla.ColumnHeadersHeight || fondo >= alto)
                    return;
                foreach (DataGridViewColumn columna in tabla.Columns)
                {
                    if (!columna.Visible)
                        continue;
                    int x = tabla.GetColumnDisplayRectangle(columna.Index, true).Right - 1;
                    if (x > 0 && x < ancho)
                        e.Graphics.DrawLine(lapiz, x, fondo, x, alto);
                }
            }
        }

        public static void ConfigurarBotonMenu(Button boton, string descripcion)
        {
            boton.AccessibleDescription = descripcion;
            boton.Paint += (sender, e) => DibujarBotonMenu(boton, descripcion, e);
        }

        private static void DibujarBotonMenu(Button boton, string descripcion, PaintEventArgs e)
        {
            if (boton.Width < 10 || boton.Height < 10)
                return;
            e.Graphics.Clear(boton.Parent == null ? boton.BackColor : boton.Parent.BackColor);
            float escala = boton.Width / 133f;
            int margen = (int)Math.Round(10 * escala);
            var colorTexto = Color.FromArgb(23, 49, 69);
            var fondo = Color.FromArgb(253, 254, 255);
            var borde = Color.FromArgb(204, 219, 231);
            var franja = Color.FromArgb(23, 59, 81);
            if (boton.ClientRectangle.Contains(boton.PointToClient(Control.MousePosition)))
                fondo = Color.FromArgb(247, 251, 255);

            using (var pincel = new SolidBrush(fondo))
            using (var lapiz = new Pen(borde))
            using (var detalle = new Font(boton.Font.FontFamily, boton.Font.Size * 0.63f))
            using (var marca = new SolidBrush(franja))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int radio = Math.Max(2, (int)(3 * escala));
                using (var contorno = new GraphicsPath())
                {
                    int d = 2 * radio;
                    contorno.AddArc(0, 0, d, d, 180, 90);
                    contorno.AddArc(boton.Width - d - 1, 0, d, d, 270, 90);
                    contorno.AddArc(boton.Width - d - 1, boton.Height - d - 1, d, d, 0, 90);
                    contorno.AddArc(0, boton.Height - d - 1, d, d, 90, 90);
                    contorno.CloseFigure();
                    e.Graphics.FillPath(pincel, contorno);
                    e.Graphics.DrawPath(lapiz, contorno);
                }
                e.Graphics.FillRectangle(marca, 1, (int)(4 * escala), (int)(3 * escala),
                    boton.Height - (int)(9 * escala));

                TextFormatFlags opciones = TextFormatFlags.Left | TextFormatFlags.NoPadding
                    | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
                TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font,
                    new Rectangle(margen, (int)(10 * escala), boton.Width - margen - 4, (int)(18 * escala)),
                    colorTexto, opciones);
                TextRenderer.DrawText(e.Graphics, descripcion, detalle,
                    new Rectangle(margen, (int)(32 * escala), boton.Width - margen - 4, (int)(18 * escala)),
                    colorTexto, opciones);
            }

            if (boton.Focused)
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(boton.ClientRectangle, -6, -5));
        }
    }
}
