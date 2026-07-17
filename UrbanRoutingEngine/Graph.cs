using System;

using UrbanRoutingEngine.Models;

namespace UrbanRoutingEngine
{
    public class Graph
    {
        // The adjacency list itself:
        // each node ID maps to a list of edges leaving that node
        private readonly Dictionary<int, List<Edge>> _adjacencyList;

        // Keep the actual Node objects too, so we can look up
        // coordinates (needed later for A* comparison / distance checks)
        private readonly Dictionary<int, Node> _nodes;

        private int _roadCount = 0;

        public int RoadCount => _roadCount;

        public Graph()
        {
            _adjacencyList = new Dictionary<int, List<Edge>>();
            _nodes = new Dictionary<int, Node>();
        }

        public void AddNode(Node node)
        {
            _nodes[node.Id] = node;

            // make sure every node has an (initially empty) edge list,
            // even if it has no connections yet
            if (!_adjacencyList.ContainsKey(node.Id))
            {
                _adjacencyList[node.Id] = new List<Edge>();
            }
        }

        public void AddEdge(Edge edge, bool bothWays)
        {
            // Forward direction: source -> target (always happens)
            _adjacencyList[edge.Source].Add(edge);
            _roadCount++;

            if (bothWays)
            {
                // Reverse direction: target -> source, so the road works both ways.
                var reverseEdge = new Edge(
                    edge.Target,
                    edge.Source,
                    edge.DistanceKm,
                    edge.TravelTimeMin,
                    edge.SpeedLimitKmh
                );
                _adjacencyList[edge.Target].Add(reverseEdge);
            }
            // If bothWays is false, we skip creating the reverse edge entirely -
            // the road only appears in the Source's neighbour list, so it can
            // only ever be travelled from Source to Target, never back.
        }

        public List<Edge> GetNeighbors(int nodeId)
        {
            return _adjacencyList.TryGetValue(nodeId, out var edges)
                ? edges
                : new List<Edge>();
        }

        public Node GetNode(int nodeId)
        {
            return _nodes[nodeId];
        }

        public List<int> GetAllNodeIds()
        {
            List<int> ids = new List<int>();
            foreach (int id in _nodes.Keys)
            {
                ids.Add(id);
            }
            return ids;
        }

        public int NodeCount => _nodes.Count;

        // --- Loading, now living directly on Graph ---
        // Static because it builds and returns a brand new Graph,
        // rather than operating on an existing instance (you call
        // Graph.LoadFromCsv(...), not someGraph.LoadFromCsv(...))
        public static Graph LoadFromCsv(string nodesFilePath, string edgesFilePath)
        {
            var graph = new Graph();

            var nodeLines = File.ReadAllLines(nodesFilePath);
            for (int i = 1; i < nodeLines.Length; i++)
            {
                var parts = nodeLines[i].Split(',');

                int id = int.Parse(parts[0]);
                double x = double.Parse(parts[1]);
                double y = double.Parse(parts[2]);
                string name = "City " + id;

                graph.AddNode(new Node(id, x, y, name));
            }

            var edgeLines = File.ReadAllLines(edgesFilePath);
            for (int i = 1; i < edgeLines.Length; i++)
            {
                var parts = edgeLines[i].Split(',');

                int source = int.Parse(parts[0]);
                int target = int.Parse(parts[1]);
                double distanceKm = double.Parse(parts[2]);
                double travelTimeMin = double.Parse(parts[3]);
                int speedLimitKmh = int.Parse(parts[4]);

                graph.AddEdge(new Edge(source, target, distanceKm, travelTimeMin, speedLimitKmh), true);
            }

            return graph;
        }
        public bool HasReverseRoad(int source, int target)
        {
            foreach (Edge candidate in GetNeighbors(target))
            {
                if (candidate.Target == source)
                {
                    return true;
                }
            }
            return false;
        }
    }
}