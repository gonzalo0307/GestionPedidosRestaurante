using System;

namespace Datos
{
    public partial class Cobro
    {
        public int IdCobro { get; set; }
        public int IdPedido { get; set; }
        public string MetodoPago { get; set; }
        public decimal MontoRecibido { get; set; }
        public decimal Cambio { get; set; }
        public DateTime FechaPago { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }
}
