using System.Globalization;

namespace areaRetangulo;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        double baseTerreno = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double alturaTerreno = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double area = (baseTerreno * alturaTerreno);
        double perimetro = ((2 * baseTerreno) + (2 * alturaTerreno));
        double diagonal = (Math.Sqrt(Math.Pow(baseTerreno, 2) + Math.Pow(alturaTerreno, 2)));

        Console.WriteLine($"Area = {area.ToString("F4",CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Area = {perimetro.ToString("F4",CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Area = {diagonal.ToString("F4",CultureInfo.InvariantCulture)}");
    }
}
