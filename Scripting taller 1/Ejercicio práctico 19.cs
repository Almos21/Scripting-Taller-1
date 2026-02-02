using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_21_práctico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;
            int opcion = 0;
            float x = 0;
            float y = 0;


            do
            {
                Console.Clear();
                x = 1;
                y = 1;
                Console.WriteLine("---- MENÚ ----");
                Console.WriteLine("1. Division");
                Console.WriteLine("2. Modulo");
                Console.WriteLine("3. Cuadrado");
                Console.WriteLine("-1. Salir");
                int.TryParse(Console.ReadLine(), out opcion);
                Console.Clear();
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Division x/y");
                        Console.Write("Digite x: ");
                        float.TryParse(Console.ReadLine(), out x);
                        Console.Write("Digite y: ");
                        float.TryParse(Console.ReadLine(), out y);
                        Console.WriteLine($"{x} dividido {y} es {x / y}");
                        Console.ReadKey();
                        break;
                    case 2:
                        Console.WriteLine("Modulo x%y");
                        Console.Write("Digite x: ");
                        float.TryParse(Console.ReadLine(), out x);
                        Console.Write("Digite y: ");
                        float.TryParse(Console.ReadLine(), out y);
                        Console.WriteLine($"el reciduo de la dividion entre {x} y {y} es {x % y}");
                        Console.ReadKey();
                        break;
                    case 3:
                        Console.WriteLine("Cuadrado");
                        Console.Write("Digite numero: ");
                        float.TryParse(Console.ReadLine(), out x);
                        Console.WriteLine($"{x} al cuadrado es {x * x}");
                        Console.ReadKey();
                        break;
                    case -1:
                        Console.WriteLine("Fin");
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opcion no valida...");
                        Console.ReadKey();
                        break;
                }
            } while (!salir);
        }
    }
}
