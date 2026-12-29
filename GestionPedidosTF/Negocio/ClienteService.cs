using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Datos;

namespace Negocio
{
    public class ClienteService
    {
        private readonly ClienteRepository repo = new ClienteRepository();

        public List<Cliente> Listar()
        {
            return repo.Listar()
                .OrderBy(x => x.Nombre)
                .ToList();
        }

        public Cliente BuscarPorDni(string dni)
        {
            return repo.BuscarPorId((dni ?? "").Trim());
        }

        public (bool, string) Guardar(Cliente cliente, string operador, bool modificar)
        {
            if (cliente == null || string.IsNullOrWhiteSpace(operador))
                return (false, "No se recibieron los datos necesarios del cliente.");

            cliente.Dni = (cliente.Dni ?? "").Trim();
            cliente.Nombre = (cliente.Nombre ?? "").Trim();
            cliente.Telefono = string.IsNullOrWhiteSpace(cliente.Telefono)
                ? null
                : cliente.Telefono.Trim();
            cliente.Correo = string.IsNullOrWhiteSpace(cliente.Correo)
                ? null
                : cliente.Correo.Trim();

            if (cliente.Dni.Length != 8 || !cliente.Dni.All(digito => digito >= '0' && digito <= '9'))
                return (false, "El DNI debe contener exactamente ocho digitos.");

            if (cliente.Nombre.Length == 0)
                return (false, "Ingrese el nombre del cliente.");

            if (cliente.Nombre.Length > 100)
                return (false, "El nombre supera los 100 caracteres permitidos.");

            if (cliente.Telefono != null && cliente.Telefono.Length > 20)
                return (false, "El telefono supera los 20 caracteres permitidos.");

            if (cliente.Correo != null)
            {
                if (cliente.Correo.Length > 120)
                    return (false, "El correo supera los 120 caracteres permitidos.");

                try
                {
                    var correo = new MailAddress(cliente.Correo);

                    if (!string.Equals(correo.Address, cliente.Correo, StringComparison.Ordinal))
                        return (false, "Ingrese una direccion de correo valida.");
                }
                catch (FormatException)
                {
                    return (false, "Ingrese una direccion de correo valida.");
                }
            }

            try
            {
                var anterior = repo.BuscarPorId(cliente.Dni);

                if (anterior == null && modificar)
                    return (false, "No se encontro el cliente que desea modificar.");

                if (anterior != null && !modificar)
                    return (false, "El DNI ya se encuentra registrado.");

                if (anterior == null)
                {
                    cliente.CreatedBy = operador;
                    cliente.CreatedAt = DateTime.Now;
                    return repo.Registrar(cliente);
                }

                anterior.Nombre = cliente.Nombre;
                anterior.Telefono = cliente.Telefono;
                anterior.Correo = cliente.Correo;
                anterior.ModifiedBy = operador;
                anterior.ModifiedAt = DateTime.Now;

                return repo.Actualizar(anterior);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
