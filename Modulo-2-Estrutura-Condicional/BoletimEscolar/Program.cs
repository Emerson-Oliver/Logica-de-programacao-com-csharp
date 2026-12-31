using System.Globalization;

namespace BonetimEscolar;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        double nota1 = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);
        double nota2 = Convert.ToDouble(Console.ReadLine(), CultureInfo.InvariantCulture);

        double media = nota1 + nota2;

        Console.WriteLine($"Nota final: {media:F1}");

        if(media < 60.0)
        {
            Console.WriteLine("Reprovado");
        }
    }
}
