namespace AdjacencyListExample
{
    internal class Program
    {
        private static void Main()
        {
            // Unweighted
            Dictionary<string, List<string>> unweightedGraph = new()
            {
                {
                    "A",
                    new List<string> { "B", "C" }
                },
                {
                    "B",
                    new List<string> { "A", "C", "D" }
                },
                {
                    "C",
                    new List<string> { "A", "B", "D" }
                },
                {
                    "D",
                    new List<string> { "B", "C" }
                },
            };

            Console.WriteLine("Unweighted:\n");
            foreach (KeyValuePair<string, List<string>> node in unweightedGraph)
            {
                Console.Write($"{node.Key}: ");
                foreach (string edge in node.Value)
                {
                    Console.Write($"{edge} ");
                }
                Console.WriteLine("\n");
            }

            // Weighted
            Dictionary<string, List<KeyValuePair<string, int>>> weightedGraph = new()
            {
                {
                    "A",
                    new List<KeyValuePair<string, int>> { new("B", 1), new("C", 4) }
                },
                {
                    "B",
                    new List<KeyValuePair<string, int>> { new("A", 1), new("C", 2), new("D", 5) }
                },
                {
                    "C",
                    new List<KeyValuePair<string, int>> { new("A", 4), new("B", 2), new("D", 1) }
                },
                {
                    "D",
                    new List<KeyValuePair<string, int>> { new("B", 5), new("C", 1) }
                },
            };

            Console.WriteLine("Weighted:\n");
            foreach (KeyValuePair<string, List<KeyValuePair<string, int>>> node in weightedGraph)
            {
                Console.Write($"{node.Key}: ");
                foreach (KeyValuePair<string, int> edge in node.Value)
                {
                    Console.Write($"{edge.Key} ({edge.Value}) ");
                }
                Console.WriteLine("\n");
            }

            // Directed
            Dictionary<string, List<string>> directedGraph = new()
            {
                {
                    "A",
                    new List<string> { "B", "C" }
                },
                {
                    "B",
                    new List<string> { "C" }
                },
                {
                    "C",
                    new List<string> { "D" }
                },
                { "D", new List<string>() },
            };

            Console.WriteLine("Directional:\n");
            foreach (KeyValuePair<string, List<string>> node in directedGraph)
            {
                Console.Write($"{node.Key}: ");
                foreach (string edge in node.Value)
                {
                    Console.Write($"{edge} ");
                }
                Console.WriteLine("\n");
            }
        }
    }
}

