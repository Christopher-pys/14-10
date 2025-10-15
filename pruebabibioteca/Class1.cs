using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pruebabibioteca
{
    public class Calculadora
    {
        public void Sumar(float nm1, float nm2)
        {
            Console.WriteLine("La suma es: " + (nm1 + nm2));
        }
        public float Restar(float nm1, float nm2)
        {
            Console.WriteLine("La resta es: " + (nm1 - nm2));
            float resultado = (nm1 - nm2);
            return resultado;
        }
        public void Multiplicar(float nm1, float nm2,ref float resultado)
        {
            resultado = (nm1 * nm2);
        }
        public void Dividir(float nm1, float nm2,out float resultado)
        {
            resultado = (nm1 / nm2);
        }
    }
}
