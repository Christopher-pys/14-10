using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using pruebabibioteca;

namespace ejercicio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculadora cv = new Calculadora();
            float resultado = 0;
            Console.WriteLine("Ingrese N° 1: ");
            float n1 = float.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese N° 2: ");
            float n2 = float.Parse(Console.ReadLine());
            cv.Sumar(n1, n2);
            cv.Restar(n1, n2);

            cv.Multiplicar(n1, n2,ref resultado);//ref
            Console.WriteLine("La multilicación es: " + resultado);
            cv.Dividir(n1, n2,out resultado);//out
            Console.WriteLine("La división es: " + resultado);
        }
    }
}
