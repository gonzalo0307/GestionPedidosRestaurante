using System;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Core.EntityClient;
using System.Data.Entity.Infrastructure;

namespace Datos
{
    public class PedidosDBEntities : DbContext
    {
        public PedidosDBEntities() : base(CrearConexion(), true)
        {
        }

        public virtual DbSet<Cliente> Cliente { get; set; }
        public virtual DbSet<Mesa> Mesa { get; set; }
        public virtual DbSet<Producto> Producto { get; set; }
        public virtual DbSet<Plato> Plato { get; set; }
        public virtual DbSet<Bebida> Bebida { get; set; }
        public virtual DbSet<Pedido> Pedido { get; set; }
        public virtual DbSet<DetallePedido> DetallePedido { get; set; }
        public virtual DbSet<Cobro> Cobro { get; set; }

        private static EntityConnection CrearConexion()
        {
            var configuracion = ConfigurationManager.ConnectionStrings["PedidosDBEntities"];
            if (configuracion == null)
                throw new ConfigurationErrorsException("Falta la conexion PedidosDBEntities en App.config.");

            var conexion = new EntityConnectionStringBuilder(configuracion.ConnectionString);
            string alternativa = Environment.GetEnvironmentVariable("GESTION_PEDIDOS_CONNECTION");
            if (!string.IsNullOrWhiteSpace(alternativa))
                conexion.ProviderConnectionString = alternativa;

            return new EntityConnection(conexion.ConnectionString);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }
    }
}
