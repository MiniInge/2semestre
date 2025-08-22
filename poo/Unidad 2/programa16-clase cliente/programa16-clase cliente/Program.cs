using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programa16_clase_cliente
{
    internal class Program
    {
        class cliente
        {
            string nombrecliente;
            string direccion;
            int numerocliente;
            int telefono;

            //Constructor 
            public cliente(string nombrecliente,string direccion,int numerocliente,int telefono)
            {
                this.nombrecliente = nombrecliente;
                this.direccion = direccion;
                this.numerocliente = numerocliente;
                this.telefono = telefono;
            }
            //funcion
            public float calcularventa(int cantidadVendidad,float precioProdcuto)//metodo
            {
                float resultado = 0;
                resultado = cantidadVendidad * precioProdcuto;
                return  resultado;
            }
            //proceso
            public void desplegarventa(int cantidadVendida, float precioProdcuto,float Venta,string nombreProducto)//metodo
            {
                Console.Clear();

                Console.WriteLine(this.nombrecliente);
                Console.WriteLine(this.direccion);
                Console.WriteLine(this.numerocliente);
                Console.WriteLine(this.telefono);

                Console.WriteLine(cantidadVendida);
                Console.WriteLine("Precio del producto {0:f2}",precioProdcuto);
                Console.WriteLine(nombreProducto);
                Console.WriteLine(Venta);

            }
            ~cliente()
            {
                Console.WriteLine("Se liber la memoria del objeto: " + this.nombrecliente);
            }
        }

        static void Main(string[] args)
        {
            //Declaraciond de la variable
            string nombre = "";
            string direccion = "";
            string nombre_producto = "";
            int numero_cliente = 0;
            int numero_telefono = 0;
            int cantidad = 0;
            float precio = 0;
            float calcular_venta = 0;

            //Captura de datos del cliente
            Console.Write("Nombre del cliente: ");
            nombre = Console.ReadLine();
            Console.Write("Direccion del cliente: ");
            direccion = Console.ReadLine();
            Console.Write("Numero del cliente: ");
            numero_cliente = int.Parse(Console.ReadLine());
            Console.Write("Numero del telefono del cliente: ");
            numero_telefono = int.Parse(Console.ReadLine());
            //objeto
            cliente datos = new cliente(nombre,direccion,numero_cliente,numero_telefono);

            //Captura de datos de la funcion
            Console.Write("Nombre del producto: ");
            nombre_producto = Console.ReadLine();
            Console.Write("Cantidad vendida del producto: ");
            cantidad = int.Parse(Console.ReadLine());
            Console.Write("Precio del producto: ");
            precio = int.Parse(Console.ReadLine());

            //Mandando parametros a la funcion
            calcular_venta = datos.calcularventa(cantidad, precio);

            //Mandando parametros al proceso
            datos.desplegarventa(cantidad, precio,calcular_venta,nombre_producto);
            Console.ReadKey();
        }
    }
}
