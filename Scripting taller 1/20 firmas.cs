using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20_firmas
{
     class Program
    {
        static void Main(string[] args)
        {
            // INVOCACIONES DE LAS 20 FUNCIONES

            Saludar();
            MostrarFechaActual();
            MostrarNumero(10);
            MostrarMensaje("Hola mundo");

            int suma = Sumar(5, 7);
            Console.WriteLine("Suma: " + suma);

            double promedio = CalcularPromedio(4.5, 3.5);
            Console.WriteLine("Promedio: " + promedio);

            bool esPar = EsPar(8);
            Console.WriteLine("¿Es par?: " + esPar);

            string nombreCompleto = ConcatenarNombre("Emmanuel", "Toror");
            Console.WriteLine(nombreCompleto);

            MostrarArreglo(new int[] { 1, 2, 3, 4 });
            int total = SumarArreglo(new int[] { 5, 10, 15 });
            Console.WriteLine("Suma arreglo: " + total);

            MostrarMatriz(new int[,] { { 1, 2 }, { 3, 4 } });

            Persona p = CrearPersona("Ana", 20);
            p.MostrarDatos();

            Incrementar(ref suma);
            Console.WriteLine("Incrementado: " + suma);

            int mayor = ObtenerMayor(5, 9);
            Console.WriteLine("Mayor: " + mayor);

            MostrarTextoEnMayusculas("csharp");

            string[] nombres = { "Luis", "Maria", "Juan" };
            MostrarNombres(nombres);

            Console.WriteLine("Factorial: " + Factorial(5));

            MostrarEstado(true);

            Console.WriteLine("Área círculo: " + CalcularAreaCirculo(3));
        }

        // 1. Sin parámetros, sin retorno
        static void Saludar()
        {
            Console.WriteLine("Hola, bienvenido");
        }

        // 2. Sin parámetros, sin retorno
        static void MostrarFechaActual()
        {
            Console.WriteLine(DateTime.Now);
        }

        // 3. Con parámetro, sin retorno
        static void MostrarNumero(int numero)
        {
            Console.WriteLine("Número: " + numero);
        }

        // 4. Con parámetro string
        static void MostrarMensaje(string mensaje)
        {
            Console.WriteLine(mensaje);
        }

        // 5. Con parámetros y retorno
        static int Sumar(int a, int b)
        {
            return a + b;
        }

        // 6. Retorna double
        static double CalcularPromedio(double a, double b)
        {
            return (a + b) / 2;
        }

        // 7. Retorna bool
        static bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // 8. Retorna string
        static string ConcatenarNombre(string nombre, string apellido)
        {
            return nombre + " " + apellido;
        }

        // 9. Arreglo como parámetro
        static void MostrarArreglo(int[] numeros)
        {
            foreach (int n in numeros)
                Console.Write(n + " ");
            Console.WriteLine();
        }

        // 10. Retorna suma de arreglo
        static int SumarArreglo(int[] numeros)
        {
            int suma = 0;
            foreach (int n in numeros)
                suma += n;
            return suma;
        }

        // 11. Matriz como parámetro
        static void MostrarMatriz(int[,] matriz)
        {
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                    Console.Write(matriz[i, j] + " ");
                Console.WriteLine();
            }
        }

        // 12. Retorna objeto
        static Persona CrearPersona(string nombre, int edad)
        {
            return new Persona(nombre, edad);
        }

        // 13. Parámetro por referencia
        static void Incrementar(ref int numero)
        {
            numero++;
        }

        // 14. Retorna mayor
        static int ObtenerMayor(int a, int b)
        {
            return a > b ? a : b;
        }

        // 15. Manipulación de string
        static void MostrarTextoEnMayusculas(string texto)
        {
            Console.WriteLine(texto.ToUpper());
        }

        // 16. Arreglo de strings
        static void MostrarNombres(string[] nombres)
        {
            foreach (string n in nombres)
                Console.WriteLine(n);
        }

        // 17. Función recursiva
        static int Factorial(int n)
        {
            if (n == 1) return 1;
            return n * Factorial(n - 1);
        }

        // 18. Booleano como parámetro
        static void MostrarEstado(bool estado)
        {
            Console.WriteLine(estado ? "Activo" : "Inactivo");
        }

        // 19. Función matemática
        static double CalcularAreaCirculo(double radio)
        {
            return Math.PI * radio * radio;
        }
    }

    // 20. Clase utilizada en funciones
    class Persona
    {
        public string Nombre;
        public int Edad;

        public Persona(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad}");
        }
    }
}
