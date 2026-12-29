using System.ComponentModel;

namespace Datos.DTOs
{
    public class ProductoMasSolicitadoDTO
    {
        public int Puesto { get; set; }

        public string Producto { get; set; }

        [DisplayName("Unidades vendidas")]
        public int UnidadesVendidas { get; set; }

        [DisplayName("Importe S/")]
        public decimal Importe { get; set; }
    }
}
