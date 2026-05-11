using System;

string[] categorias = new[]
{
    "Ficción",
    "No ficción",
    "Infantil",
    "Ciencia",
    "Historia"
};

int[] ventas = new int[categorias.Length];

Console.WriteLine("Registro de ventas de libros por categoría\n");

for (int i = 0; i < categorias.Length; i++)
{
    while (true)
    {
        Console.Write($"Ingrese la cantidad de libros vendidos para {categorias[i]}: ");
        string? entrada = Console.ReadLine();

        if (int.TryParse(entrada, out int valor) && valor >= 0)
        {
            ventas[i] = valor;
            break;
        }

        Console.WriteLine("Entrada inválida. Ingrese un número entero mayor o igual a 0.");
    }
}

int totalVentas = 0;
for (int i = 0; i < ventas.Length; i++)
{
    totalVentas += ventas[i];
}

int indiceMayor = 0;
for (int i = 1; i < ventas.Length; i++)
{
    if (ventas[i] > ventas[indiceMayor])
    {
        indiceMayor = i;
    }
}

double promedioVentas = ventas.Length > 0 ? (double)totalVentas / ventas.Length : 0;

Console.WriteLine("\nResultados:");
Console.WriteLine($"Total de libros vendidos: {totalVentas}");
Console.WriteLine($"Categoría con más ventas: {categorias[indiceMayor]} ({ventas[indiceMayor]} ventas)");
Console.WriteLine($"Promedio de ventas por categoría: {promedioVentas:F2}");


