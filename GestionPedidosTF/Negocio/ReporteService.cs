using System;
using System.Collections.Generic;
using Datos;
using Datos.DTOs;

namespace Negocio
{
    public class ReporteService
    {
        private readonly ReporteRepository reportes = new ReporteRepository();

        public List<VentasPorPeriodoDTO> VentasPorPeriodo(DateTime desde, DateTime hasta)
        {
            DateTime fechaFin = CalcularFinExclusivo(desde, hasta);
            return reportes.VentasPorPeriodo(desde.Date, fechaFin);
        }

        public List<ProductoMasSolicitadoDTO> ProductosMasSolicitados(DateTime desde, DateTime hasta)
        {
            DateTime fechaFin = CalcularFinExclusivo(desde, hasta);
            return reportes.ProductosMasSolicitados(desde.Date, fechaFin);
        }

        public List<PedidosPorEstadoDTO> PedidosPorEstado(DateTime desde, DateTime hasta)
        {
            DateTime fechaFin = CalcularFinExclusivo(desde, hasta);
            return reportes.PedidosPorEstado(desde.Date, fechaFin);
        }

        public List<VentasPorTipoProductoDTO> VentasPorTipoProducto(DateTime desde, DateTime hasta)
        {
            DateTime fechaFin = CalcularFinExclusivo(desde, hasta);
            return reportes.VentasPorTipoProducto(desde.Date, fechaFin);
        }

        private static DateTime CalcularFinExclusivo(DateTime desde, DateTime hasta)
        {
            if (desde.Date > hasta.Date)
                throw new ArgumentException("La fecha Desde no puede ser posterior a la fecha Hasta.");

            if (hasta.Date == DateTime.MaxValue.Date)
                throw new ArgumentException("La fecha Hasta esta fuera del rango admitido.");

            return hasta.Date.AddDays(1);
        }
    }
}
