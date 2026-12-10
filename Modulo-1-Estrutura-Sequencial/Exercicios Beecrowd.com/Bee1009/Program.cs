using System.Globalization;

namespace Bee1009;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        string nome = Console.ReadLine();
        double salarioFixo = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        double vendas = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double salarioLiquido = (salarioFixo + vendas * 0.15);

        Console.WriteLine($"Total = R$ {salarioLiquido.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
