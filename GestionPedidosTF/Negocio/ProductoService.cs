using System;
using System.Collections.Generic;
using System.Linq;
using Datos;

namespace Negocio
{
    public class ProductoService
    {
        private readonly ProductoRepository repo = new ProductoRepository();

        public Producto BuscarPorId(int idProducto)
        {
            return repo.BuscarPorId(idProducto);
        }

        public Plato BuscarPlato(int idProducto)
        {
            return new PlatoRepository().BuscarPorId(idProducto);
        }

        public Bebida BuscarBebida(int idProducto)
        {
            return new BebidaRepository().BuscarPorId(idProducto);
        }

        public List<Producto> Listar(string filtro = "", bool? activo = true)
        {
            string busqueda = (filtro ?? "").Trim();

            return repo.Listar()
                .Where(x =>
                    (activo == null || x.Activo == activo.Value)
                    && (x.Nombre ?? "").IndexOf(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase
                    ) >= 0
                )
                .OrderBy(x => x.Nombre)
                .ToList();
        }

        public (bool, string) Guardar(
            Producto producto,
            string detalle1,
            string detalle2,
            string operador
        )
        {
            if (producto == null || string.IsNullOrWhiteSpace(operador))
                return (false, "No se recibieron los datos necesarios del producto.");

            producto.Nombre = (producto.Nombre ?? "").Trim();
            producto.Categoria = (producto.Categoria ?? "").Trim();
            detalle1 = (detalle1 ?? "").Trim();
            detalle2 = (detalle2 ?? "").Trim();

            if (producto.Nombre.Length == 0 || producto.Categoria.Length == 0)
                return (false, "Ingrese el nombre y la categoria del producto.");

            if (producto.Nombre.Length > 100 || producto.Categoria.Length > 50)
                return (false, "El nombre o la categoria superan la longitud permitida.");

            if (producto.Precio < 0m)
                return (false, "El precio no puede ser negativo.");

            producto.Precio = Math.Round(
                producto.Precio,
                2,
                MidpointRounding.AwayFromZero
            );

            if (producto.Precio > 99999999.99m)
                return (false, "El precio supera el maximo admitido.");

            if (producto.TipoProducto != "P" && producto.TipoProducto != "B")
                return (false, "Seleccione un tipo de producto valido.");

            if (detalle1.Length == 0 || detalle2.Length == 0)
                return (false, "Complete los datos especificos del tipo de producto.");

            if (detalle1.Length > 50)
                return (false, "El tipo de producto supera la longitud permitida.");

            short minutos = 0;

            if (producto.TipoProducto == "P")
            {
                if (!short.TryParse(detalle2, out minutos) || minutos <= 0)
                    return (false, "Los minutos de preparacion deben ser un entero positivo.");
            }
            else if (detalle2.Length > 40)
            {
                return (false, "La presentacion de la bebida supera la longitud permitida.");
            }

            try
            {
                using (var db = new PedidosDBEntities())
                using (
                    var tx = db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable)
                )
                {
                    Producto actual = producto.IdProducto == 0
                        ? null
                        : db.Producto.Find(producto.IdProducto);

                    if (producto.IdProducto > 0 && actual == null)
                        return (false, "El producto que intenta modificar no existe.");

                    DateTime ahora = DateTime.Now;

                    if (actual == null)
                    {
                        producto.Activo = true;
                        producto.CreatedBy = operador;
                        producto.CreatedAt = ahora;
                        db.Producto.Add(producto);
                        db.SaveChanges();
                        actual = producto;
                    }
                    else
                    {
                        if (actual.TipoProducto != producto.TipoProducto)
                            return (false, "No se puede cambiar el tipo de un producto registrado.");

                        actual.Nombre = producto.Nombre;
                        actual.Categoria = producto.Categoria;
                        actual.Precio = producto.Precio;
                        actual.Disponible = producto.Disponible;
                        actual.ModifiedBy = operador;
                        actual.ModifiedAt = ahora;
                    }

                    if (actual.TipoProducto == "P")
                    {
                        if (db.Bebida.Find(actual.IdProducto) != null)
                            return (false, "El producto tiene un subtipo que no corresponde.");

                        var plato = db.Plato.Find(actual.IdProducto);

                        if (plato == null)
                        {
                            plato = new Plato
                            {
                                IdProducto = actual.IdProducto,
                                CreatedBy = operador,
                                CreatedAt = ahora,
                            };
                            db.Plato.Add(plato);
                        }
                        else
                        {
                            plato.ModifiedBy = operador;
                            plato.ModifiedAt = ahora;
                        }

                        plato.TipoPlato = detalle1;
                        plato.PreparacionMin = minutos;
                    }
                    else
                    {
                        if (db.Plato.Find(actual.IdProducto) != null)
                            return (false, "El producto tiene un subtipo que no corresponde.");

                        var bebida = db.Bebida.Find(actual.IdProducto);

                        if (bebida == null)
                        {
                            bebida = new Bebida
                            {
                                IdProducto = actual.IdProducto,
                                CreatedBy = operador,
                                CreatedAt = ahora,
                            };
                            db.Bebida.Add(bebida);
                        }
                        else
                        {
                            bebida.ModifiedBy = operador;
                            bebida.ModifiedAt = ahora;
                        }

                        bebida.TipoBebida = detalle1;
                        bebida.Presentacion = detalle2;
                    }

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

        public (bool, string) DarDeBaja(int idProducto, string operador)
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
                    var producto = db.Producto.Find(idProducto);

                    if (producto == null)
                        return (false, "Producto no encontrado.");

                    if (!producto.Activo)
                        return (false, "El producto ya se encuentra inactivo.");

                    producto.Activo = false;
                    producto.ModifiedBy = operador;
                    producto.ModifiedAt = DateTime.Now;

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
