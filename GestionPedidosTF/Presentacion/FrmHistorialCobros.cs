using System;
using System.Linq;
using System.Windows.Forms;
using Negocio;

namespace Presentacion
{
    public partial class FrmHistorialCobros : Form
    {
        private readonly CobroService cobros = new CobroService();
        public FrmHistorialCobros()
        {
            InitializeComponent();
            AspectoPantallas.ConfigurarTabla(tabla, "FrmHistorialCobros");
            marcoPedido.Paint += AspectoPantallas.DibujarBorde;
            desde.Value = DateTime.Today.AddDays(-7);
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            FrmPrincipal.Run(Consultar);
        }

        private void Consultar()
        {
            int? idPedido = null;
            if (!string.IsNullOrWhiteSpace(pedido.Text))
            {
                if (!int.TryParse(pedido.Text, out int id) || id <= 0)
                    throw new ArgumentException("Ingrese un numero de pedido positivo.");

                idPedido = id;
            }

            tabla.DataSource = cobros.Historial(desde.Value, hasta.Value, idPedido)
                .Select(x => new
                {
                    Pedido = x.IdPedido, Fecha = x.FechaPago.ToString("dd/MM/yyyy HH:mm"),
                    Metodo = x.MetodoPago, Recibido = x.MontoRecibido,
                    Cambio = x.Cambio, Cobrado = x.MontoRecibido - x.Cambio,
                    Operador = x.CreatedBy
                }).ToList();
            tabla.Columns["Fecha"].HeaderText = "Fecha de pago";
            tabla.Columns["Recibido"].HeaderText = "Recibido S/";
            tabla.Columns["Cambio"].HeaderText = "Cambio S/";
            tabla.Columns["Metodo"].HeaderText = "Metodo";
            tabla.Columns["Cobrado"].HeaderText = "Cobrado S/";
            foreach (string importe in new[] { "Recibido", "Cambio", "Cobrado" })
                tabla.Columns[importe].DefaultCellStyle.Format = "N2";
        }
    }
}

