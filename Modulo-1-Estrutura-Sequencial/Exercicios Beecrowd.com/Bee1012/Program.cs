using System.Globalization;

namespace Bee1012;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        double pi = 3.14159;

        string[] valores = Console.ReadLine().Split(' ');
        double A = Convert.ToDouble(valores[0],CultureInfo.InvariantCulture);
        double B = Convert.ToDouble(valores[1],CultureInfo.InvariantCulture);
        double C = Convert.ToDouble(valores[2],CultureInfo.InvariantCulture);

        double triangulo = (A * C) / 2.0;
        double circulo = 3.14159 * C * C;
        double trapezio = (A + B) / 2.0 * C;
        double quadrado = B * B;
        double retangulo = A * B;

        Console.WriteLine($"TRIANGULO: {triangulo.ToString("F3", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"CIRCULO: {circulo.ToString("F3", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"TRAPEZIO: {trapezio.ToString("F3", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"QUADRADO: {quadrado.ToString("F3", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"RETANGULO: {retangulo.ToString("F3",CultureInfo.InvariantCulture)}");
    }
}
