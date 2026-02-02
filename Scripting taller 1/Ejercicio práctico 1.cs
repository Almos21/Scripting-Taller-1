using System;

class Ejercicio1
{
    static void Main()
    {
        Console.Write("Ingrese el número de filas: ");
        int n = int.Parse(Console.ReadLine());


        Console.Write("Ingrese el número de columnas: ");
        int m = int.Parse(Console.ReadLine());


        int[,] matriz = new int[n, m];


        
        Console.WriteLine("\nIngrese los valores de la matriz:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write($"Elemento [{i},{j}]: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (matriz[i, j] < 0)
                {
                    matriz[i, j] = Math.Abs(matriz[i, j]);
                }
            }
        }


        
        Console.WriteLine("\nMatriz modificada:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }
    
    }
}