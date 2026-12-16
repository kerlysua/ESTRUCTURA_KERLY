using System;

namespace AgendaTelefonica
{
    public class Agenda
    {
        // Vector para guardar contactos
        private Contacto[] contactos = new Contacto[100];

        // Matriz para guardar llamadas
        // Columna 0: realizadas
        // Columna 1: recibidas
        private int[,] llamadas = new int[100, 2];

        private int cantidad = 0;

        // Registrar contacto
        public void Registrar(Contacto contacto)
        {
            if (cantidad >= 100)
            {
                Console.WriteLine("La agenda está llena.");
                return;
            }

            contactos[cantidad] = contacto;

            Console.Write("Llamadas realizadas: ");
            llamadas[cantidad, 0] = LeerEntero();

            Console.Write("Llamadas recibidas: ");
            llamadas[cantidad, 1] = LeerEntero();

            cantidad++;

            Console.WriteLine("Contacto registrado correctamente.");
        }

        // Validar números enteros
        private int LeerEntero()
        {
            int numero;

            while (!int.TryParse(Console.ReadLine(), out numero)
                   || numero < 0)
            {
                Console.Write("Ingrese un número válido: ");
            }

            return numero;
        }

        // Visualizar contactos
        public void Visualizar()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("No hay contactos registrados.");
                return;
            }

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine("\n" + contactos[i]);
                Console.WriteLine(
                    $"Llamadas realizadas: {llamadas[i, 0]}");
                Console.WriteLine(
                    $"Llamadas recibidas: {llamadas[i, 1]}");
            }
        }

        // Consultar contacto por nombre
        public void Consultar(string nombre)
        {
            bool encontrado = false;

            for (int i = 0; i < cantidad; i++)
            {
                if (contactos[i].Nombre.Equals(
                    nombre, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(contactos[i]);
                    Console.WriteLine(
                        $"Realizadas: {llamadas[i, 0]}");
                    Console.WriteLine(
                        $"Recibidas: {llamadas[i, 1]}");

                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("Contacto no encontrado.");
            }
        }

        // Reporte de resumen
        public void Reporte()
        {
            int personales = 0;
            int trabajo = 0;
            int realizadas = 0;
            int recibidas = 0;
            double sumaEdades = 0;

            for (int i = 0; i < cantidad; i++)
            {
                if (contactos[i].Tipo == 'P')
                    personales++;
                else
                    trabajo++;

                sumaEdades += contactos[i].Edad;

                realizadas += llamadas[i, 0];
                recibidas += llamadas[i, 1];
            }

            Console.WriteLine("\n--- REPORTE GENERAL ---");
            Console.WriteLine($"Total de contactos: {cantidad}");
            Console.WriteLine($"Personales: {personales}");
            Console.WriteLine($"Trabajo: {trabajo}");
            Console.WriteLine($"Llamadas realizadas: {realizadas}");
            Console.WriteLine($"Llamadas recibidas: {recibidas}");

            if (cantidad > 0)
            {
                double promedio = sumaEdades / cantidad;
                Console.WriteLine(
                    $"Promedio de edad: {promedio:F2}");
            }
        }
    }
}