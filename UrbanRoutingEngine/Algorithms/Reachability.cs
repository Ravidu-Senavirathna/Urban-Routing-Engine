using System;
using System.Collections.Generic;
using System.Text;
using UrbanRoutingEngine.Models;

namespace UrbanRoutingEngine.Algorithms
{
    public class Reachability
    {
        public static ReachabilityResult FindReachableNodes(
            Graph graph,
            int startId,
            double budget,
            bool useTravelTime,
            HashSet<string> blockedRoads)
        {
            if (blockedRoads == null)
            {
                blockedRoads = new HashSet<string>();
            }

            var distances = new Dictionary<int, double>();
            var visited = new HashSet<int>();

            foreach (var nodeId in graph.GetAllNodeIds())
            {
                distances[nodeId] = double.PositiveInfinity;
            }
            distances[startId] = 0;

            var priorityQueue = new PriorityQueue<int, double>();
            priorityQueue.Enqueue(startId, 0);

            while (priorityQueue.Count > 0)
            {
                int current = priorityQueue.Dequeue();

                if (visited.Contains(current))
                {
                    continue;
                }
                visited.Add(current);

                // Do not expand past this node if it's already over budget -
                // anything further from here would only be even more expensive.
                if (distances[current] > budget)
                {
                    continue;
                }

                foreach (var edge in graph.GetNeighbors(current))
                {
                    string roadKey = Dijkstra.MakeRoadKey(edge.Source, edge.Target);

                    if (blockedRoads.Contains(roadKey))
                    {
                        continue;
                    }

                    double weight;
                    if (useTravelTime)
                    {
                        weight = edge.TravelTimeMin;
                    }
                    else
                    {
                        weight = edge.DistanceKm;
                    }

                    double newDistance = distances[current] + weight;

                    if (newDistance < distances[edge.Target])
                    {
                        distances[edge.Target] = newDistance;
                        priorityQueue.Enqueue(edge.Target, newDistance);
                    }
                }
            }

            // Collect every node whose final distance is within the budget
            var reachableNodeIds = new List<int>();
            var finalDistances = new Dictionary<int, double>();

            foreach (var nodeId in graph.GetAllNodeIds())
            {
                if (distances[nodeId] <= budget)
                {
                    reachableNodeIds.Add(nodeId);
                    finalDistances[nodeId] = distances[nodeId];
                }
            }

            return new ReachabilityResult(reachableNodeIds, finalDistances);
        }
    }
}