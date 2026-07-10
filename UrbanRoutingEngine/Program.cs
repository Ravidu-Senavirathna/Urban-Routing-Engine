using UrbanRoutingEngine;
using UrbanRoutingEngine.Algorithms;
using UrbanRoutingEngine.Models;

// These need to stay alive across the whole menu loop, so they're
// declared here at the top, not inside any single menu option.
Graph graph = null;
HashSet<string> blockedRoads = new HashSet<string>();

bool running = true;

while (running)
{
    PrintMenu();
    string choice = Console.ReadLine();
    Console.WriteLine();

    if (choice == "1")
    {
        graph = LoadNetwork();
    }
    else if (choice == "2")
    {
        graph = ManualAddCitiesAndRoads(graph);
    }
    else if (choice == "3")
    {
        Console.WriteLine("Manual remove/reconnect - not implemented yet.");
    }
    else if (choice == "4")
    {
        if (GraphIsLoaded(graph))
        {
            BlockOrUnblockRoad(graph, blockedRoads);
        }
    }
    else if (choice == "5")
    {
        if (GraphIsLoaded(graph))
        {
            ShowSummary(graph);
        }
    }
    else if (choice == "6")
    {
        if (GraphIsLoaded(graph))
        {
            RunShortestPath(graph, blockedRoads);
        }
    }
    else if (choice == "7")
    {
        if (GraphIsLoaded(graph))
        {
            RunReachability(graph, blockedRoads);
        }
    }
    else if (choice == "8")
    {
        if (GraphIsLoaded(graph))
        {
            RunConnectivityCheck(graph);
        }
    }
    else if (choice == "9")
    {
        if (GraphIsLoaded(graph))
        {
            RunBottleneckDetection(graph);
        }
    }
    else if (choice == "10")
    {
        PerformanceTest.RunAllSizes();
    }
    else if (choice == "0")
    {
        running = false;
    }
    else
    {
        Console.WriteLine("Invalid choice, please try again.");
    }

    Console.WriteLine();
}

Console.WriteLine("Goodbye.");


// ---------- Menu display ----------

void PrintMenu()
{
    Console.WriteLine("=== Urban Routing Engine ===");
    Console.WriteLine("1. Add cities and roads using CSV files");
    Console.WriteLine("2. Manually add cities and roads");
    Console.WriteLine("3. Manually remove and reconnect roads and cities");
    Console.WriteLine("4. Manually block or unblock a road");
    Console.WriteLine("5. Show network summary");
    Console.WriteLine("6. Find shortest path");
    Console.WriteLine("7. Find nodes reachable within a travel budget");
    Console.WriteLine("8. Check if the whole network is connected");
    Console.WriteLine("9. Find critical nodes/roads (bottlenecks)");
    Console.WriteLine("10. Run performance test");
    Console.WriteLine("0. Exit");
    Console.Write("Choose an option: ");
}


// ---------- Helper: check a graph is loaded before using it ----------

bool GraphIsLoaded(Graph graph)
{
    if (graph == null)
    {
        Console.WriteLine("No network loaded yet. Choose option 1 first.");
        return false;
    }
    return true;
}


// ---------- Option 1: Load network ----------

Graph LoadNetwork()
{
    Console.WriteLine("Choose dataset size:");
    Console.WriteLine("1) 25 nodes   2) 50 nodes   3) 100 nodes   4) 500 nodes");
    string sizeChoice = Console.ReadLine();

    string size;
    if (sizeChoice == "1")
    {
        size = "25";
    }
    else if (sizeChoice == "2")
    {
        size = "50";
    }
    else if (sizeChoice == "3")
    {
        size = "100";
    }
    else if (sizeChoice == "4")
    {
        size = "500";
    }
    else
    {
        Console.WriteLine("Invalid choice, defaulting to 50.");
        size = "50";
    }

    string nodesPath = "Data/nodes" + size + ".csv";
    string edgesPath = "Data/edges" + size + ".csv";

    Graph loadedGraph = Graph.LoadFromCsv(nodesPath, edgesPath);
    Console.WriteLine("Loaded " + loadedGraph.NodeCount + " nodes.");
    return loadedGraph;
}


