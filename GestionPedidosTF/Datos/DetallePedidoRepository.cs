using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Datos
{
    public class DetallePedidoRepository
    {
        public List<DetallePedido> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.DetallePedido
                    .AsNoTracking()
                    .ToList();
            }
        }

        public List<DetallePedido> ListarPorPedido(int idPedido)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.DetallePedido.AsNoTracking()
                    .Where(x => x.IdPedido == idPedido)
                    .OrderBy(x => x.IdDetalle)
                    .ToList();
            }
        }

        public DetallePedido BuscarPorId(int id)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.DetallePedido.Find(id);
            }
        }

        public (bool, string) Registrar(DetallePedido item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.DetallePedido.Add(item);
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Actualizar(DetallePedido item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
