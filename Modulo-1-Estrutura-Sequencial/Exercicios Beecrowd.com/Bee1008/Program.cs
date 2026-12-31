using System.Globalization;

namespace Bee1008;

class Program
{
    static void Main(string[] args)
    {
        int numeroDoFuncionario = int.Parse(Console.ReadLine());
        int numeroDeHorasTrabalhadas = int.Parse(Console.ReadLine());
        double valorHora = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        double salario = numeroDeHorasTrabalhadas * valorHora;

        Console.WriteLine($"NUMBER = {numeroDoFuncionario}");
        Console.WriteLine($"SALARY = U$ {salario.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
