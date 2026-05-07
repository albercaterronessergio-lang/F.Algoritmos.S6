using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Depósito inicial: S/");
            double capitalActual = double.Parse(Console.ReadLine());

            Console.Write("Meta a alcanzar: S/");
            double objetivo = double.Parse(Console.ReadLine());

            double rendimiento = 0.015;
            int periodos = 0;

            Console.WriteLine($"Mes 0: S/{capitalActual:F2}");

            while (capitalActual < objetivo)
            {
                capitalActual = capitalActual * (1 + rendimiento);
                periodos = periodos + 1;
                Console.WriteLine($"Mes {periodos}: S/{capitalActual:F2}");
            }

            Console.WriteLine($"Alcanzará la meta en {periodos} meses.");
        }
    }
}
