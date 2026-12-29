namespace Datos.DTOs
{
    public class DetallePedidoDTO
    {
        public int IdDetalle { get; set; }
        public int IdProducto { get; set; }
        public short Cantidad { get; set; }
        public bool Activo { get; set; }
    }
}
