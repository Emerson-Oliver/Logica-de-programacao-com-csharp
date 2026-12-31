using System.Globalization;
namespace EntradaDeDadosParte2;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        int n1 = int.Parse(Console.ReadLine());
        double n2 = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
        char inicialNome = char.Parse(Console.ReadLine());

        Console.WriteLine($"Voce digitou:");
        Console.WriteLine($"{n1}");
        Console.WriteLine($"{n2}");
        Console.WriteLine($"{n2.ToString("F2" ,CultureInfo.InvariantCulture)}");
        Console.WriteLine($"{n2.ToString("F4" ,CultureInfo.InvariantCulture)}");
        Console.WriteLine($"{inicialNome}");
        Console.WriteLine("------------------------");

        string[] dadosCadastrais = Console.ReadLine().Split(' ');
        string nome = dadosCadastrais[0];
        string sexo = dadosCadastrais[1];
        int idade = int.Parse(dadosCadastrais[2]);
        float altura = float.Parse(dadosCadastrais[3],CultureInfo.InvariantCulture);
        Console.WriteLine("------------------------");

        Console.WriteLine("Dados cadastrais");
        Console.WriteLine($"{nome} {sexo} {idade} {altura.ToString("F2",CultureInfo.InvariantCulture)}");
    }
}
