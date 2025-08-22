using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Practica_Interface
{
    //los metodos de las interfaces no llevan el public ya que por default ya lo son
    interface Itacos
    {
        float PrecioTotal();
        void Impresion(float precioT);
    }

    class tacosAdobada : Itacos
    {
        private float precio = 21.50f;
        private int cantidad { get; set; }
        public tacosAdobada(int cantidad)
        {
            this.cantidad = cantidad;
        }

        public float PrecioTotal()
        {
            return this.precio * this.cantidad;
        }
        public void Impresion(float precioT)
        {
            Console.WriteLine("El total del Consumo de tacos es de: {0}", this.cantidad);
            Console.WriteLine("El total a pagar es de: {0}", precioT);
        }
        ~tacosAdobada()
        {
            Console.WriteLine("La memoria de los tacos de adobada a sido borrada");
        }
    }

    class tacosAsada
    {
        private float precio = 27.30f;
        private int cantidad { get; set; }
        public tacosAsada(int cantidad)
        {
            this.cantidad = cantidad;
        }
        public float PrecioTotal()
        {
            return precio * this.cantidad;
        }
        public void Impresion(float precioT)
        {
            Console.WriteLine("El total del Consumo de tacos es de: {0}", this.cantidad);
            Console.WriteLine("El total a pagar es de: {0}", precioT);
        }
        ~tacosAsada()
        {
            Console.WriteLine("La memoria de los tacos de asada a sido borrada");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidad = 0;
            char decision = ' ';
            string eleccion = " ";
            do
            {
                Console.Write("a)Pedir tacos\tb)Irse: ");
                decision = char.Parse(Console.ReadLine().ToLower());
                if (decision == 'a')
                {
                    Console.Write("¿Que tacos quieres? Asada o Adobada: ");
                    eleccion = Console.ReadLine().ToLower();
                    switch (eleccion)
                    {
                        case "adobada":
                            Console.Write("Numero de tacos a pedir: ");
                            cantidad = int.Parse(Console.ReadLine());
                            tacosAdobada adobada = new tacosAdobada(cantidad);
                            adobada.Impresion(adobada.PrecioTotal());
                            break;
                        case "asada":
                            Console.Write("Numero de tacos a pedir: ");
                            cantidad = int.Parse(Console.ReadLine());
                            tacosAsada asada = new tacosAsada(cantidad);
                            asada.Impresion(asada.PrecioTotal());
                            break;
                        default:
                            Console.WriteLine("Esa eleccion se acabo");
                            break;
                    }
                }
                Console.WriteLine("Enter para continuar");
                Console.ReadKey();
                Console.Clear();
            } while (decision != 'b');
        }
    }
}
