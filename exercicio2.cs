using System;

class Exercicio2
{
    static void Main(string[] args)
    {
        Console.Write("Informe o raio do círculo: ");
        double raio = double.Parse(Console.ReadLine());

        double area = Math.PI * Math.Pow(raio, 2);

        Console.WriteLine($"A área do círculo de raio {raio} é igual a {area:F2}");
    }
}
