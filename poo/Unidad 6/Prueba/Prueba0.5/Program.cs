using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;//nunca se te olvide revisar este pedazo

namespace Prueba0._5
{
    internal class Program
    {
        class datos
        {
            //campos
            short edad;
            int numeroEmpleados;
            int semanas;
            float pago;
            long telefono;
            string nombreE;
            ////
            string NombreA;

            BinaryWriter bw = null;//creacion de flujo
            BinaryReader br = null;//lector de flujo

            public void creararchivo(string archivo)//proceso
            {
                NombreA = archivo;//asignando campos
                char opcion;

                try
                {
                    bw = new BinaryWriter(new FileStream(archivo, FileMode.Create, FileAccess.Write));
                    do
                    {
                        Console.WriteLine("Dame nombre del empleado: ");
                        nombreE = Console.ReadLine();
                        Console.WriteLine("Dime tu edad: ");
                        edad = short.Parse(Console.ReadLine());
                        Console.WriteLine("Numero de empleado: ");
                        numeroEmpleados = int.Parse(Console.ReadLine());
                        Console.WriteLine("Numero de telefono del empleado: ");
                        telefono = long.Parse(Console.ReadLine());
                        Console.WriteLine("Pago a la semana del empleado: ");
                        pago = float.Parse(Console.ReadLine());
                        Console.WriteLine("Semanas que trabajo el empleado: ");
                        semanas = int.Parse(Console.ReadLine());

                        bw.Write(nombreE);
                        bw.Write(edad);
                        bw.Write(numeroEmpleados);
                        bw.Write(telefono);
                        bw.Write(pago);
                        bw.Write(semanas);

                        Console.ReadKey();
                        Console.WriteLine("Seguir con otro empleado (s/n): ");
                        opcion = char.Parse(Console.ReadLine());
                    } while (opcion != 'n');

                }
                catch (IOException e)
                {
                    Console.WriteLine("Mensaje del error: {0}", e.Message);
                    Console.WriteLine("Ruta: {0}", e.StackTrace);
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Mensaje del error: {0}", e.Message);
                    Console.WriteLine("Ruta: {0}", e.StackTrace);
                }
                finally
                {
                    if (bw != null) bw.Close();
                    Console.WriteLine("Presiona enter para volver al menu");
                }
            }

            public void leerarchivo(string archivo)
            {
                NombreA = archivo;
                br = new BinaryReader(new FileStream(archivo, FileMode.Open, FileAccess.Read));
                try
                {
                    if (File.Exists(archivo))
                    {
                        do
                        {
                            nombreE = br.ReadString();
                            edad = br.ReadInt16();
                            numeroEmpleados = br.ReadInt32();
                            telefono = br.ReadInt64();
                            pago = br.ReadSingle();
                            semanas = br.ReadInt32();

                            Console.WriteLine("nombre del empleado: {0}", nombreE);
                            Console.WriteLine("edad del empleado: {0}", edad);
                            Console.WriteLine("numero del empleado: {0}", numeroEmpleados);
                            Console.WriteLine("telefono del empleado: {0}", telefono);
                            Console.WriteLine("el pago que resirve a la semana: {0}", pago);
                            Console.WriteLine("semenas que trabajo el empleado: {0}", semanas);
                            Console.WriteLine("total de pago que resive el empleado: {0}", pago * semanas);
                            Console.WriteLine("Presione enter para continuar");
                            Console.ReadKey();
                            Console.Clear();

                        } while (true);
                    }
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine("Fin del Listado de Datos");
                    Console.Write("Presione enter para Continuar...");
                    Console.ReadKey();
                }
                catch (IOException e)
                {
                    Console.WriteLine("Mensaje del error: {0}", e.Message);
                    Console.WriteLine("Ruta: {0}", e.StackTrace);
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Mensaje del error: {0}", e.Message);
                    Console.WriteLine("Ruta: {0}", e.StackTrace);
                }
                finally
                {
                    if (br != null) br.Close();
                    Console.WriteLine("Presiona enter para volver al menu");
                    Console.ReadKey();
                }

            }

            ~datos()
            {
                Console.WriteLine("Se vacio la memoria de {0}", NombreA);
            }
        }


        static void Main(string[] args)
        {
            char opcion = ' ';
            char respuesta = ' ';
            string nombre = null;

            datos Data = new datos();

            do
            {
                try
                {
                    Console.WriteLine("a)Guardar los datos del empleado en un archivo\nb)leer archivo del empleado\nc)salir");
                    Console.Write("Elije una opcion: ");
                    opcion = char.Parse(Console.ReadLine().ToLower());
                    switch (opcion)
                    {
                        case 'a':
                            try
                            {
                                Console.Write("Nombre del archivo: ");
                                nombre = Console.ReadLine();
                                if (File.Exists(nombre))
                                {
                                    Console.WriteLine("Desea sobreescribir el archivo (s/n): ");
                                    respuesta = char.Parse(Console.ReadLine().ToLower());
                                }
                                if (respuesta == 's')
                                {
                                    Data.creararchivo(nombre);

                                }
                            }
                            catch (IOException e)//excepcion
                            {
                                Console.WriteLine("\nError : " + e.Message);

                                Console.WriteLine("\nRuta : " + e.StackTrace);
                            }
                            break;
                        case 'b':
                            Console.Write("Nombre del archivo: ");
                            nombre = Console.ReadLine();
                            Data.leerarchivo(nombre);
                            break;
                        case 'c':
                            Console.Write("Presione enter para salir");
                            Console.ReadKey();
                            break;
                        default:
                            Console.Write("Opcion no valida");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine("Mensaje del error: {0}", e.Message);
                    Console.WriteLine("Ruta: {0}", e.StackTrace);
                    Console.ReadKey();
                }
                Console.Clear();
            } while (opcion != 'c');


        }
    }
}
