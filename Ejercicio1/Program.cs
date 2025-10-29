using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer5();
            Console.ReadKey();
        }
        static void ejer1()
        {
            int[] numeros = new int[5];
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Ingrese numero {i + 1}: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("\nLista de numeros: ");
            foreach (int i in numeros)
            {
                Console.Write(i + " ");
            }
            
        }

        static void ejer2()
        {
            int[] num = { -2, 5, -1, 0, 8, -6, 3 };

            Console.Write("Lista original: ");
            foreach (int i in num)
            {
                Console.Write(i + " ");
            }

            for (int i =0; i< num.Length; i++)
            {
                if (num[i] < 0)
                    num[i] = 0;
            }

            Console.Write("\nLista remplazada: ");
            foreach (int i in num)
            {
                Console.Write(i + " ");
            }
        }

        static void ejer3()
        {
            int[] num = { 10, 50, 6, 3, 7, 20 };

            Console.Write("Lista original: ");
            foreach (int i in num)
            {
                Console.Write(i + " ");
            }

            int maximo = num[0];
            int minimo = num[0];

            for (int i = 1; i < num.Length; i++)
            {
                if (num[1] > maximo)
                    maximo = num[i];
                if (num[i] < minimo)
                    minimo = num[i];
            }
            Console.WriteLine("\nEl valor maximo es: "+ maximo);
            Console.WriteLine("El valor minimo es: " + minimo);

        }
        static void ejer4()
        {
            int[] num = new int[10];
            for (int i = 0; i < num.Length; i++)
            {
                Console.Write($"Ingrese numero: ");
                num[i] = int.Parse(Console.ReadLine());
            }
            Console.Write("\nList original: ");
            foreach (int i in num)
            {
                Console.Write(i + " ");
            }
            Console.Write("\nLista de pares: ");
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] % 2 == 0)
                    Console.Write(num[i] + " ");
            }
        }

        static void ejer5()
        {
            Console.Write("\nIngrese la cantidad de numeros: ");
            int cant = int.Parse(Console.ReadLine());

            int[] num = new int[cant];
            int suma = 0;

            for (int i = 0; i < cant; i++)
            {
                Console.Write($"Ingrese numero {i + 1}: ");
                num[i] = int.Parse(Console.ReadLine());
                suma += num[i];
            }
            Console.WriteLine("\nLista de numeros: ");
            foreach (int i in num)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("\nSuma: " + suma);
        }

        static void ejer6()
        {
            string[] nombreProc = new string[5];

            for (int i = 0; i < nombreProc.Length; i++)
            {
                Console.Write("\nIngrese producto: ");
                string pro = Console.ReadLine();

                for (int j = 0; j < nombreProc.Length; j++)
                {
                    if (nombreProc[j] == pro)
                    {
                        Console.WriteLine("Producto existente");
                    }

                }
            }
        }
    }
}
