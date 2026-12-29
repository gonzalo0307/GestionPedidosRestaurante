using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Datos
{
    public class ClienteRepository
    {
        public List<Cliente> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Cliente
                    .AsNoTracking()
                    .ToList();
            }
        }

        public Cliente BuscarPorId(string id)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Cliente.Find(id);
            }
        }

        public (bool, string) Registrar(Cliente item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.Cliente.Add(item);
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Actualizar(Cliente item)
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
