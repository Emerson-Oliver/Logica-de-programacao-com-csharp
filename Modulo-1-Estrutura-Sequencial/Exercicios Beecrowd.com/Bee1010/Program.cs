using System.Globalization;

namespace Bee1010;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        string[] valores = Console.ReadLine().Split(' ');
        int codigo = int.Parse(valores[0]);
        int numero = int.Parse(valores[1]);
        double valorUnitario = double.Parse(valores[2],CultureInfo.InvariantCulture);

        valores = Console.ReadLine().Split(' ');
        int codigo2 = int.Parse(valores[0]);
        int numero2 = int.Parse(valores[1]);
        double valorUnitario2 = double.Parse(valores[2],CultureInfo.InvariantCulture);
        Console.WriteLine("----------");
        double valorAPagar = ((numero * valorUnitario) + (numero2 * valorUnitario2));

        Console.WriteLine($"Valor a pagar: R$ {valorAPagar.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}
