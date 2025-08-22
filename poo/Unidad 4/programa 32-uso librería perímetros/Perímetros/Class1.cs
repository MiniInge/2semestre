using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perímetros
{
    public class Rombo
    {
        //campos
        public float lado_;

        public Rombo(float lado)//constructor
        {
            this.lado_ = lado;
        }

        public float CalcularPerimetro()//funcion
        {
            return 4 * this.lado_;
        }

        public void DesplegarPerimetro(float perimetro)//proceso
        {
            Console.WriteLine("Valor del lado_: {0}", this.lado_);
            Console.WriteLine("El valor del perimetro del rombo es de: {0:f3}", perimetro);
        }

        ~Rombo()//destructor
        {
            Console.WriteLine("Se libero la memoria del rombo");
        }
    }

    public class Romboide
    {
        //campos
        public float altura;
        public float Base;

        public Romboide(float Base, float altura)//constructor
        {
            this.Base = Base;
            this.altura = altura;
        }

        public float CalcularPerimetro()//funcion
        {
            return (2 * this.Base) + (2 * this.altura);
        }
        public void DesplegarPerimetro(float perimetro)//proceso
        {
            Console.WriteLine("Valor de la base: {0}", this.Base);
            Console.WriteLine("Valor de la altura: {0}", this.altura);
            Console.WriteLine("El valor del perimetro del romboide es de: {0}", perimetro);
        }
        ~Romboide()//destructor
        {
            Console.WriteLine("Se libero la memoria del romboide");
        }
    }

    public class PoligonoRegular
    {
        public float lado;
        public int NumeroLados;

        public PoligonoRegular(float lado, int numeroLados)//constructor
        {
            this.lado = lado;
            NumeroLados = numeroLados;
        }
        public float CalcularPerimetro()//funcion
        {
            return this.lado * NumeroLados;
        }
        public void DesplegarPerimetro(float perimetro)//proceso
        {
            Console.WriteLine("Valor del lado_: {0}", this.lado);
            Console.WriteLine("Numero de lados de la figura: {0}", NumeroLados);
            Console.WriteLine("El valor del perimetro del Poligono regular es de {0}", perimetro);
        }
        ~PoligonoRegular()//destructor
        {
            Console.WriteLine("Se libero la memoria del Poligono Regular");
        }
    }
}



