using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal static class RepositorioClientes
    {
        private static List<Cliente> _lista= new List<Cliente>();

        public static List<Cliente> ObtenerClientes()
        {
            LlenarClientes();
            return _lista;
        }

        public static void LlenarClientes()
        {
            Cliente cli = new Cliente
            {
                ID = 1,
                Nombre="Juan Perez",
                Email="juan@email.com",
                Telefono="555-1234"
            };
            _lista.Add(cli);

            cli = new Cliente
            {
                ID = 2,
                Nombre = "Maria Rodriguez",
                Email = "maria@email.com",
                Telefono = "555-5678"
            };
            _lista.Add(cli);
            cli = new Cliente
            {
                ID = 3,
                Nombre = "Carlos Mendez",
                Email = "carlos@email.com",
                Telefono = "555-9012"
            };
            _lista.Add(cli);
        }

        public static Cliente ObtenerClientePorID(int IdCliente)
        {
            LlenarClientes();
            return _lista.Find(cliente => cliente.ID == IdCliente);
        }
    }
}

