using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Prueba2
{
    internal class Program
    {
        class data
        {
            long telefono;
            short edad;
            float dinero;
            string nombreE;
            string nombreA;

            BinaryWriter bw = null;
            BinaryReader br = null;

            public void CrearArchivo(string nombre)
            {
                nombreA = nombre;
                char respuesta = 's';

                try
                {
                    bw = new BinaryWriter(new FileStream(nombre, FileMode.Create, FileAccess.Write));
                    do
                    {
                        Console.Write("Nombre de la persona: ");
                        nombreE = Console.ReadLine();
                        Console.Write("Dame el telefono: ");
                        telefono = long.Parse(Console.ReadLine());
                        Console.Write("Edad de la persona: ");
                        edad = short.Parse(Console.ReadLine());
                        Console.Write("Dinero que gana: ");
                        dinero = float.Parse(Console.ReadLine());

                        bw.Write(nombreE);
                        bw.Write(telefono);
                        bw.Write(edad);
                        bw.Write(dinero);

                        Console.WriteLine("Desea añadir otro (s/n): ");
                        respuesta = char.Parse(Console.ReadLine());
                        Console.ReadKey();
                        Console.Clear();

                    } while (respuesta == 's');
                }
                catch (IOException e)
                {
                    Console.WriteLine("Mensaje: {0}", e.Message);
                    Console.WriteLine("ruta: {0}", e.StackTrace);
                    Console.ReadKey();
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Mensaje: {0}", e.Message);
                    Console.WriteLine("ruta: {0}", e.StackTrace);
                    Console.ReadKey();
                }
                finally
                {
                    if (bw != null)
                    {
                        bw.Close();
                        Console.WriteLine("El documento se ah cerrado");
                    }
                }
            }

            public void LeerArchivo(string nombre)
            {
                nombreA = nombre;

                br = new BinaryReader(new FileStream(nombre, FileMode.Open, FileAccess.Read));

                try
                {
                    if (File.Exists(nombre))
                    {
                        do
                        {
                            nombreE = br.ReadString();
                            telefono = br.ReadInt64();
                            edad = br.ReadInt16();
                            dinero = br.ReadSingle();

                            Console.WriteLine("nombre " + nombreE);
                            Console.WriteLine("telefono " + telefono);
                            Console.WriteLine("edad " + edad);
                            Console.WriteLine("dinero " + dinero);
                            Console.ReadKey();
                            Console.Clear();

                        } while (true);
                    }
                    else
                    {
                        Console.WriteLine("\n\nEl Archivo " + nombreA + " No Existe en el Disco!!");
                        Console.Write("\nPresione <enter> para Continuar...");
                        Console.ReadKey();
                    }
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine("\nFin del Listado de Mascotas");

                    Console.ReadKey();
                }
                catch (IOException e)
                {
                    Console.WriteLine("Mensaje: {0}", e.Message);
                    Console.WriteLine("ruta: {0}", e.StackTrace);
                    Console.ReadKey();
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Mensaje: {0}", e.Message);
                    Console.WriteLine("ruta: {0}", e.StackTrace);
                    Console.ReadKey();
                }
                finally
                {
                    if (br != null)
                    {
                        br.Close();
                        Console.WriteLine("El documento se ah cerrado");
                    }
                }
            }
            ~data()
            {
                Console.WriteLine("El archivo binario {0} se ah liberado", nombreA);
            }
        }

        static void Main(string[] args)
        {
            char opcion = 'c';
            string nombre = null;
            char respuesta = 's';

            data people = new data();

            do
            {
                try
                {
                    Console.Write("a)Crear archivo\nb)Leer archivo\nc)salir");
                    opcion = char.Parse(Console.ReadLine().ToLower());
                    switch (opcion)
                    {
                        case 'a':
                            try
                            {
                                Console.Write("Dime nombre del archivo: ");
                                nombre = Console.ReadLine();
                                if (File.Exists(nombre))
                                {
                                    Console.WriteLine("Desea sobreEscribir el archivo (s/n): ");
                                    respuesta = char.Parse(Console.ReadLine());
                                    Console.ReadKey();
                                }
                                if (respuesta == 's')
                                {
                                    people.CrearArchivo(nombre);
                                }
                            }
                            catch (IOException e)
                            {
                                Console.WriteLine("Mensaje: {0}", e.Message);
                                Console.WriteLine("ruta: {0}", e.StackTrace);
                                Console.ReadKey();
                            }
                            break;
                        case 'b':
                            try
                            {
                                Console.Write("Dime nombre del archivo: ");
                                nombre = Console.ReadLine();
                                people.LeerArchivo(nombre);
                            }
                            catch (IOException e)
                            {
                                Console.WriteLine("Mensaje: {0}", e.Message);
                                Console.WriteLine("ruta: {0}", e.StackTrace);
                                Console.ReadKey();
                            }
                            break;
                        case 'c':
                            Console.WriteLine("Enter para salir");
                            Console.ReadKey();
                            break;
                        default:
                            Console.WriteLine("Opcion no valida");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Mensaje: {0}", e.Message);
                    Console.WriteLine("ruta: {0}", e.StackTrace);
                    Console.ReadKey();
                }
                finally
                {
                    Console.WriteLine("El documento " + nombre + " se ah cerrado");
                    Console.ReadKey();
                }
                Console.Clear();
            } while (opcion != 'c');

        }
    }
}
