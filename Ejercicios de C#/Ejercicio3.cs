using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int inventario = 500;
            int despachos = 0;

            Console.Write("Unidades vendidas (0 para salir): ");
            int pedido = int.Parse(Console.ReadLine());

            while (pedido != 0)
            {
                if (pedido < 0)
                {
                    Console.WriteLine("Error: cantidad no puede ser negativa.");
                }
                else if (pedido > inventario)
                {
                    Console.WriteLine($"Error: stock insuficiente. Quedan {inventario}");
                }
                else
                {
                    inventario = inventario - pedido;
                    despachos = despachos + pedido;
                    Console.WriteLine($"Venta registrada. Stock: {inventario}");
                }
                Console.Write("Unidades vendidas (0 para salir): ");
                pedido = int.Parse(Console.ReadLine());
            }

            Console.WriteLine($"Stock restante: {inventario}");
            Console.WriteLine($"Total vendido: {despachos}");
        }
    }
}
