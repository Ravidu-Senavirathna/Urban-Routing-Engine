using System;
using System.Collections.Generic;
using System.Text;

using UrbanRoutingEngine.Models;

namespace UrbanRoutingEngine.Algorithms
{
    public class Dijkstra
    {
        public static (List<int> path, double totalCost) 
            FindShortestPath(
                Graph graph, 
                int startId, 
                int endId, 
                bool useTravelTime = false
            )

        {
            // distances[nodeId] = the shortest known cost from startId to nodeId so far
            var distances = new Dictionary<int, double>();

            // previous[nodeId] = the node we came from on the shortest path so far
            // (this is how we reconstruct the actual path at the end, not just the cost)
            var previous = new Dictionary<int, int?>();

            var visited = new HashSet<int>();

            // Start every node at "infinity" (unknown/unreached),
            // except the start node itself, which costs 0 to reach.
            foreach (var nodeId in graph.GetAllNodeIds())
            {
                distances[nodeId] = double.PositiveInfinity;
                previous[nodeId] = null;
            }
            distances[startId] = 0;

            // Priority queue: always process the closest unvisited node next.
            // C#'s built-in PriorityQueue<TElement, TPriority> does exactly this.
            var priorityQueue = new PriorityQueue<int, double>();
            priorityQueue.Enqueue(startId, 0);

            while (priorityQueue.Count > 0)
            {
                int current = priorityQueue.Dequeue();

                if (visited.Contains(current))
                    continue; // already finalized this node's shortest distance, skip

                visited.Add(current);

                if (current == endId)
                    break; // reached the destination, no need to explore further

                foreach (var edge in graph.GetNeighbors(current))
                {
                    double weight = useTravelTime ? edge.TravelTimeMin : edge.DistanceKm;
                    double newDistance = distances[current] + weight;

                    if (newDistance < distances[edge.Target])
                    {
                        distances[edge.Target] = newDistance;
                        previous[edge.Target] = current;
                        priorityQueue.Enqueue(edge.Target, newDistance);
                    }
                }
            }

            // Reconstruct the path by walking backwards from endId to startId
            var path = new List<int>();
            int? step = endId;

            while (step != null)
            {
                path.Insert(0, step.Value);
                step = previous[step.Value];
            }

            // If the path doesn't actually start at startId, no path exists
            if (path.Count == 0 || path[0] != startId)
            {
                return (new List<int>(), double.PositiveInfinity);
            }

            return (path, distances[endId]);
        }
    }
}