using System;

class Program
{
    static void Main()
    {
        // Arreglo para almacenar las calificaciones de 8 estudiantes
        double[] calificaciones = new double[8];

        // Solicitar las calificaciones
        for (int i = 0; i < 8; i++)
        {
            Console.Write($"Ingrese la calificación del estudiante {i + 1}: ");
            string input = Console.ReadLine();
            if (double.TryParse(input, out double calif))
            {
                calificaciones[i] = calif;
            }
            else
            {
                Console.WriteLine("Entrada inválida. Intente de nuevo.");
                i--; // Repetir para este estudiante
            }
        }

        // Mostrar únicamente las notas aprobadas (asumiendo aprobado >= 60)
        Console.WriteLine("\nCalificaciones aprobadas:");
        foreach (double calif in calificaciones)
        {
            if (calif >= 60)
            {
                Console.WriteLine(calif);
            }
        }

        // Contar cuántos estudiantes reprobaron
        int reprobados = 0;
        foreach (double calif in calificaciones)
        {
            if (calif < 60)
            {
                reprobados++;
            }
        }
        Console.WriteLine($"\nNúmero de estudiantes que reprobaron: {reprobados}");

        // Calcular el promedio general
        double suma = 0;
        foreach (double calif in calificaciones)
        {
            suma += calif;
        }
        double promedio = suma / 8;
        Console.WriteLine($"Promedio general del grupo: {promedio:F2}");
    }
}
