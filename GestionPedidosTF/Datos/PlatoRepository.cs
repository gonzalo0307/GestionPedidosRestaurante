using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Datos
{
    public class PlatoRepository
    {
        public List<Plato> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Plato
                    .AsNoTracking()
                    .ToList();
            }
        }

        public Plato BuscarPorId(int id)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Plato.Find(id);
            }
        }

        public (bool, string) Registrar(Plato item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.Plato.Add(item);
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Actualizar(Plato item)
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
