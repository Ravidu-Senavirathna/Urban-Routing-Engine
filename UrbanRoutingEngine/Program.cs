using UrbanRoutingEngine;
using UrbanRoutingEngine.Algorithms;

Graph graph = null;
HashSet<string> blockedRoads = new HashSet<string>();

bool running = true;

while (running)
{
    ConsoleMenu.PrintMenu();
    string choice = Console.ReadLine();
    Console.WriteLine();

    if (choice == "1")
    {
        graph = ConsoleMenu.LoadNetwork();
    }
    else if (choice == "2")
    {
        graph = ConsoleMenu.ManualAddCitiesAndRoads(graph);
    }
    else if (choice == "3")
    {
        Console.WriteLine("Manual remove/reconnect - not implemented yet.");
    }
    else if (choice == "4")
    {
        if (ConsoleMenu.GraphIsLoaded(graph))
        {
            ConsoleMenu.BlockOrUnblockRoad(graph, blockedRoads);
        }
    }
    else if (choice == "5")
    {
        if (ConsoleMenu.GraphIsLoaded(graph))
        {
            ConsoleMenu.ShowSummary(graph);
        }
    }
    else if (choice == "6")
    {
        if (ConsoleMenu.GraphIsLoaded(graph))
        {
            ConsoleMenu.RunShortestPath(graph, blockedRoads);
        }
    }
    else if (choice == "7")
    {
        if (ConsoleMenu.GraphIsLoaded(graph))
        {
            ConsoleMenu.RunReachability(graph, blockedRoads);
        }
    }
    else if (choice == "8")
    {
        if (ConsoleMenu.GraphIsLoaded(graph))
        {
            ConsoleMenu.RunConnectivityCheck(graph);
        }
    }
    else if (choice == "9")
    {
        if (ConsoleMenu.GraphIsLoaded(graph))
        {
            ConsoleMenu.RunBottleneckDetection(graph);
        }
    }
    else if (choice == "10")
    {
        PerformanceTest.RunAllSizes();
    }
    else if (choice == "11")
    {
        if (ConsoleMenu.GraphIsLoaded(graph))
        {
            ConsoleMenu.ShowNetworkTables(graph, blockedRoads);
        }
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