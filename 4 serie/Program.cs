using System;
using System.Runtime.CompilerServices;

namespace _4_serie
{
    class Program
    {
        public static void Main()
        {
            Datospersonales.Datos();
            menu();
            Fibonacci.Mostrar
        }
        
        public static void menu()
        {
            Console.WriteLine("Examne Final - 008 Algoritmos");
            Console.WriteLine("UMG 2025\n\n");
            Console.WriteLine("Bienvendio al Sistema. Seleccione una opcion:\n\n");
            Console.WriteLine("Menu de opciones");
            Console.WriteLine("1. Mostrar Nombre Completo");
            Console.WriteLine("2. Mostrar Carne");
            Console.WriteLine("3. Mostrar DPI");
            Console.WriteLine("4. Mostrar Fecha de Nacimiento");
            Console.WriteLine("5. Calcular Serie de Fibonacci");
            Console.WriteLine("6. Salir\n\n");

            Console.Write("Opcion: ");
        }
    }
}