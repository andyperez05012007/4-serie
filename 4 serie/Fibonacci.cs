using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_serie
{
    public class Fibonacci
    {
        public void MostrarBienvenida()
        {
            Console.WriteLine("Bienvenido Fibonacci");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                Console.WriteLine("Serie de Fibonacci:");
                int a = 0, b = 1;

                for (int i = 0; i < n; i++)
                {
                    Console.Write(a + " ");
                    int temp = a;
                    a = b;
                    b = temp + b;
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un número entero positivo.");
            }
        }
    }
}
