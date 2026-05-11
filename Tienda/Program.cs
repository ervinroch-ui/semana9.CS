/*Una tienda desea registrar las ventas diarias de una semana.*/

using System;

namespace VentasTienda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] ventas = new double[7];
            double suma = 0;

            for (int i = 0; i < ventas.Length; i++)
            {
                Console.Write($"Ingrese las ventas del día {i + 1}: ");
                ventas[i] = Convert.ToDouble(Console.ReadLine());
                suma += ventas[i];
            }

            Console.WriteLine($"Las ventas totales de la semana son: {suma}");
        }
    }
}
