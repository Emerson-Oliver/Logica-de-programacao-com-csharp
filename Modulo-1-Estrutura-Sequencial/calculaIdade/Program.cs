using System.Globalization;

namespace calculaIdade;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        string[] dadosPessoa = Console.ReadLine().Split(' ');
        string nome1 = dadosPessoa[0];
        int idade1 = int.Parse(dadosPessoa[1]);

        dadosPessoa = Console.ReadLine().Split(' ');
        string nome2 = dadosPessoa[0];
        int idade2 = int.Parse(dadosPessoa[1]);

        double idadeMedia = (idade1 + idade2) / 2.0;

        Console.WriteLine($"A idade média de {nome1} e {nome2} é de {idadeMedia.ToString("F1", CultureInfo.InvariantCulture)} anos");
    }
}
