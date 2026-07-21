using System;
using System.Collections.Generic;
using System.Text;

namespace UrbanRoutingEngine.Algorithms
{
    public class Bottlenecks
    {
        public static BottleneckResult FindArticulationPointsAndBridges(Graph graph)
        {
            var discoveryTime = new Dictionary<int, int>();
            var lowLink = new Dictionary<int, int>();
            var parent = new Dictionary<int, int>();
            var visited = new HashSet<int>();
            var articulationPoints = new HashSet<int>();
            var bridges = new List<Bridge>();
            int timer = 0;

            List<int> allNodeIds = graph.GetAllNodeIds();

            foreach (int nodeId in allNodeIds)
            {
                parent[nodeId] = -1;
            }

            foreach (int nodeId in allNodeIds)
            {
                if (visited.Contains(nodeId) == false)
                {
                    Explore(graph, nodeId, ref timer, visited, discoveryTime, lowLink, parent, articulationPoints, bridges);
                }
            }

            List<int> articulationList = new List<int>(articulationPoints);
            return new BottleneckResult(articulationList, bridges);
        }

        private static void Explore(
            Graph graph, int current, ref int timer,
            HashSet<int> visited, Dictionary<int, int> discoveryTime, Dictionary<int, int> lowLink,
            Dictionary<int, int> parent, HashSet<int> articulationPoints, List<Bridge> bridges)
        {
            visited.Add(current);
            discoveryTime[current] = timer;
            lowLink[current] = timer;
            timer = timer + 1;

            int childCount = 0;

            foreach (var edge in graph.GetNeighbors(current))
            {
                int neighbor = edge.Target;

                if (neighbor == parent[current])
                {
                    continue;
                }

                if (visited.Contains(neighbor))
                {
                    if (discoveryTime[neighbor] < lowLink[current])
                    {
                        lowLink[current] = discoveryTime[neighbor];
                    }
                }
                else
                {
                    parent[neighbor] = current;
                    childCount = childCount + 1;

                    Explore(graph, neighbor, ref timer, visited, discoveryTime, lowLink, parent, articulationPoints, bridges);

                    if (lowLink[neighbor] < lowLink[current])
                    {
                        lowLink[current] = lowLink[neighbor];
                    }

                    if (parent[current] != -1 && lowLink[neighbor] >= discoveryTime[current])
                    {
                        articulationPoints.Add(current);
                    }

                    if (lowLink[neighbor] > discoveryTime[current])
                    {
                        bridges.Add(new Bridge(current, neighbor));
                    }
                }
            }

            if (parent[current] == -1 && childCount > 1)
            {
                articulationPoints.Add(current);
            }
        }
    }
}
