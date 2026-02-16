using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPrueba
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Ejemplo simple de ciclo for: contar del 1 al 10
            Console.WriteLine("Ejemplo de ciclo for: contar del 1 al 10");
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"i = {i}");
            }

            // Ejemplo de ciclo while: contar regresivamente del 5 al 1
            Console.WriteLine();
            Console.WriteLine("Ejemplo de ciclo while: contar regresivamente del 5 al 1");
            int j = 5;
            while (j > 0)
            {
                Console.WriteLine("j = " + j);
                j--;
            }

            // Pausa para ver la salida en consola
            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
