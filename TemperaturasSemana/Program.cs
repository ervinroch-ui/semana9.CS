/*Una estación meteorológica necesita registrar las temperaturas máximas de 7 días*/

using System;
namespace TemperaturasSemana
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] temperaturas = new double[7];
            double suma = 0;

            for (int i = 0; i < temperaturas.Length; i++)
            {
                Console.Write($"Ingrese la temperatura máxima del día {i + 1}: ");
                temperaturas[i] = Convert.ToDouble(Console.ReadLine());
                suma += temperaturas[i];
            }

            double promedio = suma / temperaturas.Length;
            Console.WriteLine($"La temperatura promedio de la semana es: {promedio}");
        }
    }
}

/*Una tienda desea registrar las ventas diarias de una semana.*/

