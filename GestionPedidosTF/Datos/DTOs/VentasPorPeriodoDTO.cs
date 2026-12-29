using System.ComponentModel;

namespace Datos.DTOs
{
    public class VentasPorPeriodoDTO
    {
        [DisplayName("Fecha de entrega")]
        public string FechaEntrega { get; set; }

        public int Pedidos { get; set; }

        [DisplayName("Subtotal S/")]
        public decimal Subtotal { get; set; }

        [DisplayName("Descuento S/")]
        public decimal Descuento { get; set; }

        [DisplayName("Impuesto S/")]
        public decimal Impuesto { get; set; }

        [DisplayName("Total S/")]
        public decimal Total { get; set; }
    }
}
