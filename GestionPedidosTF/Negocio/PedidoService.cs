using System.Collections.Generic;
using System.Linq;
using Datos;
using Datos.DTOs;

namespace Negocio
{
    public class PedidoService
    {
        private readonly PedidoRepository pedidos = new PedidoRepository();

        public List<Pedido> Listar()
        {
            return pedidos.Listar();
        }

        public Pedido BuscarPorId(int idPedido)
        {
            return pedidos.BuscarPorId(idPedido);
        }

        public List<DetallePedido> Detalles(int idPedido)
        {
            return new DetallePedidoRepository().ListarPorPedido(idPedido);
        }

        public static (bool, string) Calcular(Pedido pedido, IEnumerable<DetallePedido> detalles)
        {
            if (pedido == null)
                return (false, "No se recibieron los datos del pedido.");
            return pedido.CalcularImportes(detalles);
        }

        public (bool, string) Guardar(
            Pedido pedido,
            List<DetallePedido> detalles,
            string operador,
            out int idPedido
        )
        {
            idPedido = 0;

            if (pedido == null || string.IsNullOrWhiteSpace(operador))
                return (false, "No se recibieron los datos necesarios para guardar el pedido.");

            if (detalles == null || !detalles.Any(x => x != null && x.Activo))
                return (false, "El pedido debe contener al menos un detalle activo.");

            if (detalles.Any(x => x == null || x.Cantidad <= 0 || x.PrecioUnitario < 0m))
                return (false, "Cada detalle debe tener una cantidad positiva y un precio no negativo.");

            if (detalles.Any(x => x.IdDetalle < 0 || x.IdProducto <= 0))
                return (false, "El detalle contiene identificadores no validos.");

            if (detalles.Where(x => x.IdDetalle > 0).GroupBy(x => x.IdDetalle).Any(x => x.Count() > 1))
                return (false, "El detalle contiene registros duplicados.");

            var lineas = detalles.Select(linea => new DetallePedidoDTO
            {
                IdDetalle = linea.IdDetalle,
                IdProducto = linea.IdProducto,
                Cantidad = linea.Cantidad,
                Activo = linea.Activo
            }).ToList();

            return pedidos.GuardarPedidoConDetalle(pedido, lineas, operador, out idPedido);
        }

        public static bool PuedeCambiarEstado(string actual, string destino)
        {
            return PedidoRepository.PuedeCambiarEstado(actual, destino);
        }

        public (bool, string) CambiarEstado(int idPedido, string estado, string operador)
        {
            if (string.IsNullOrWhiteSpace(operador))
                return (false, "Debe identificar al operador.");

            return pedidos.CambiarEstado(idPedido, estado, operador);
        }
    }
}
