using System;
using System.Collections.Generic;
using System.Text;
using UrbanRoutingEngine.Models;

namespace UrbanRoutingEngine.Algorithms
{
    public class Connectivity
    {
        public static bool IsFullyConnected(Graph graph)
        {
            List<int> allNodeIds = graph.GetAllNodeIds();

            if (allNodeIds.Count == 0)
            {
                return true; // an empty graph has nothing disconnected
            }

            // Start a plain BFS from any node - the first one in the list
            int startId = allNodeIds[0];

            HashSet<int> visited = new HashSet<int>();
            Queue<int> queue = new Queue<int>();

            visited.Add(startId);
            queue.Enqueue(startId);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                foreach (var edge in graph.GetNeighbors(current))
                {
                    if (visited.Contains(edge.Target) == false)
                    {
                        visited.Add(edge.Target);
                        queue.Enqueue(edge.Target);
                    }
                }
            }

            // If every node was visited, the network is fully connected
            return visited.Count == allNodeIds.Count;
        }
    }
}