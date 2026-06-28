# Folder Structure

```code
UrbanRoutingEngine/
├── Program.cs          <- entry point only (demo/menu logic)
├── Models/
│   ├── Node.cs          <- represents an intersection
│   └── Edge.cs          <- represents a road connection
├── Graph.cs             <- the network itself (adjacency list)
├── Algorithms/
│   ├── Dijkstra.cs
│   ├── Reachability.cs
│   └── ArticulationPoints.cs
└── Data/
    ├── nodes.csv
    └── edges.csv
```

### Models/

The **Models/** folder only contains the basic data. A **Node** and an **Edge** just store information about the graph. This keeps things simple and follows the single responsibility principle. A **Node** represents an intersection, A **Edge** represents a road.

### Graph.cs

**Graph.cs** is kept separate from the algorithms that work on the graph. This makes the project easier to understand and maintain. For example, we don't put Dijkstra's algorithm inside the Node class. Each algorithm has its own class, which also makes it easier to test and explain each algorithm separately.

### Data/

The **Data/** folder contains the CSV files used by the project. Keeping the files inside the project means anyone can run the program without having to search for or download the data separately. It also matches the requirement that the submission should include the dataset files.

## `Node.cs`

* `{ get; }` makes the Node read-only after it is created, so its ID and location cannot accidentally change.
* `Constructor` with all values makes sure every Node is created correctly and avoids incomplete or incorrect Nodes.
* double for **`X`** and **`Y`** is used because coordinates can have decimal values and are needed for distance calculations.
* `ToString()` makes debugging easier by showing something simple like **Node(7)** instead of a long class name.
* No `List<Edge>` in Node keeps the design simple. The Graph already stores the connections, so there is no need to store them twice.

Overall: The Node class is kept simple, safe, and focused only on storing node information. The Graph handles the connections between nodes.

## `Edge.cs`

* `Source` and `Target` are int IDs instead of Node objects. This keeps Edge simple and matches the CSV data directly. The Graph can find the actual Node when needed.
* Both `distance` and `travel time` are stored because the route can be optimized by distance, time, or a combination of both.
* No automatic Weight property is used. The algorithm decides whether distance or travel time should be used as the weight. This keeps the design flexible.
* `Speed limit` is also stored even though it is used to calculate travel time. It can be useful if we need to recalculate travel times later with different assumptions.
* The `Edge` is directed, meaning it currently represents a connection from Source → Target. Later, we need to decide whether roads should also work in the opposite direction.

Overall: The Edge class stores the important road information while keeping the design flexible. The Graph handles the connections, and the routing algorithm decides which metric to optimize.

## `Graph.cs`

* `Dictionary<int, List<Edge>>` is used because it is more flexible than an array. It works even if node IDs are not continuous or don't start from 0.
* `AddEdge` creates the reverse edge automatically, so roads are treated as two-way. The algorithms don't need to worry about direction.
* `GetNeighbors` returns an empty list when a node has no connections. This prevents the program from crashing and makes the graph safer to use.
* `GetNode` and GetAllNodeIds give the algorithms the information they need without exposing the Graph's internal data. This is called encapsulation.
* Private fields such as `_adjacencyList` and `_nodes` are kept hidden so other parts of the program cannot directly change the Graph's internal data.
* Tarjan's algorithm needs extra care because every road is stored in both directions. During DFS, we must make sure that simply going back along the same road isn't incorrectly treated as finding a new connection.

Overall: The Graph class manages all nodes and their connections. It keeps the data protected, makes roads two-way automatically, and gives the algorithms simple methods to access what they need.

## `Dijkstra.cs`

* Returns `(path, totalCost)` → Gives both the shortest route and its cost, so Program.cs can display the actual path without recalculating.
* `useTravelTime` boolean → Lets the same Dijkstra algorithm work with either distance or travel time, avoiding duplicate methods.
* `PriorityQueue<int, double>` → Uses a min-heap to efficiently find the next closest node, giving Dijkstra O((V + E) log V) performance.
* `visited.Contains(current)` → Handles duplicate/stale entries in the priority queue using lazy deletion, avoiding costly priority-queue updates.
* Early exit at destination → Stops once the destination is dequeued because its shortest distance is finalized, improving performance.
* previous dictionary + reconstruction → Stores each node's predecessor so the algorithm can rebuild the actual shortest path, not just its cost.