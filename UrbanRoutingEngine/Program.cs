using UrbanRoutingEngine;
using UrbanRoutingEngine.Algorithms;

Graph graph = Graph.LoadFromCsv("Data/nodes.csv", "Data/edges.csv");

Console.WriteLine("Loaded " + graph.NodeCount + " nodes.");

HashSet<string> blockedRoads = new HashSet<string>();

PathResult result = Dijkstra.FindShortestPath(graph, 0, 10, true, blockedRoads);

Console.WriteLine("Path: " + string.Join(", ", result.Path));
Console.WriteLine("Total distance: " + result.TotalCost.ToString("F2") + "km");



ReachabilityResult reach = Reachability.FindReachableNodes(graph, 0, 20.0, true, null);

Console.WriteLine("Nodes reachable within 10km of node 0:");
foreach (var nodeId in reach.ReachableNodeIds)
{
    Console.WriteLine("  Node " + nodeId + " - " + reach.DistanceToEachNode[nodeId].ToString("F2") + "km");
}


bool connected = Connectivity.IsFullyConnected(graph);
Console.WriteLine("Network fully connected: " + connected);




BottleneckResult bottlenecks = Bottlenecks.FindArticulationPointsAndBridges(graph);

Console.WriteLine("Articulation points (critical cities):");
foreach (int nodeId in bottlenecks.ArticulationPoints)
{
    Console.WriteLine("  Node " + nodeId);
}

Console.WriteLine("Bridges (critical roads):");
foreach (Bridge bridge in bottlenecks.Bridges)
{
    Console.WriteLine("  " + bridge.ToString());
}



PerformanceTest.RunAllSizes();