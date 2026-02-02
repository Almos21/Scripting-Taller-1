using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_práctigo_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string palabra = Console.ReadLine();
            char[] palabraM = new char[palabra.Length];
            bool mayus = true;
            for (int i = 0; i < palabra.Length; i++)
            {
                palabraM[i] = palabra[i];
                if (palabraM[i] == ' ')
                {
                    mayus = true;
                }
                else if (mayus)
                {
                    palabraM[i] = char.ToUpper(palabraM[i]);
                    mayus = false;
                }
            }
            Console.WriteLine(palabraM);
            Console.ReadKey();
        }
    }
}
