using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Datos
{
    public class CobroRepository
    {
        public List<Cobro> Listar(DateTime inicio, DateTime fin, int? idPedido)
        {
            using (var db = new PedidosDBEntities())
            {
                var consulta = db.Cobro.AsNoTracking()
                    .Where(x => x.FechaPago >= inicio && x.FechaPago < fin);

                if (idPedido.HasValue)
                    consulta = consulta.Where(x => x.IdPedido == idPedido.Value);

                return consulta.OrderByDescending(x => x.FechaPago)
                    .ThenByDescending(x => x.IdCobro).ToList();
            }
        }
    }
}
