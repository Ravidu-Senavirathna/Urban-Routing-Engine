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

        public void AddEdge(Edge edge)
        {
            // Forward direction: source -> target
            _adjacencyList[edge.Source].Add(edge);

            // Reverse direction: target -> source, so roads work both ways.
            // We create a second Edge object with source/target swapped,
            // but the SAME distance/time/speed data - it's the same road,
            // just usable from either end.
            var reverseEdge = new Edge(
                edge.Target,
                edge.Source,
                edge.DistanceKm,
                edge.TravelTimeMin,
                edge.SpeedLimitKmh
            );
            _adjacencyList[edge.Target].Add(reverseEdge);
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

                graph.AddNode(new Node(id, x, y));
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

                graph.AddEdge(new Edge(source, target, distanceKm, travelTimeMin, speedLimitKmh));
            }

            return graph;
        }
    }
}