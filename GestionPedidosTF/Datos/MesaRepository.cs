using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Datos
{
    public class MesaRepository
    {
        public List<Mesa> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Mesa
                    .AsNoTracking()
                    .ToList();
            }
        }

        public Mesa BuscarPorId(int id)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Mesa.Find(id);
            }
        }

        public (bool, string) Registrar(Mesa item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.Mesa.Add(item);
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Actualizar(Mesa item)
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

        public static string Estado(PedidosDBEntities db, int idMesa)
        {
            bool tienePedidoPendiente = db.Pedido.Any(x =>
                x.IdMesa == idMesa
                && x.EstadoPago == "Pendiente"
                && x.EstadoPedido != "Cancelado"
            );

            return tienePedidoPendiente ? "Ocupada" : "Disponible";
        }

        public static void ActualizarEstado(
            PedidosDBEntities db,
            int idMesa,
            string operador
        )
        {
            var mesa = db.Mesa.Find(idMesa);

            if (mesa == null)
                return;

            string nuevoEstado = Estado(db, idMesa);

            if (mesa.Estado != nuevoEstado)
            {
                mesa.Estado = nuevoEstado;
                mesa.ModifiedBy = operador;
                mesa.ModifiedAt = DateTime.Now;
            }
        }
    }
}
