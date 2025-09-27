using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Libro> libros = RepositorioLibros.ObtenerLibros();
            List<Categoria> categorias = RepositorioCategorias.ObtenerCategorias();
            List<Cliente> clientes = RepositorioClientes.ObtenerClientes();

            //Console.WriteLine("Libros");
            //foreach (Libro libro in libros)
            //{
            //    Console.WriteLine($"{libro.ID} - {libro.Titulo}");
            //}

            //Console.WriteLine("Categorias");
            //foreach (Categoria categoria in categorias)
            //{
            //    Console.WriteLine(categoria.Nombre);
            //}

            //Console.WriteLine("Clientes");
            //foreach (Cliente cliente in clientes)
            //{
            //    Console.WriteLine(cliente.Nombre);
            //}

            List<Prestamo> prestamos = new List<Prestamo>();
            Prestamo prestamo = new Prestamo();
            Libro libroPrestado = null;
            Cliente clienteActual = null;
            int opcion = 0;
            do
            {
                Console.WriteLine("======BIBLIOTECA======");
                Console.WriteLine("======================");
                Console.WriteLine("Que deseas realizar?");
                Console.WriteLine("0. Salir");
                Console.WriteLine("1. Prestamo");
                Console.WriteLine("2. Devolucion");
                Console.WriteLine("3. Ver Prestamos");
                Console.WriteLine("4. Ver Clientes");
                Console.WriteLine("5. Ver Libros");

                opcion = Convert.ToInt32(Console.ReadLine());
                Console.Clear();

                if (opcion == 1)
                {
                    prestamo = new Prestamo();
                    libroPrestado = null;
                    clienteActual = null;
                    prestamo.ID = prestamos.Count + 1; // Generar un ID unico de prueba para el prestamo
                    Console.WriteLine("Ingrese los datos del prestamo");
                    while (libroPrestado == null)
                    {
                        Console.WriteLine("Indique el ID del libro:");
                        int IdLibro = Convert.ToInt32(Console.ReadLine());
                        libroPrestado = RepositorioLibros.ObtenerLibroPorID(IdLibro);
                        if (libroPrestado == null)
                        {
                            Console.WriteLine("El libro no existe");
                            return;
                        }
                        else
                        {
                            prestamo.Libro = libroPrestado;
                        }
                        while (clienteActual == null)
                        {
                            Console.WriteLine("Indique el cliente:");
                            int IdCliente = Convert.ToInt32(Console.ReadLine());
                            clienteActual = RepositorioClientes.ObtenerClientePorID(IdCliente);
                            if (clienteActual == null)
                            {
                                Console.WriteLine("El cliente no existe");
                                return;
                            }
                            else
                            {
                                prestamo.Cliente = clienteActual;
                            }
                        }
                        prestamo.FechaPrestamo = DateTime.Now;
                        prestamos.Add(prestamo);
                        Console.WriteLine("Prestamo realizado exitosamente");
                    }
                }
                else if (opcion == 2)
                {
                    int IdPrestamo = 0;
                    Console.WriteLine("Indique el ID del prestamo a devolver:");
                    IdPrestamo = Convert.ToInt32(Console.ReadLine());
                    Prestamo prestamoDev = prestamos.Find(p => p.ID == IdPrestamo);
                    if (prestamoDev != null)
                    {
                        prestamoDev.FechaDev = DateTime.Now;
                        Console.WriteLine("Devolucion realizada exitosamente");
                    }
                    else
                    {
                        Console.WriteLine("Prestamo no encontrado");
                    }
                }
                else if (opcion == 3)
                {
                    Console.WriteLine("Prestamos realizados:");
                    foreach (Prestamo p in prestamos)
                    {
                        DateTime fechaDev = p.FechaDev;
                        string efechaDev = "";
                        if (fechaDev > Convert.ToDateTime("01-01-0001"))
                        {
                            if (fechaDev.Date == DateTime.Today)
                            {
                                efechaDev = fechaDev.ToString("HH:mm");
                            }
                            else
                            {
                                efechaDev = fechaDev.ToString("dd/MM/yyyy HH:mm");
                            }
                        }
                        else
                        {
                            efechaDev = "No hay devolucion aun";
                        }
                        
                        string fechaPrestamo = "";
                        if (p.FechaPrestamo.Date == DateTime.Today)
                        {
                            fechaPrestamo = p.FechaPrestamo.ToString("HH:mm");
                        }
                        else
                        {
                            fechaPrestamo = p.FechaPrestamo.ToString("dd/MM/yyyy HH:mm");
                        }
                        
                        Console.WriteLine($"Libro: {p.Libro.Titulo}, | Cliente: {p.Cliente.Nombre}, | Fecha Prestamo: {fechaPrestamo}, | Fecha Devolucion: {efechaDev}");
                    }
                }
                else if (opcion == 4)
                {
                    Console.WriteLine("Clientes:");
                    foreach (Cliente c in clientes)
                    {
                        Console.WriteLine($"ID: {c.ID}, Nombre: {c.Nombre}, Email: {c.Email}, Telefono: {c.Telefono}");
                    }
                }
                else if (opcion == 5)
                {
                    Console.WriteLine("Libros:");
                    foreach (Libro l in libros)
                    {
                        Console.WriteLine($"ID: {l.ID}, Titulo: {l.Titulo}, Autor: {l.Autor.Nombre}, Categoria: {l.Categoria.Nombre}, Paginas: {l.Paginas}");
                    }
                }
                else if (opcion != 0)
                {
                    Console.WriteLine("Opcion no valida");
                }
            }
            while (opcion != 0);
        }
    }
}
