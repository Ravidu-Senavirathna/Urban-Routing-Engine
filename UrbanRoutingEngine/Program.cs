using UrbanRoutingEngine;

var graph = Graph.LoadFromCsv("Data/nodes.csv", "Data/edges.csv");

Console.WriteLine($"Loaded {graph.NodeCount} nodes.");

foreach (var edge in graph.GetNeighbors(0))
{
    Console.WriteLine(edge);
}