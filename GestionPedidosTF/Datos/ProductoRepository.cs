using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Datos
{
    public class ProductoRepository
    {
        public List<Producto> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Producto
                    .AsNoTracking()
                    .ToList();
            }
        }

        public Producto BuscarPorId(int id)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Producto.Find(id);
            }
        }

        public (bool, string) Registrar(Producto item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.Producto.Add(item);
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Actualizar(Producto item)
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
