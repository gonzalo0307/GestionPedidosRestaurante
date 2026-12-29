using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Datos.DTOs;

namespace Datos
{
    public class ReporteRepository
    {
        private static readonly string[] EstadosPedido =
        {
            "En preparacion",
            "Listo",
            "Entregado",
            "Cancelado"
        };

        public List<VentasPorPeriodoDTO> VentasPorPeriodo(DateTime fechaInicio, DateTime fechaFin)
        {
            using (var db = new PedidosDBEntities())
            {
                var pedidos = PedidosEntregados(db, fechaInicio, fechaFin)
                    .Select(pedido => new
                    {
                        pedido.FechaEntrega,
                        pedido.Subtotal,
                        pedido.Descuento,
                        pedido.Impuesto,
                        pedido.Total
                    })
                    .ToList();

                var filas = pedidos.GroupBy(pedido => pedido.FechaEntrega.Value.Date)
                    .OrderBy(grupo => grupo.Key)
                    .Select(grupo => new VentasPorPeriodoDTO
                    {
                        FechaEntrega = grupo.Key.ToString("dd/MM/yyyy"),
                        Pedidos = grupo.Count(),
                        Subtotal = grupo.Sum(pedido => pedido.Subtotal),
                        Descuento = grupo.Sum(pedido => pedido.Descuento),
                        Impuesto = grupo.Sum(pedido => pedido.Impuesto),
                        Total = grupo.Sum(pedido => pedido.Total)
                    })
                    .ToList();

                filas.Add(new VentasPorPeriodoDTO
                {
                    FechaEntrega = "Total",
                    Pedidos = pedidos.Count,
                    Subtotal = pedidos.Sum(pedido => pedido.Subtotal),
                    Descuento = pedidos.Sum(pedido => pedido.Descuento),
                    Impuesto = pedidos.Sum(pedido => pedido.Impuesto),
                    Total = pedidos.Sum(pedido => pedido.Total)
                });

                return filas;
            }
        }

        public List<ProductoMasSolicitadoDTO> ProductosMasSolicitados(DateTime fechaInicio, DateTime fechaFin)
        {
            using (var db = new PedidosDBEntities())
            {
                var lineas = LineasEntregadas(db, fechaInicio, fechaFin).ToList();

                var filas = lineas
                    .GroupBy(linea => new { linea.IdProducto, linea.NombreProducto })
                    .Select(grupo => new ProductoMasSolicitadoDTO
                    {
                        Producto = grupo.Key.NombreProducto,
                        UnidadesVendidas = grupo.Sum(linea => (int)linea.Cantidad),
                        Importe = grupo.Sum(linea => linea.Subtotal)
                    })
                    .OrderByDescending(fila => fila.UnidadesVendidas)
                    .ThenBy(fila => fila.Producto)
                    .ToList();

                for (int i = 0; i < filas.Count; i++)
                    filas[i].Puesto = i + 1;

                return filas;
            }
        }

        public List<PedidosPorEstadoDTO> PedidosPorEstado(DateTime fechaInicio, DateTime fechaFin)
        {
            using (var db = new PedidosDBEntities())
            {
                var estados = db.Pedido.AsNoTracking()
                    .Where(pedido => pedido.Fecha >= fechaInicio && pedido.Fecha < fechaFin)
                    .Select(pedido => pedido.EstadoPedido)
                    .ToList();

                var filas = new List<PedidosPorEstadoDTO>();
                foreach (string estado in EstadosPedido)
                {
                    int cantidad = estados.Count(estadoRegistrado => estadoRegistrado == estado);
                    filas.Add(new PedidosPorEstadoDTO
                    {
                        EstadoPedido = estado,
                        Cantidad = cantidad,
                        Porcentaje = FormatearPorcentaje(cantidad, estados.Count)
                    });
                }

                filas.Add(new PedidosPorEstadoDTO
                {
                    EstadoPedido = "Total",
                    Cantidad = estados.Count,
                    Porcentaje = FormatearPorcentaje(estados.Count, estados.Count)
                });

                return filas;
            }
        }

        public List<VentasPorTipoProductoDTO> VentasPorTipoProducto(DateTime fechaInicio, DateTime fechaFin)
        {
            using (var db = new PedidosDBEntities())
            {
                var lineas = LineasEntregadas(db, fechaInicio, fechaFin).ToList();

                var platos = ResumirTipo("Plato", lineas.Where(linea => linea.TipoProducto == "P"));
                var bebidas = ResumirTipo("Bebida", lineas.Where(linea => linea.TipoProducto == "B"));

                return new List<VentasPorTipoProductoDTO>
                {
                    platos,
                    bebidas,
                    new VentasPorTipoProductoDTO
                    {
                        Tipo = "Total",
                        Unidades = platos.Unidades + bebidas.Unidades,
                        ImporteNeto = platos.ImporteNeto + bebidas.ImporteNeto
                    }
                };
            }
        }

        private static IQueryable<Pedido> PedidosEntregados(
            PedidosDBEntities db, DateTime fechaInicio, DateTime fechaFin)
        {
            return db.Pedido.AsNoTracking().Where(pedido =>
                pedido.EstadoPedido == "Entregado"
                && pedido.FechaEntrega >= fechaInicio
                && pedido.FechaEntrega < fechaFin);
        }

        private static IQueryable<LineaEntregada> LineasEntregadas(
            PedidosDBEntities db, DateTime fechaInicio, DateTime fechaFin)
        {
            return from pedido in PedidosEntregados(db, fechaInicio, fechaFin)
                   join detalle in db.DetallePedido.AsNoTracking()
                       on pedido.IdPedido equals detalle.IdPedido
                   join producto in db.Producto.AsNoTracking()
                       on detalle.IdProducto equals producto.IdProducto
                   where detalle.Activo
                   select new LineaEntregada
                   {
                       IdProducto = producto.IdProducto,
                       NombreProducto = producto.Nombre,
                       TipoProducto = producto.TipoProducto,
                       Cantidad = detalle.Cantidad,
                       Subtotal = detalle.Subtotal,
                       SubtotalPedido = pedido.Subtotal,
                       DescuentoPedido = pedido.Descuento
                   };
        }

        private static VentasPorTipoProductoDTO ResumirTipo(
            string tipo, IEnumerable<LineaEntregada> lineas)
        {
            int unidades = 0;
            decimal importeNeto = 0m;
            foreach (var linea in lineas)
            {
                unidades += linea.Cantidad;
                if (linea.SubtotalPedido > 0m)
                {
                    importeNeto += linea.Subtotal
                        * (linea.SubtotalPedido - linea.DescuentoPedido)
                        / linea.SubtotalPedido;
                }
            }

            return new VentasPorTipoProductoDTO
            {
                Tipo = tipo,
                Unidades = unidades,
                ImporteNeto = Math.Round(importeNeto, 2, MidpointRounding.AwayFromZero)
            };
        }

        private static string FormatearPorcentaje(int cantidad, int total)
        {
            decimal porcentaje = total == 0
                ? 0m
                : Math.Round(100m * cantidad / total, 2, MidpointRounding.AwayFromZero);

            return porcentaje.ToString("0.00") + " %";
        }

        private class LineaEntregada
        {
            public int IdProducto { get; set; }
            public string NombreProducto { get; set; }
            public string TipoProducto { get; set; }
            public short Cantidad { get; set; }
            public decimal Subtotal { get; set; }
            public decimal SubtotalPedido { get; set; }
            public decimal DescuentoPedido { get; set; }
        }
    }
}
