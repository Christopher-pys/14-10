using System;
using BibliotecaAlgoritmos;

class Program
{
    static void Main()
    {
        Funcines f = new Funcines();
        Console.WriteLine("Ingresa dos números");
        Console.WriteLine("Ingresa el primer número: ");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingresa el segundo número: ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine("La suma es: " + f.SumaValores(a, b));
    }
}