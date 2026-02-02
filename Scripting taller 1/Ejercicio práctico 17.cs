using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_17_práctico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] a = { { 1, 2, 3 }, { 4, 5, 6 } };

            Console.WriteLine("Matriz Original");
            for (int i = 0; i < a.GetLength(0); i++)
            {
                Console.Write("|");
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    Console.Write(a[i, j] + "|");
                }
                Console.WriteLine();
            }

            Console.WriteLine("---------------");
            Console.WriteLine("Matriz Con columnas invertida");
            a = invertirCol(a);
            for (int i = 0; i < a.GetLength(0); i++)
            {
                Console.Write("|");
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    Console.Write(a[i, j] + "|");
                }
                Console.WriteLine();
            }
        }

        static int[,] invertirCol(int[,] matriz)
        {
            int[,] matrizI = new int[matriz.GetLength(0), matriz.GetLength(1)];
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    matrizI[i, matrizI.GetLength(1) - j - 1] = matriz[i, j];
                }
            }
            return matrizI;
        }
    }
}
