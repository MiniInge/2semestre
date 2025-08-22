using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace programa13_clase_rectángulo
{
    public class Rectangulo
    {
        //Declaracion de atributos
        public float ancho { get; set; }
        public float alto { get; set; }
        //Declaracion de variable
        float area = 0;
        float perimetro = 0;
        //metodos de area y perimetro
        public float calcular_area()
        {
            area = ancho * alto;
            return area;
        }
        public float calcula_perimetro()
        {
            perimetro = (ancho * alto)/2;
            return perimetro;
        }
    }
}
