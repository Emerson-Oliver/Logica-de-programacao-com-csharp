namespace PeriodoDoDia;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        Console.Write("Quantas horas: ");
        int horas = Convert.ToInt16(Console.ReadLine());

        if (horas < 12)
        {
            Console.WriteLine("Bom dia");
        }
        else if (horas < 18)
        {
            Console.WriteLine("Boa tarde");
        }
        else
        {
            Console.WriteLine("Boa noite");
        }
    }
}
