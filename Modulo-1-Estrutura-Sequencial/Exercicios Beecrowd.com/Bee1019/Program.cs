namespace Bee1019;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        int horas, minutos, segundos, resto;
        int N = Convert.ToInt32(Console.ReadLine());

        horas = N / 3600;
        resto = N % 3600;
        minutos = resto / 60;
        segundos = resto % 60;

        Console.WriteLine($"{horas}:{minutos}:{segundos}");
    }
}
