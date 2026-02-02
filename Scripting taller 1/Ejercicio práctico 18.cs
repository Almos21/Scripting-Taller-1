using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_18_práctico
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite numero de no mas de 8 digitos");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine(sumarHastaDigito(num));
        }

        static int sumarHastaDigito(int num)
        {
            if (num.ToString().Length <= 8)
            {
                int suma = 0;
                string numero;
                do
                {
                    numero = num.ToString();
                    for (int i = 0; i < numero.Length; i++)
                    {
                        suma += int.Parse(numero[i].ToString());
                    }
                    num = suma;
                } while (num.ToString().Length != 1);

                return num;
            }
            else
            {
                Console.WriteLine("Numero dado tiene mas de 8 digitos");
                return 0;
            }
        }
    }
}
