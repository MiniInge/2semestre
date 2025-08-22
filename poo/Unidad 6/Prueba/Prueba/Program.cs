using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba
{
    internal class Program
    {
        class archivoBinarioVet
        {
            //declaración de flujos
            BinaryWriter bw = null;
            BinaryReader br = null;

            //campos
            string NombreArch;
            string Nombre;
            string Raza;
            string Color;
            short Edad = 0;
            string Padecimiento;
            short diasHosptalizado = 0;
            float CostoXDia = 0;
                
            public void CrearArchivo(string Archivo)
            {
                NombreArch = Archivo;
                char resp;// variable local método

                try
                {
                    //creación del lflujo para escribir datos al archivo
                    bw = new BinaryWriter(new FileStream(Archivo, FileMode.Create, FileAccess.Write));

                    //captura de datos
                    do
                    {
                        Console.Clear();
                        Console.WriteLine("-------Ingrese los datos de su mascota-------");
                        Console.Write("Nombre Mascota: ");
                        Nombre = Console.ReadLine();
                        Console.Write("Raza: ");
                        Raza = Console.ReadLine();
                        Console.Write("Nombre Color: ");
                        Color = Console.ReadLine();
                        Console.Write("Edad (en años): ");
                        Edad = Int16.Parse(Console.ReadLine());
                        Console.Write("Padecimiento: ");
                        Padecimiento = Console.ReadLine();
                        Console.Write("Días Hospitalizado: ");
                        diasHosptalizado = Int16.Parse(Console.ReadLine());
                        Console.Write("Costo por día: ");
                        CostoXDia = float.Parse(Console.ReadLine());
                        //escribir campos en archivo
                        bw.Write(Nombre);
                        bw.Write(Raza);
                        bw.Write(Color);
                        bw.Write(Edad);
                        bw.Write(Padecimiento);
                        bw.Write(diasHosptalizado);
                        bw.Write(CostoXDia);
                        Console.WriteLine("\n\n Desea realizar otro registro? (s/n)");
                        resp = char.Parse(Console.ReadLine().ToLower());
                    } while (resp == 's');
                }
                catch (IOException es)
                {
                    Console.WriteLine("\nError : " + es.Message);
                    Console.WriteLine("\nRuta : " + es.StackTrace);
                }
                catch (FormatException es)
                {
                    Console.WriteLine("\nError : " + es.Message);
                    Console.WriteLine("\nRuta : " + es.StackTrace);
                }
                finally
                {
                    if (bw != null) bw.Close();
                    Console.WriteLine("\nPresione <enter> para terminar la escritura de datos y regresar al menú");
                }
            }

            public void MostrarArchivo(string Archivo)
            {
                NombreArch = Archivo;
                try
                {
                    //verificar si existe el archivo
                    if (File.Exists(Archivo))
                    {
                        //creacion dflujo para leer datos del archivo
                        br = new BinaryReader(new FileStream(Archivo, FileMode.Open, FileAccess.Read));
                        //desplegar datos en pantalla
                        Console.Clear();
                        do
                        {
                            //lectura de registros mientras no llegue al final del archivo
                            Nombre = br.ReadString();
                            Raza = br.ReadString();
                            Color = br.ReadString();
                            Edad = br.ReadInt16();
                            Padecimiento = br.ReadString();
                            diasHosptalizado = br.ReadInt16();
                            CostoXDia = br.ReadSingle();
                            //mostrar datos en pantalla
                            Console.WriteLine("Nombre: " + Nombre);
                            Console.WriteLine("Raza: " + Raza);
                            Console.WriteLine("Color: " + Color);
                            Console.WriteLine("Edad: " + Edad);
                            Console.WriteLine("Días Hospitalizado: " + diasHosptalizado);
                            Console.WriteLine("Costo díario: " + CostoXDia);
                            Console.WriteLine("COSTO TOTAL: {0:c}\n", diasHosptalizado * CostoXDia);
                        } while (true);
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("\n Ek Archivo" + Archivo + " No existe ene el disco!!");
                        Console.Write("\nPresione <enter> para continuar");
                        Console.ReadKey();
                    }
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine("\n\nFin del Listado de Mascotas");
                    Console.Write("\nPresione <enter> para Continuar...");
                    Console.ReadKey();
                }
                catch (IOException es)
                {
                    Console.WriteLine("\nError : " + es.Message);
                    Console.WriteLine("\nRuta : " + es.StackTrace);
                }
                catch (FormatException es)
                {
                    Console.WriteLine("\nError : " + es.Message);
                    Console.WriteLine("\nRuta : " + es.StackTrace);
                }
                finally
                {
                    if (br != null) br.Close();
                    Console.WriteLine("\nPresione <enter> para terminar la lectura de datos y regresar al menú");
                }


            }
            ~archivoBinarioVet()
            {
                Console.WriteLine("\n Memoria liberada Archivo Binario: " + this.NombreArch);
            }
        }

        static void Main(string[] args)
        {
            //declaracion variables auxiliares
            string arch = null;
            char menu = ' ';
            char resp = 's';

            //creación del objeto 
            archivoBinarioVet A1 = new archivoBinarioVet();
            //menú de opciones 
            do
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("\n*** ARCHIVO BINARIO VETERIANARIA***");
                    Console.WriteLine("a) Crear Archivo.");
                    Console.WriteLine("b) Leer Archivo.");
                    Console.WriteLine("c) Salida del Programa.");
                    Console.Write("\n Ingrese la opción deseada: ");
                    menu = char.Parse(Console.ReadLine().ToLower());

                    switch (menu)
                    {
                        case 'a':
                            //bloque de escritura
                            try
                            {
                                //captura nombre archivo 
                                Console.Write("Ingresa el nombre del archivo a Crear: ");
                                arch = Console.ReadLine();

                                //verifica si existe el archivo

                                if (File.Exists(arch))
                                {
                                    Console.WriteLine("El archivo ya existe...");
                                    Console.Write("\n\t Desea sobre escribirlo??(s/n)");
                                    resp = char.Parse(Console.ReadLine().ToLower());
                                }
                                if (resp == 's')
                                {
                                    A1.CrearArchivo(arch);
                                }
                            }
                            catch (FormatException es)
                            {
                                Console.WriteLine("\nError : " + es.Message);
                                Console.WriteLine("\nRuta : " + es.StackTrace);
                            }
                            catch (IOException es)
                            {
                                Console.WriteLine("\nError : " + es.Message);
                                Console.WriteLine("\nRuta : " + es.StackTrace);
                            }
                            break;

                        case 'b':
                            try
                            {
                                //capturar nombre archivo
                                Console.Write("\n Alimenta el Nombre del Archivo que deseas Leer: ");
                                arch = Console.ReadLine();
                                A1.MostrarArchivo(arch);
                            }
                            catch (FormatException es)
                            {
                                Console.WriteLine("\nError : " + es.Message);
                                Console.WriteLine("\nRuta : " + es.StackTrace);
                            }
                            catch (IOException es)
                            {
                                Console.WriteLine("\nError : " + es.Message);
                                Console.WriteLine("\nRuta : " + es.StackTrace);
                            }
                            break;

                        case 'c':
                            Console.WriteLine("\n Presione <enter> para salir del Programa");
                            Console.ReadKey();
                            break;

                        default:
                            Console.WriteLine("\n Por favor introduzca una opción válida");
                            Console.WriteLine("\nPresione cuaqluier tecla para regresar al menú...");
                            break;
                    }

                }
                catch (FormatException es)
                {
                    Console.WriteLine("\nError : " + es.Message);
                    Console.WriteLine("\nRuta : " + es.StackTrace);
                    Console.ReadKey();
                }
            } while (menu != 'c');
        }

    }
}
