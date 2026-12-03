namespace ProcessamentoDeDados;

class Program
{
    static void Main(string[] args)
    {
        int x, y;
        x = 5;
        y = 2 * x;

        Console.WriteLine(x);
        Console.WriteLine(y);
        Console.WriteLine("-------");

        int n1;
        double n2;

        n1 = 5;
        n2 = 2 * n1;

        Console.WriteLine(n1);
        Console.WriteLine(n2);
        Console.WriteLine("-------");

        double b, B, h, area;

        b = 6.0;
        B = 8.0;
        h = 5.0;

        area = (b + B) / 2.0 * h;

        Console.WriteLine(area);
        Console.WriteLine("-------");

        int v1, v2;
        double resultado;

        v1 = 5;
        v2 = 2;
        resultado = (double) v1 / v2;
        Console.WriteLine(resultado);
        Console.WriteLine("-------");
    }
}
