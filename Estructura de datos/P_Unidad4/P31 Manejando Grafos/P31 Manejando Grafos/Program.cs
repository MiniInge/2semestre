using System;//este
using System.Collections.Generic;//este
using System.Linq;//este
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static P31_Manejando_Grafos.Program;

namespace P31_Manejando_Grafos
{

    internal class Program
    {
        public class Node//Creacion de la clase Node
        {
            public string Ciudad { get; set; }//Nodo
            public List<Camino> Caminos { get; set; }//Arista
            public Node()//Creacion del constructor
            {
                Caminos = new List<Camino>();
            }
        }
        public struct Camino
        {//Nodo creado para poder navegar entre los nodos y las aristas respectivas
            public Node Node { get; set; }
            public int Distancia { get; set; }
        }
        public class Ruta
        {
            public List<Node> Nodes { get; set; }
            public int Totaldistancia { get; set; }
            public Ruta()//Constructor de ruta
            {
                Nodes = new List<Node>();
                Totaldistancia = 0;
            }
        }
        static void Main(string[] args)
        {

            //Creacion de los vertices
            Node NodeA = new Node() { Ciudad = "California" };
            Node NodeB = new Node() { Ciudad = "Kansas" };
            Node NodeC = new Node() { Ciudad = "Philadelphia" };
            Node NodeD = new Node() { Ciudad = "Miami" };
            //Creacion de las distancias que hay entre cada ciudad

            Console.WriteLine("Agregue las rutas:\n");
            Ponerdistancia(NodeA, NodeB);
            Ponerdistancia(NodeA, NodeC);
            Ponerdistancia(NodeA, NodeD);
            Ponerdistancia(NodeB, NodeD);
            Ponerdistancia(NodeB, NodeC);
            Ponerdistancia(NodeB, NodeA);
            Ponerdistancia(NodeC, NodeD);
            Ponerdistancia(NodeC, NodeA);
            Ponerdistancia(NodeC, NodeB);
            Ponerdistancia(NodeD, NodeB);
            Ponerdistancia(NodeD, NodeA);
            Ponerdistancia(NodeD, NodeC);
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("RUTAS:\n");
            List<Node> grafo = new List<Node>() { NodeA, NodeB, NodeC, NodeD };//Creacion de la lista que contiene los vectores
            var algoritmo = new Algoritmo(grafo, 5, NodeA);
            algoritmo.Correr();
            Console.WriteLine(algoritmo.Tomatodaslasrutas);
            Console.WriteLine("\nPresiona enter para sali...");

            Console.ReadKey();
        }
        static void Ponerdistancia(Node ori, Node des)//Metodo que agregara las distancias.
        {
            Console.Write("Ingrese la distancia entre la ciudad de {0} y {1}:", ori.Ciudad, des.Ciudad);
            int distancia = int.Parse(Console.ReadLine());
            ori.Caminos.Add(new Camino()
            {
                Node = des,
                Distancia = distancia
            });
        }
        public class Algoritmo
        {
            private List<Node> _grafo { get; set; }
            private int _n;//Rutas aleatorias
                           //Indica donde inicia todo el grafo
            private Node _origen { get; set; }
            private List<Ruta> _solucion { get; set; }//Indica las rutas evaluadas
            public string Tomatodaslasrutas
            {
                get
                {
                    string resultado = "";
                    foreach (var ruta in _solucion)
                    {
                        foreach (var node in ruta.Nodes)
                        {
                            resultado += node.Ciudad + ",";
                        }
                        resultado += "" + ruta.Totaldistancia + "\n";
                    }
                    return resultado;
                }
            }

            public Algoritmo(List<Node> grafo, int n, Node origen)//constructor de la clase Algoritmo
            {
                _grafo = grafo;
                _n = n;
                _origen = origen;
            }
            public void Correr()//Metodo en donde nos va a mostrar todas las soluciones posibles
            {
                _solucion = new List<Ruta>();
                for (int i = 0; i < _n; i++)
                {
                    _solucion.Add(Generada());
                }
                _solucion = _solucion.OrderBy(d =>d.Totaldistancia).ToList();
            }
            private Ruta Generada()//Se generan las rutas
            {
                var sol = new Ruta();
                sol.Nodes.Add(_origen);
                Node Current = _origen;
                for (int i = 0; i < _grafo.Count - 1; i++)
                {
                    Node next = null;
                    do
                    {
                        next = NextNode(Current);
                    } while (sol.Nodes.Contains(next));
                    sol.Nodes.Add(next);
                    sol.Totaldistancia += Current.Caminos.Where(d =>d.Node.Ciudad == next.Ciudad).First().Distancia;
                    Current = next;
                }
                sol.Nodes.Add(_origen);
                return sol;//Regresa el valor mas optimo segun la ruta tomada
            }
            private Node NextNode(Node Current)
            {
                int nextNode = new Random().Next(0, _grafo.Count - 1);
                return Current.Caminos[nextNode].Node;
            }
        }
    }
}