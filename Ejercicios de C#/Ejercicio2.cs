using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double acumulado = 0;
            int cantidad = 0;
            double puntajeMayor = 0;
            double puntajeMenor = double.MaxValue;

            Console.Write("Ingrese nota (-1 para terminar): ");
            double calificacion = double.Parse(Console.ReadLine());

            while (calificacion != -1)
            {
                if (calificacion < 0 || calificacion > 20)
                {
                    Console.WriteLine("Nota inválida. Debe estar entre 0 y 20.");
                }
                else
                {
                    acumulado = acumulado + calificacion;
                    cantidad = cantidad + 1;

                    if (calificacion > puntajeMayor)
                    {
                        puntajeMayor = calificacion;
                    }

                    if (calificacion < puntajeMenor)
                    {
                        puntajeMenor = calificacion;
                    }
                }
                Console.Write("Ingrese nota (-1 para terminar): ");
                calificacion = double.Parse(Console.ReadLine());
            }

            if (cantidad > 0)
            {
                double promedio = acumulado / cantidad;
                Console.WriteLine($"Notas ingresadas: {cantidad}");
                Console.WriteLine($"Nota más alta: {puntajeMayor}");
                Console.WriteLine($"Nota más baja: {puntajeMenor}");
                Console.WriteLine($"Promedio: {promedio:F2}");
            }
            else
            {
                Console.WriteLine("No se ingresaron notas válidas.");
            }
        }
    }
}
