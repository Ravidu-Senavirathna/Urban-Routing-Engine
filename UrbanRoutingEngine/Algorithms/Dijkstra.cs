using System;
using System.Collections.Generic;
using System.Text;

using UrbanRoutingEngine.Models;

namespace UrbanRoutingEngine.Algorithms
{
    public class Dijkstra
    {
        public static PathResult FindShortestPath(
            Graph graph,
            int startId,
            int endId,
            bool useTravelTime,
            HashSet<string> blockedRoads)
        {
            if (blockedRoads == null)
            {
                blockedRoads = new HashSet<string>();
            }

            var distances = new Dictionary<int, double>();
            var previous = new Dictionary<int, int>();
            var visited = new HashSet<int>();

            foreach (var nodeId in graph.GetAllNodeIds())
            {
                distances[nodeId] = double.PositiveInfinity;
                previous[nodeId] = -1; // -1 means "no previous node yet"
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

                if (current == endId)
                {
                    break;
                }

                foreach (var edge in graph.GetNeighbors(current))
                {
                    string roadKey = MakeRoadKey(edge.Source, edge.Target);

                    if (blockedRoads.Contains(roadKey))
                    {
                        continue; // this road is blocked, skip it entirely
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
                        previous[edge.Target] = current;
                        priorityQueue.Enqueue(edge.Target, newDistance);
                    }
                }
            }

            var path = new List<int>();
            int step = endId;

            while (step != -1)
            {
                path.Insert(0, step);
                step = previous[step];
            }

            if (path.Count == 0 || path[0] != startId)
            {
                return new PathResult(new List<int>(), double.PositiveInfinity);
            }

            return new PathResult(path, distances[endId]);
        }

        // Turns a road between two nodes into one consistent text key,
        // e.g. MakeRoadKey(10, 5) and MakeRoadKey(5, 10) both return "5-10".
        // This is how blocking a road works correctly in both directions.
        public static string MakeRoadKey(int nodeA, int nodeB)
        {
            int smaller = Math.Min(nodeA, nodeB);
            int larger = Math.Max(nodeA, nodeB);
            return smaller + "-" + larger;
        }
    }
}