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
                parent[nodeId] = -1; // -1 means "no parent" (this node hasn't been reached yet)
            }

            // Run DFS from every node, in case the graph has separate
            // disconnected pieces (for a connected graph, this only
            // actually runs once, from the first node)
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
                    continue; // skip going straight back the way we came
                }

                if (visited.Contains(neighbor))
                {
                    // Already visited - this is a "back edge" to an ancestor.
                    // It means there IS another way back to earlier in the
                    // network, so update our low-link if this is lower.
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

                    // After fully exploring the neighbor, pull its low-link
                    // up into ours, if it found something reaching further back
                    if (lowLink[neighbor] < lowLink[current])
                    {
                        lowLink[current] = lowLink[neighbor];
                    }

                    // Articulation point rule (for a non-root node):
                    // if the neighbor's best low-link is NOT earlier than us,
                    // the neighbor's only way back to the rest of the graph
                    // is through this node.
                    if (parent[current] != -1 && lowLink[neighbor] >= discoveryTime[current])
                    {
                        articulationPoints.Add(current);
                    }

                    // Bridge rule: if the neighbor's low-link is STRICTLY
                    // later than us, there is no back path at all except
                    // this exact edge - so this edge is a bridge.
                    if (lowLink[neighbor] > discoveryTime[current])
                    {
                        bridges.Add(new Bridge(current, neighbor));
                    }
                }
            }

            // Root node special case: the starting node of the DFS has no
            // parent, so the rule above never applies to it. Instead, a root
            // is an articulation point only if it has MORE THAN ONE separate
            // branch of the DFS tree - meaning removing it would split its
            // children into separate disconnected groups.
            if (parent[current] == -1 && childCount > 1)
            {
                articulationPoints.Add(current);
            }
        }
    }
}
