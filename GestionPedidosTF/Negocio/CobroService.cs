using System;
using System.Linq;
using System.Collections.Generic;
using Datos;

namespace Negocio
{
    public class CobroService
    {
        public List<Cobro> Historial(DateTime desde, DateTime hasta, int? idPedido)
        {
            if (desde.Date > hasta.Date)
                throw new ArgumentException("La fecha inicial debe ser anterior o igual a la final.");

            DateTime inicio = desde.Date;
            DateTime fin = hasta.Date.AddDays(1);
            return new CobroRepository().Listar(inicio, fin, idPedido);
        }

        public (bool, string) Cobrar(
            int idPedido,
            string metodo,
            decimal recibido,
            string operador
        )
        {
            if (string.IsNullOrWhiteSpace(operador))
                return (false, "Debe identificar al operador.");

            try
            {
                using (var db = new PedidosDBEntities())
                using (
                    var tx = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable)
                )
                {
                    var pedido = db.Pedido.Find(idPedido);

                    if (
                        pedido == null
                        || pedido.EstadoPedido != "Entregado"
                        || pedido.EstadoPago != "Pendiente"
                    )
                    {
                        return (false, "Solo se pueden cobrar pedidos entregados y pendientes de pago.");
                    }

                    if (!new[] { "Efectivo", "Yape", "Plin" }.Contains(metodo))
                        return (false, "Seleccione un metodo de pago valido.");

                    DateTime ahora = DateTime.Now;
                    if (pedido.FechaEntrega > ahora)
                        ahora = pedido.FechaEntrega.Value;
                    recibido = Math.Round(recibido, 2, MidpointRounding.AwayFromZero);

                    if (metodo == "Efectivo")
                    {
                        if (recibido > 9999999999.99m)
                            return (false, "El monto recibido supera el maximo admitido.");

                        if (recibido < pedido.Total)
                            return (false, "El monto recibido no cubre el total del pedido.");
                    }
                    else
                    {
                        recibido = pedido.Total;
                    }

                    db.Cobro.Add(new Cobro
                    {
                        IdPedido = pedido.IdPedido,
                        MetodoPago = metodo,
                        MontoRecibido = recibido,
                        Cambio = recibido - pedido.Total,
                        FechaPago = ahora,
                        CreatedBy = operador,
                        CreatedAt = ahora,
                    });

                    pedido.EstadoPago = "Pagado";
                    pedido.ModifiedBy = operador;
                    pedido.ModifiedAt = ahora;

                    db.SaveChanges();
                    MesaRepository.ActualizarEstado(db, pedido.IdMesa, operador);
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
