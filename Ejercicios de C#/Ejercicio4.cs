using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random generador = new Random();
            int objetivo = generador.Next(1, 51);
            int turnos = 0;
            int limiteMaximo = 7;
            bool acerto = false;

            Console.WriteLine("Adivina el número entre 1 y 50. Tienes 7 intentos.");

            while (turnos < limiteMaximo && !acerto)
            {
                turnos++;
                Console.Write($"Intento {turnos}: ");
                int apuesta = int.Parse(Console.ReadLine());

                if (apuesta == objetivo)
                {
                    acerto = true;
                }
                else if (apuesta < objetivo)
                {
                    Console.WriteLine("El número secreto es MAYOR.");
                }
                else
                {
                    Console.WriteLine("El número secreto es MENOR.");
                }
            }

            if (acerto)
            {
                Console.WriteLine($"Ganaste en {turnos} intentos.");
            }
            else
            {
                Console.WriteLine($"Perdiste. El número era {objetivo}.");
            }
        }
    }
}
