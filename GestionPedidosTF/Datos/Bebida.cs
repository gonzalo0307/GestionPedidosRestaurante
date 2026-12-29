namespace Datos
{
    public partial class Bebida
    {
        public int IdProducto { get; set; }
        public string TipoBebida { get; set; }
        public string Presentacion { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public System.DateTime? ModifiedAt { get; set; }
    }
}
