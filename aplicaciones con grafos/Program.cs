using aplicaciones_con_grafos;
using System;

namespace GraphApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            Grafo graph = new Grafo();

            // Add vertices
            graph.AddVertex(1);
            graph.AddVertex(2);
            graph.AddVertex(3);
            graph.AddVertex(4);
            graph.AddVertex(5);

            // Add edges
            graph.AddEdge(1, 2);
            graph.AddEdge(1, 3);
            graph.AddEdge(2, 4);
            graph.AddEdge(3, 5);

            // Traverse graph
            graph.BFS(1);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
