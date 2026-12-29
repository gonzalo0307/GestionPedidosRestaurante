namespace Datos
{
    public partial class Mesa
    {
        public int IdMesa { get; set; }
        public int Numero { get; set; }
        public short Capacidad { get; set; }
        public string Estado { get; set; }
        public string CreatedBy { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public string ModifiedBy { get; set; }
        public System.DateTime? ModifiedAt { get; set; }
    }
}
