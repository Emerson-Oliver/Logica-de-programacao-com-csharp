using System.Globalization;

namespace Bee1017;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        int tempo = int.Parse(Console.ReadLine());
        int velocidade = int.Parse(Console.ReadLine());

        int distancia = tempo * velocidade;

        double combustivelGasto = distancia / 12.0;

        Console.WriteLine(combustivelGasto.ToString("F3", CultureInfo.InvariantCulture));
    }
}
