using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using UrbanRoutingEngine.Models;

namespace UrbanRoutingEngine.Algorithms
{
    public class PerformanceTest
    {
        private const int REPEAT_COUNT = 1000;

        public static void RunAllSizes()
        {
            int[] sizesToTest = { 25, 50, 100, 500 };

            Console.WriteLine("Size | Memory (KB) | Dijkstra (ms) | Reachability (ms) | Connectivity (ms) | Bottlenecks (ms)");
            Console.WriteLine("-------------------------------------------------------------------------------------------");

            foreach (int size in sizesToTest)
            {
                string nodesPath = "Data/nodes" + size + ".csv";
                string edgesPath = "Data/edges" + size + ".csv";

                long memoryBytes = MeasureGraphMemoryBytes(nodesPath, edgesPath);
                double memoryKb = memoryBytes / 1024.0;

                Graph graph = Graph.LoadFromCsv(nodesPath, edgesPath);

                double dijkstraTime = TimeDijkstra(graph);
                double reachabilityTime = TimeReachability(graph);
                double connectivityTime = TimeConnectivity(graph);
                double bottlenecksTime = TimeBottlenecks(graph);

                Console.WriteLine(
                    size + " | " +
                    memoryKb.ToString("F2") + " | " +
                    dijkstraTime.ToString("F4") + " | " +
                    reachabilityTime.ToString("F4") + " | " +
                    connectivityTime.ToString("F4") + " | " +
                    bottlenecksTime.ToString("F4")
                );
            }
        }

        private static double TimeDijkstra(Graph graph)
        {
            List<int> allNodeIds = graph.GetAllNodeIds();
            int startId = allNodeIds[0];
            int endId = allNodeIds[allNodeIds.Count - 1];

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            for (int i = 0; i < REPEAT_COUNT; i++)
            {
                Dijkstra.FindShortestPath(graph, startId, endId, false, null);
            }

            stopwatch.Stop();
            return stopwatch.Elapsed.TotalMilliseconds / REPEAT_COUNT;
        }

        private static double TimeReachability(Graph graph)
        {
            List<int> allNodeIds = graph.GetAllNodeIds();
            int startId = allNodeIds[0];

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            for (int i = 0; i < REPEAT_COUNT; i++)
            {
                Reachability.FindReachableNodes(graph, startId, 10.0, false, null);
            }

            stopwatch.Stop();
            return stopwatch.Elapsed.TotalMilliseconds / REPEAT_COUNT;
        }

        private static double TimeConnectivity(Graph graph)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            for (int i = 0; i < REPEAT_COUNT; i++)
            {
                Connectivity.IsFullyConnected(graph);
            }

            stopwatch.Stop();
            return stopwatch.Elapsed.TotalMilliseconds / REPEAT_COUNT;
        }

        private static double TimeBottlenecks(Graph graph)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            for (int i = 0; i < REPEAT_COUNT; i++)
            {
                Bottlenecks.FindArticulationPointsAndBridges(graph);
            }

            stopwatch.Stop();
            return stopwatch.Elapsed.TotalMilliseconds / REPEAT_COUNT;
        }

        private static long MeasureGraphMemoryBytes(string nodesPath, string edgesPath)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            long memoryBefore = GC.GetTotalMemory(true);

            Graph graph = Graph.LoadFromCsv(nodesPath, edgesPath);

            long memoryAfter = GC.GetTotalMemory(true);

            GC.KeepAlive(graph);

            return memoryAfter - memoryBefore;
        }
    }
}