// ---------- Option 4: Block/unblock a road ----------

void BlockOrUnblockRoad(Graph graph, HashSet<string> blockedRoads)
{
    int nodeA = ReadInt("Enter the first node ID: ");
    int nodeB = ReadInt("Enter the second node ID: ");

    if (NodeExists(graph, nodeA) == false)
    {
        return;
    }
    if (NodeExists(graph, nodeB) == false)
    {
        return;
    }

    string roadKey = Dijkstra.MakeRoadKey(nodeA, nodeB);
    string labelA = NodeLabel(graph, nodeA);
    string labelB = NodeLabel(graph, nodeB);

    if (blockedRoads.Contains(roadKey))
    {
        blockedRoads.Remove(roadKey);
        Console.WriteLine("Road " + labelA + " - " + labelB + " is now UNBLOCKED.");
    }
    else
    {
        blockedRoads.Add(roadKey);
        Console.WriteLine("Road " + labelA + " - " + labelB + " is now BLOCKED.");
    }
}


// ---------- Option 5: Network summary ----------

void ShowSummary(Graph graph)
{
    List<int> allNodeIds = graph.GetAllNodeIds();

    int totalEdgeEntries = 0;
    foreach (int nodeId in allNodeIds)
    {
        totalEdgeEntries = totalEdgeEntries + graph.GetNeighbors(nodeId).Count;
    }

    // Every road is stored twice internally (once per direction),
    // so divide by 2 to get the real number of roads.
    int realRoadCount = totalEdgeEntries / 2;

    Console.WriteLine("Nodes: " + graph.NodeCount);
    Console.WriteLine("Roads: " + graph.RoadCount);
}


// ---------- Option 6: Shortest path ----------

void RunShortestPath(Graph graph, HashSet<string> blockedRoads)
{
    int startId = ReadInt("Enter start node ID: ");
    int endId = ReadInt("Enter destination node ID: ");

    if (NodeExists(graph, startId) == false)
    {
        return;
    }
    if (NodeExists(graph, endId) == false)
    {
        return;
    }

    PathResult result = Dijkstra.FindShortestPath(graph, startId, endId, false, blockedRoads);

    if (result.Path.Count == 0)
    {
        Console.WriteLine("No path found.");
    }
    else
    {
        List<string> pathLabels = new List<string>();
        foreach (int nodeId in result.Path)
        {
            pathLabels.Add(NodeLabel(graph, nodeId));
        }

        Console.WriteLine("Path: " + string.Join(" -> ", pathLabels));
        Console.WriteLine("Total distance: " + result.TotalCost.ToString("F2") + "km");
    }
}


// ---------- Option 7: Reachability ----------

void RunReachability(Graph graph, HashSet<string> blockedRoads)
{
    int startId = ReadInt("Enter start node ID: ");

    if (NodeExists(graph, startId) == false)
    {
        return;
    }

    Console.WriteLine("Choose budget type:");
    Console.WriteLine("1) Distance (km)   2) Travel time (minutes)");
    string metricChoice = Console.ReadLine();

    bool useTravelTime = (metricChoice == "2");
    string unitLabel;
    if (useTravelTime)
    {
        unitLabel = "min";
    }
    else
    {
        unitLabel = "km";
    }

    double budget = ReadDouble("Enter travel budget (" + unitLabel + "): ");

    ReachabilityResult result = Reachability.FindReachableNodes(graph, startId, budget, useTravelTime, blockedRoads);

    Console.WriteLine("Nodes reachable within " + budget + unitLabel + ":");
    foreach (int nodeId in result.ReachableNodeIds)
    {
        Console.WriteLine("  " + NodeLabel(graph, nodeId) + " - " + result.DistanceToEachNode[nodeId].ToString("F2") + unitLabel);
    }
}


// ---------- Option 8: Connectivity ----------

