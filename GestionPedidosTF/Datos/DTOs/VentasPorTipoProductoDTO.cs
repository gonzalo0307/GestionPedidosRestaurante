using System.ComponentModel;

namespace Datos.DTOs
{
    public class VentasPorTipoProductoDTO
    {
        public string Tipo { get; set; }

        public int Unidades { get; set; }

        [DisplayName("Importe neto S/")]
        public decimal ImporteNeto { get; set; }
    }
}
