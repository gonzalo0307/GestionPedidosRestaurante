using System.ComponentModel;

namespace Datos.DTOs
{
    public class PedidosPorEstadoDTO
    {
        [DisplayName("Estado del pedido")]
        public string EstadoPedido { get; set; }

        public int Cantidad { get; set; }

        public string Porcentaje { get; set; }
    }
}
