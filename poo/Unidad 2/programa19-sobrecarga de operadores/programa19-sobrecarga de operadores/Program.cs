using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa19_sobrecarga_de_operadores
{
    internal class Program
    {
        public class ComplexNumber
        {
            // campos de la clase
            public float real;
            public float imaginary;
            // constructor de la clase
            public ComplexNumber(float real, float imaginary)
            {
                this.real = real;
                this.imaginary = imaginary;
            }
            // sobrecarga operador unario ++ (incremento)
            public static ComplexNumber operator ++(ComplexNumber c1)
            {
                return new ComplexNumber(c1.real + 1, c1.imaginary + 1);
            }
            // sobrecarga operador unario -- (incremento)
            public static ComplexNumber operator --(ComplexNumber c2)
            {
                return new ComplexNumber(c2.real - 1, c2.imaginary - 1);
            }


            // sobrecarga de operador binario + (suma)
            public static ComplexNumber operator +(ComplexNumber c1, ComplexNumber c2)
            {
                return new ComplexNumber(c1.real + c2.real, c1.imaginary + c2.imaginary);
            }
            // sobrecarga de operador binario - (resta)
            public static ComplexNumber operator -(ComplexNumber c1, ComplexNumber c2)
            {
                return new ComplexNumber(c1.real - c2.real, c1.imaginary -c2.imaginary);
            }
            // sobrecarga de operador binario * (multiplicacion)
            public static ComplexNumber operator *(ComplexNumber c1, ComplexNumber c2)
            {
                return new ComplexNumber(c1.real * c2.real, c1.imaginary * c2.imaginary);
            }
            // sobrecarga de operador binario / (division)
            public static ComplexNumber operator /(ComplexNumber c1, ComplexNumber c2)
            {
                return new ComplexNumber(c1.real / c2.real, c1.imaginary / c2.imaginary);
            }


            // mostrar resultado de forma personalizada en pantalla
            public override string ToString()
            {
                return (String.Format("{0} + {1}i", real, imaginary));
            }

            //Destructor
            ~ComplexNumber()
            {
                Console.WriteLine("Memoria Liberada Números Complejos");
            }
            

            public static void Main()
            {
                //Declaracion de variables
                float real01 = 0;
                float imaginario01 = 0;
                float real02 = 0;
                float imaginario02 = 0;

                Console.Write("Valor del numero real ");
                real01=float.Parse(Console.ReadLine());
                Console.Write("Valor del numero imaginario ");
                imaginario01 = float.Parse(Console.ReadLine());
                Console.Write("Valor del numero real ");
                real02 = float.Parse(Console.ReadLine());
                Console.Write("Valor del numero imaginario ");
                imaginario02 = float.Parse(Console.ReadLine());

                // creación y asignación de valores a los objetos
                ComplexNumber c1 = new ComplexNumber(real01, imaginario01);

                ComplexNumber c2 = new ComplexNumber(real02, imaginario02);
                
                // incremento de c1 llamando a la sobrecarga del operador ++
                c1++;
                // decremento de c2 llamando a la sobrecarga del operador --
                c2--;

                // llamada a la sobrecarga del operador suma
                ComplexNumber suma = c1 + c2;
                // llamada a la sobrecarga del operador resta
                ComplexNumber resta = c1 - c2;
                // llamada a la sobrecarga del operador multiplicacion
                ComplexNumber multiplicacion = c1 * c2;
                // llamada a la sobrecarga del operador multiplicacion
                ComplexNumber division = c1 / c2;

                // mostramos los números y la suma usando el método ToString()
                Console.WriteLine("Primer número complejo, incremento: {0}", c1);
                Console.WriteLine("Segundo número complejo, decremento: {0}", c2);
                Console.WriteLine("La Suma de los dos números es: {0}", suma);
                Console.WriteLine("La Resta de los dos números es: {0}", resta);
                Console.WriteLine("La Multiplicacion de los dos números es: {0}", multiplicacion);
                Console.WriteLine("La Division de los dos números es: {0}", division);

                Console.WriteLine("Gracias por su atencion");

            }
        }


    }
}
