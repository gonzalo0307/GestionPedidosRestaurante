using System.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using Datos;

namespace Negocio
{
    public class MesaService
    {
        public List<Mesa> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Mesa.AsNoTracking().OrderBy(x => x.Numero).ToList();
            }
        }

        public (bool, string) Guardar(Mesa mesa, string operador)
        {
            if (mesa == null || string.IsNullOrWhiteSpace(operador))
                return (false, "No se recibieron los datos necesarios de la mesa.");

            if (mesa.Numero <= 0 || mesa.Capacidad <= 0)
                return (false, "El numero y la capacidad de la mesa deben ser positivos.");

            try
            {
                using (var db = new PedidosDBEntities())
                using (
                    var tx = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable)
                )
                {
                    if (db.Mesa.Any(x => x.Numero == mesa.Numero && x.IdMesa != mesa.IdMesa))
                        return (false, "El numero de mesa ya se encuentra registrado.");

                    var actual = mesa.IdMesa == 0 ? null : db.Mesa.Find(mesa.IdMesa);

                    if (mesa.IdMesa > 0 && actual == null)
                        return (false, "La mesa que intenta modificar no existe.");

                    DateTime ahora = DateTime.Now;

                    if (actual == null)
                    {
                        actual = new Mesa
                        {
                            Numero = mesa.Numero,
                            Capacidad = mesa.Capacidad,
                            Estado = "Disponible",
                            CreatedBy = operador,
                            CreatedAt = ahora,
                        };

                        db.Mesa.Add(actual);
                    }
                    else
                    {
                        actual.Numero = mesa.Numero;
                        actual.Capacidad = mesa.Capacidad;
                        actual.ModifiedBy = operador;
                        actual.ModifiedAt = ahora;
                    }

                    db.SaveChanges();
                    MesaRepository.ActualizarEstado(db, actual.IdMesa, operador);
                    db.SaveChanges();
                    tx.Commit();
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
