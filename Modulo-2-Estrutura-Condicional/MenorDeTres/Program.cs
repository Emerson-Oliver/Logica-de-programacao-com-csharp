namespace MenorDeTres;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        string[] input = Console.ReadLine().Split(' ');
        int v1 = int.Parse(input[0]);
        int v2 = int.Parse(input[1]);
        int v3 = int.Parse(input[2]);

        if (v1 < v2 && v1 < v3)
        {
            Console.WriteLine($"Menor = {v1}");
        }
        else if (v2 < v3)
        {
            Console.WriteLine($"Menor = {v2}");
        }
        else
        {
            Console.WriteLine($"Menor = {v3}");
        }
    }
}
