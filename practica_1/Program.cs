using System;

namespace AgendaTelefonica
{
    class Program
    {
        static void Main(string[] args)
        {
            Agenda agenda = new Agenda();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n===== AGENDA TELEFÓNICA =====");
                Console.WriteLine("1. Registrar contacto");
                Console.WriteLine("2. Visualizar contactos");
                Console.WriteLine("3. Consultar contacto");
                Console.WriteLine("4. Reporte de resumen");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                try
                {
                    // Conversión de texto a entero
                    opcion = int.Parse(Console.ReadLine() ?? "");

                    switch (opcion)
                    {
                        case 1:
                            Console.Write("Nombre: ");
                            string nombre = Console.ReadLine() ?? "";

                            while (string.IsNullOrWhiteSpace(nombre))
                            {
                                Console.Write("Ingrese un nombre válido: ");
                                nombre = Console.ReadLine() ?? "";
                            }

                            Console.Write("Teléfono: ");
                            string telefono = Console.ReadLine() ?? "";

                            while (telefono.Length < 7 ||
                                   telefono.Length > 15 ||
                                   !long.TryParse(telefono, out _))
                            {
                                Console.Write("Teléfono inválido: ");
                                telefono = Console.ReadLine() ?? "";
                            }

                            Console.Write("Edad: ");
                            int edad;

                            while (!int.TryParse(Console.ReadLine(), out edad)
                                   || edad <= 0 || edad > 120)
                            {
                                Console.Write("Ingrese una edad válida: ");
                            }

                            Console.Write("Saldo telefónico: ");
                            double saldo;

                            while (!double.TryParse(
                                Console.ReadLine(), out saldo)
                                || double.IsNaN(saldo)
                                || double.IsInfinity(saldo)
                                || saldo < 0)
                            {
                                Console.Write("Ingrese un saldo válido: ");
                            }

                            Console.Write("Tipo (P=Personal, T=Trabajo): ");
                            char tipo;

                            while (!char.TryParse(
                                Console.ReadLine()?.ToUpper(), out tipo)
                                || (tipo != 'P' && tipo != 'T'))
                            {
                                Console.Write("Ingrese P o T: ");
                            }

                            Contacto nuevo = new Contacto(
                                nombre, telefono, edad, saldo, tipo);

                            agenda.Registrar(nuevo);
                            break;

                        case 2:
                            agenda.Visualizar();
                            break;

                        case 3:
                            Console.Write("Nombre a consultar: ");
                            string buscar = Console.ReadLine() ?? "";
                            agenda.Consultar(buscar);
                            break;

                        case 4:
                            agenda.Reporte();
                            break;

                        case 5:
                            Console.WriteLine(
                                "Gracias por utilizar la agenda.");
                            break;

                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine(
                        "Error: debe ingresar un número.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine(
                        "Error: número demasiado grande.");
                }
            }
            while (opcion != 5);
        }
    }
} //fin 