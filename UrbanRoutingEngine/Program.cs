using UrbanRoutingEngine;
using UrbanRoutingEngine.Algorithms;

var graph = Graph.LoadFromCsv("Data/nodes.csv", "Data/edges.csv");

Console.WriteLine($"Loaded {graph.NodeCount} nodes.");

var (path, cost) = Dijkstra.FindShortestPath(graph, 0, 10);
Console.WriteLine($"Path: {string.Join(" -> ", path)}");
Console.WriteLine($"Total distance: {cost}km");