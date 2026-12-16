using System;

namespace AgendaTelefonica
{
    public class Contacto
    {
        // Atributos encapsulados
        public string Nombre { get; private set; }
        public string Telefono { get; private set; }
        public int Edad { get; private set; }
        public double Saldo { get; private set; }
        public char Tipo { get; private set; }
        public bool Activo { get; private set; }

        // Constructor
        public Contacto(string nombre, string telefono,
                        int edad, double saldo, char tipo)
        {
            Nombre = nombre;
            Telefono = telefono;
            Edad = edad;
            Saldo = saldo;
            Tipo = tipo;
            Activo = true;
        }

        // Mostrar información
        public override string ToString()
        {
            return $"Nombre: {Nombre} | Teléfono: {Telefono} | " +
                   $"Edad: {Edad} | Saldo: {Saldo:F2} | " +
                   $"Tipo: {Tipo} | Activo: {Activo}";
        }
    }
}