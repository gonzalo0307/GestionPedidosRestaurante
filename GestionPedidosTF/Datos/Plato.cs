namespace Datos
{
    public partial class Plato
    {
        public int IdProducto { get; set; }
        public string TipoPlato { get; set; }
        public short PreparacionMin { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public System.DateTime? ModifiedAt { get; set; }
    }
}
