using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa13_clase_rectángulo
{
    internal class Program
    {
  
        static void Main(string[] args)
        {
            //declaracion de variable
            float area = 0;
            float perimetro = 0;
         
            //Creacion de del objeto    
            Rectangulo valores=new Rectangulo();
            //Llenando los campos
            valores.alto = 6;
            valores.ancho = 10;

            area = valores.calcular_area();
            perimetro = valores.calcula_perimetro();


            //Resultado de las operacion
            Console.WriteLine("El area del rectangulo es de: {0}",area);
            Console.WriteLine("El area del rectangulo es de: {0}",perimetro);
            Console.Write("Preiona enter para salir");
            Console.ReadKey();
        }
    }
}
