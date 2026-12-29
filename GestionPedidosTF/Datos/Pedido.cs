using System;

namespace Datos
{
    public partial class Pedido
    {
        public int IdPedido { get; set; }
        public int IdMesa { get; set; }
        public string DniCliente { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public string EstadoPedido { get; set; }
        public string EstadoPago { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TasaImpuesto { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
