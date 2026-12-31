using System.Globalization;

namespace FormulaDeBhascara;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        string[] valores = Console.ReadLine().Split(' ');
        double A = Convert.ToDouble(valores[0], CultureInfo.InvariantCulture);
        double B = Convert.ToDouble(valores[1], CultureInfo.InvariantCulture);
        double C = Convert.ToDouble(valores[2], CultureInfo.InvariantCulture);

        double delta = Math.Pow(B, 2.0) - 4.0 * A * C;
        double r1, r2;

        if (A == 0 || delta < 0)
        {
            Console.WriteLine("Impossivel calcular");
        }
        else
        {
            r1 = (-B + Math.Sqrt(delta)) / (2.0 * A);
            r2 = (-B - Math.Sqrt(delta)) / (2.0 * A);

            Console.WriteLine($"R1 = {r1.ToString("F5",CultureInfo.InvariantCulture)}");
            Console.WriteLine($"R2 = {r2.ToString("F5",CultureInfo.InvariantCulture)}");
        }
    }
}
