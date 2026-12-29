using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Datos.DTOs;

namespace Datos
{
    public class PedidoRepository
    {
        public List<Pedido> Listar()
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Pedido
                    .AsNoTracking()
                    .ToList();
            }
        }

        public Pedido BuscarPorId(int id)
        {
            using (var db = new PedidosDBEntities())
            {
                return db.Pedido.Find(id);
            }
        }

        public (bool, string) Registrar(Pedido item)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                {
                    db.Pedido.Add(item);
                    db.SaveChanges();
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool, string) Actualizar(Pedido item)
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

        public (bool, string) GuardarPedidoConDetalle(
            Pedido pedido, List<DetallePedidoDTO> detalles, string operador, out int idPedido)
        {
            idPedido = 0;

            // Al salir sin Commit, se revierten los cambios de la transaccion.
            try
            {
                using (var db = new PedidosDBEntities())
                using (
                    var tx = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable)
                )
                {
                    var actual = pedido.IdPedido == 0
                        ? null
                        : db.Pedido.Find(pedido.IdPedido);

                    if (pedido.IdPedido > 0 && actual == null)
                        return (false, "El pedido que intenta actualizar no existe.");

                    DateTime ahora = DateTime.Now;

                    if (db.Mesa.Find(pedido.IdMesa) == null)
                        return (false, "Seleccione una mesa valida.");

                    pedido.DniCliente = string.IsNullOrWhiteSpace(pedido.DniCliente)
                        ? null
                        : pedido.DniCliente.Trim();

                    if (pedido.DniCliente != null && db.Cliente.Find(pedido.DniCliente) == null)
                        return (false, "El cliente seleccionado no existe.");

                    if (
                        actual != null
                        && (
                            actual.EstadoPedido == "Entregado"
                            || actual.EstadoPedido == "Cancelado"
                        )
                    )
                    {
                        return (false, "Este pedido ya esta cerrado y no se puede modificar.");
                    }

                    if (
                        actual != null
                        && (
                            actual.IdMesa != pedido.IdMesa
                            || actual.DniCliente != pedido.DniCliente
                        )
                    )
                    {
                        return (false, "No se puede cambiar la mesa ni el cliente de un pedido.");
                    }

                    if (
                        db.Pedido.Any(x =>
                            x.IdMesa == pedido.IdMesa
                            && x.IdPedido != pedido.IdPedido
                            && x.EstadoPago == "Pendiente"
                            && x.EstadoPedido != "Cancelado"
                        )
                    )
                    {
                        return (false, "La mesa tiene otro pedido pendiente de cierre.");
                    }

                    bool cambioDetalle = false;

                    foreach (var detalle in detalles.Where(x => x.Activo))
                    {
                        var producto = db.Producto.Find(detalle.IdProducto);

                        if (producto == null)
                            return (false, "Uno de los productos del pedido ya no existe.");

                        if (detalle.IdDetalle == 0)
                        {
                            if (!producto.Activo || !producto.Disponible)
                                return (false, "Solo se pueden agregar productos activos y disponibles.");

                            if (detalle.Cantidad * producto.Precio > Pedido.ImporteMaximo)
                                return (false, "El importe de un detalle supera el maximo admitido.");

                            cambioDetalle = true;
                        }
                    }

                    // Guardar la cabecera primero para obtener el identificador de los detalles.
                    if (actual == null)
                    {
                        if (pedido.TasaImpuesto < 0m || pedido.TasaImpuesto > 1m)
                            return (false, "La tasa de impuesto no es valida.");

                        actual = new Pedido
                        {
                            IdMesa = pedido.IdMesa,
                            DniCliente = pedido.DniCliente,
                            Fecha = ahora,
                            EstadoPedido = "En preparacion",
                            EstadoPago = "Pendiente",
                            TasaImpuesto = pedido.TasaImpuesto,
                            Descuento = 0m,
                            Subtotal = 0m,
                            Impuesto = 0m,
                            Total = 0m,
                            CreatedBy = operador,
                            CreatedAt = ahora,
                        };

                        db.Pedido.Add(actual);
                        db.SaveChanges();
                    }
                    else
                    {
                        actual.ModifiedBy = operador;
                        actual.ModifiedAt = ahora;
                    }

                    foreach (var detalle in detalles)
                    {
                        if (detalle.IdDetalle == 0)
                        {
                            if (!detalle.Activo)
                                continue;

                            decimal precio = db.Producto.Find(detalle.IdProducto).Precio;
                            db.DetallePedido.Add(new DetallePedido
                            {
                                IdPedido = actual.IdPedido,
                                IdProducto = detalle.IdProducto,
                                Cantidad = detalle.Cantidad,
                                PrecioUnitario = precio,
                                Subtotal = detalle.Cantidad * precio,
                                Activo = true,
                                CreatedBy = operador,
                                CreatedAt = ahora,
                            });
                            continue;
                        }

                        var detalleActual = db.DetallePedido.Find(detalle.IdDetalle);

                        if (
                            detalleActual == null
                            || detalleActual.IdPedido != actual.IdPedido
                            || detalleActual.IdProducto != detalle.IdProducto
                        )
                        {
                            return (false, "Uno de los detalles no pertenece al pedido seleccionado.");
                        }

                        if (!detalleActual.Activo && detalle.Activo)
                            return (false, "Agregue una nueva linea para volver a incluir un producto retirado.");

                        bool cambioEnRegistro =
                            detalleActual.Cantidad != detalle.Cantidad
                            || detalleActual.Activo != detalle.Activo;

                        if (cambioEnRegistro)
                        {
                            detalleActual.Cantidad = detalle.Cantidad;
                            detalleActual.Activo = detalle.Activo;
                            detalleActual.Subtotal = detalle.Cantidad * detalleActual.PrecioUnitario;
                            if (detalleActual.Subtotal > Pedido.ImporteMaximo)
                                return (false, "El importe de un detalle supera el maximo admitido.");

                            detalleActual.ModifiedBy = operador;
                            detalleActual.ModifiedAt = ahora;
                            cambioDetalle = true;
                        }
                    }

                    db.SaveChanges();

                    actual.Descuento = pedido.Descuento;

                    var detallesActuales = db.DetallePedido
                        .Where(x => x.IdPedido == actual.IdPedido)
                        .ToList();

                    var detallesActivos = detallesActuales.Where(x => x.Activo).ToList();
                    if (detallesActivos.Count == 0)
                        return (false, "El pedido debe contener al menos un detalle activo.");

                    if (detallesActivos.GroupBy(x => x.IdProducto).Any(x => x.Count() > 1))
                        return (false, "Solo puede haber una linea activa por producto.");

                    (bool resultado, string mensaje) = actual.CalcularImportes(detallesActivos);

                    if (!resultado)
                        return (false, mensaje);

                    if (actual.EstadoPedido == "Listo" && cambioDetalle)
                        actual.EstadoPedido = "En preparacion";

                    db.SaveChanges();
                    MesaRepository.ActualizarEstado(db, actual.IdMesa, operador);
                    db.SaveChanges();

                    // Confirmar solo cuando cabecera, detalles y mesa quedaron consistentes.
                    tx.Commit();
                    idPedido = actual.IdPedido;
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public static bool PuedeCambiarEstado(string actual, string destino)
        {
            return (actual == "En preparacion" && destino == "Listo")
                || (actual == "Listo" && destino == "Entregado")
                || ((actual == "En preparacion" || actual == "Listo") && destino == "Cancelado");
        }

        public (bool, string) CambiarEstado(int idPedido, string estado, string operador)
        {
            try
            {
                using (var db = new PedidosDBEntities())
                using (
                    var tx = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable)
                )
                {
                    var pedido = db.Pedido.Find(idPedido);

                    if (pedido == null)
                        return (false, "Pedido no encontrado.");

                    if (!PuedeCambiarEstado(pedido.EstadoPedido, estado))
                        return (false, "La transicion de estado solicitada no esta permitida.");

                    DateTime ahora = DateTime.Now;
                    pedido.EstadoPedido = estado;
                    pedido.ModifiedBy = operador;
                    pedido.ModifiedAt = ahora;

                    if (estado == "Entregado")
                    {
                        pedido.FechaEntrega = ahora < pedido.Fecha ? pedido.Fecha : ahora;
                    }
                    else if (estado == "Cancelado")
                    {
                        pedido.EstadoPago = "No aplica";
                    }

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
