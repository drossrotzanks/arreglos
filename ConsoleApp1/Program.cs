using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declaramos el arreglo unidimensional
            string[] nombres;

            // Le asignamos un tamaño al arreglo
            nombres = new string[5];

            // Declaramos y asignamos un arreglo unidimensional y si tamaño
            int[] edades = new int[5];

            //Declaramos un arreglo que almacena todas las notas de un salon
            int[] notaSalon;

            //Pedimos la cantidad de estudiantes para configurar el tamaño del arreglo
            Console.Write("Ingresar la cantidad de estudiantes: ");
            int cantidadEst = Convert.ToInt32(Console.ReadLine());

            // Asignamos el tamaño al arreglo
            notaSalon = new int[cantidadEst];

            // La funcion Length recupera el tamaño del arreglo
            Console.WriteLine("El tamaño del arreglo nombres es: " + nombres.Length);
            Console.WriteLine("El tamaño del arreglo de cantidad de estudiantes es: " + notaSalon.Length);

            //Asignando valores a un arreglo

            //Declarando arreglo, tamaño y valores
            //La cantidad de los valores tiene que ser si o si la misma que del tamaño 
            string[] carreraProfesonial = new string[4] { "Sistemas", "Psicologia", "Derecho", "Medicina" };

            //Declaramoas arreglo tipo real/int e ingresamos los valores
            //
            double[] precioCarrera = { 3500, 3800, 3200, 3000 };
            Console.WriteLine("El arreglo precio de carreras es: " + precioCarrera.Length);

            //Declaramos un arreglo, su tamaño e ingresamos valores por indice
            string[] apellidos = new string[4];

            apellidos[0] = "FERNANDES";
            apellidos[1] = "MARIN";
            apellidos[2] = "CHAVEZ";
            apellidos[3] = "MEDINA";

            Console.WriteLine("Apellido: " + apellidos[0]);
            Console.WriteLine("Apellido: " + apellidos[1]);
            Console.WriteLine("Apellido: " + apellidos[2]);
            Console.WriteLine("Apellido: " + apellidos[3]);




        }
    }
}
