using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Datos
{
    public class BebidaRepository
    {
        public List<Bebida> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Bebida
                    .AsNoTracking()
                    .ToList();
            }
        }

        public Bebida BuscarPorId(int id)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Bebida.Find(id);
            }
        }

        public (bool, string) Registrar(Bebida item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.Bebida.Add(item);
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Actualizar(Bebida item)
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