void RunConnectivityCheck(Graph graph)
{
    bool connected = Connectivity.IsFullyConnected(graph);
    Console.WriteLine("Network fully connected: " + connected);
}


// ---------- Option 9: Bottleneck detection ----------

void RunBottleneckDetection(Graph graph)
{
    BottleneckResult result = Bottlenecks.FindArticulationPointsAndBridges(graph);

    Console.WriteLine("Articulation points (critical cities):");
    foreach (int nodeId in result.ArticulationPoints)
    {
        Console.WriteLine("  " + NodeLabel(graph, nodeId));
    }

    Console.WriteLine("Bridges (critical roads):");
    foreach (Bridge bridge in result.Bridges)
    {
        string labelA = NodeLabel(graph, bridge.NodeA);
        string labelB = NodeLabel(graph, bridge.NodeB);
        Console.WriteLine("  Bridge(" + labelA + " - " + labelB + ")");
    }
}


// ---------- Input helpers ----------

int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        int value;
        bool success = int.TryParse(input, out value);
        if (success)
        {
            return value;
        }
        Console.WriteLine("Please enter a valid whole number.");
    }
}

double ReadDouble(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        double value;
        bool success = double.TryParse(input, out value);
        if (success)
        {
            return value;
        }
        Console.WriteLine("Please enter a valid number.");
    }
}

bool NodeExists(Graph graph, int nodeId)
{
    bool exists = graph.GetAllNodeIds().Contains(nodeId);
    if (exists == false)
    {
        Console.WriteLine("City " + nodeId + " does not exist in the network.");
    }
    return exists;
}



Graph ManualAddCitiesAndRoads(Graph graph)
{
    if (graph == null)
    {
        graph = new Graph();
        Console.WriteLine("No network was loaded, so a new empty network was created.");
    }

    bool addingMore = true;

    while (addingMore)
    {
        Console.WriteLine("1) Add a city   2) Add a road   3) Done");
        string choice = Console.ReadLine();

        if (choice == "1")
        {
            AddCity(graph);
        }
        else if (choice == "2")
        {
            AddRoad(graph);
        }
        else if (choice == "3")
        {
            addingMore = false;
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }

    return graph;
}

void AddCity(Graph graph)
{
    int id = ReadInt("Enter new city ID: ");

    if (graph.GetAllNodeIds().Contains(id))
    {
        Console.WriteLine("A city with that ID already exists. Choose a different ID.");
        return;
    }

    Console.Write("Enter city name: ");
    string name = Console.ReadLine();

    double x = ReadDouble("Enter X coordinate: ");
    double y = ReadDouble("Enter Y coordinate: ");

    graph.AddNode(new Node(id, x, y, name));
    Console.WriteLine("City " + id + " (" + name + ") added.");
}

void AddRoad(Graph graph)
{
    int source = ReadInt("Enter start city ID: ");
    int target = ReadInt("Enter end city ID: ");

    if (NodeExists(graph, source) == false)
    {
        return;
    }
    if (NodeExists(graph, target) == false)
    {
        return;
    }

    double distanceKm = ReadDouble("Enter distance (km): ");
    int speedLimitKmh = ReadInt("Enter speed limit (km/h): ");
    double travelTimeMin = (distanceKm / speedLimitKmh) * 60;

    Console.WriteLine("1) Two-way (both directions)   2) One-way (start to end only)");
    string directionChoice = Console.ReadLine();
    bool bothWays = (directionChoice != "2");

    graph.AddEdge(new Edge(source, target, distanceKm, travelTimeMin, speedLimitKmh), bothWays);

    string labelSource = NodeLabel(graph, source);
    string labelTarget = NodeLabel(graph, target);

    if (bothWays)
    {
        Console.WriteLine("Road " + labelSource + " - " + labelTarget + " added (both directions).");
    }
    else
    {
        Console.WriteLine("Road " + labelSource + " -> " + labelTarget + " added (one direction only).");
    }
}


string NodeLabel(Graph graph, int nodeId)
{
    return graph.GetNode(nodeId).ToString();
}