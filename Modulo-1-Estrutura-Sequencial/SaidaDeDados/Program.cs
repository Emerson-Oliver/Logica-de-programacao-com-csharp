using System.Globalization;

namespace SaidaDeDados;

class Program
{
    static void Main(string[] args)
    {
        double x = 10.35784;
        string nome = "Emerson Oliveira";

        Console.WriteLine(x);
        Console.WriteLine(x.ToString("F2"));
        Console.WriteLine(x.ToString("F2"));
        Console.WriteLine(x.ToString("F2", CultureInfo.InvariantCulture));
        Console.WriteLine(x.ToString("F4", CultureInfo.InvariantCulture));
        Console.WriteLine("O funcionario: " + nome + " Ganha R$ " + x.ToString("F2") + " reais");
        Console.WriteLine($"O funcionario: {nome} Ganha R$ {x.ToString("F2",CultureInfo.InvariantCulture)} reais");
    }
}
