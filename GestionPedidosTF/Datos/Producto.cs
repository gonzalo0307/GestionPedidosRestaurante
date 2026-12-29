namespace Datos
{
    public partial class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public string TipoProducto { get; set; }
        public decimal Precio { get; set; }
        public bool Disponible { get; set; }
        public bool Activo { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public System.DateTime? ModifiedAt { get; set; }
    }
}
