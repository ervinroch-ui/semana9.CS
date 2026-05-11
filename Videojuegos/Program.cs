/*Un jugador desea almacenar los puntajes obtenidos en diferentes partidas.*/
using System;

class Program
{
    static void Main()
    {
        int[] puntajes = new int[6];
        
        // Ingresar 6 puntajes
        Console.WriteLine("Ingrese 6 puntajes:");
        for (int i = 0; i < 6; i++)
        {
            Console.Write("Puntaje " + (i + 1) + ": ");
            puntajes[i] = int.Parse(Console.ReadLine());
        }
        
        // Mostrar el puntaje más alto
        int maximo = puntajes[0];
        for (int i = 1; i < 6; i++)
        {
            if (puntajes[i] > maximo)
            {
                maximo = puntajes[i];
            }
        }
        Console.WriteLine("\nPuntaje mas alto: " + maximo);
        
        // Ordenar de menor a mayor
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5 - i; j++)
            {
                if (puntajes[j] > puntajes[j + 1])
                {
                    int temp = puntajes[j];
                    puntajes[j] = puntajes[j + 1];
                    puntajes[j + 1] = temp;
                }
            }
        }
        
        Console.WriteLine("Puntajes ordenados:");
        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine(puntajes[i]);
        }
        
        // Contar puntajes mayores a 500
        int cantidad = 0;
        for (int i = 0; i < 6; i++)
        {
            if (puntajes[i] > 500)
            {
                cantidad++;
            }
        }
        Console.WriteLine("Puntajes mayores a 500: " + cantidad);
    }
}

