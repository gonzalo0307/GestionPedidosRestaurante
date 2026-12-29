using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos
{
    public partial class Pedido
    {
        internal const decimal ImporteMaximo = 9999999999.99m;

        public (bool, string) CalcularImportes(IEnumerable<DetallePedido> detalles)
        {
            if (detalles == null)
                return (false, "No se recibieron los datos del pedido.");

            if (TasaImpuesto < 0m || TasaImpuesto > 1m)
                return (false, "La tasa de impuesto debe estar entre 0 y 1.");

            Subtotal = detalles
                .Where(x => x.Activo)
                .Sum(x => x.Cantidad * x.PrecioUnitario);

            if (Subtotal > ImporteMaximo)
                return (false, "El subtotal supera el maximo admitido.");

            if (Descuento < 0m || Descuento > Subtotal)
                return (false, "El descuento debe estar entre cero y el subtotal.");

            Descuento = Math.Round(Descuento, 2, MidpointRounding.AwayFromZero);
            decimal baseImponible = Subtotal - Descuento;
            Impuesto = Math.Round(
                baseImponible * TasaImpuesto,
                2,
                MidpointRounding.AwayFromZero
            );
            Total = baseImponible + Impuesto;
            if (Total > ImporteMaximo)
                return (false, "El total del pedido supera el maximo admitido.");

            return (true, "");
        }
    }
}
