import csv
import math
import random
from pathlib import Path

SCRIPT_DIR = Path(__file__).resolve().parent



# You can change these values to generate different dataset sizes
NUMBER_OF_NODES = 50000
SIDE_CLUSTER_SIZE = 8     # how many nodes go into the side cluster
RANDOM_SEED = 42          # keep this fixed so results are repeatable
 
SPEED_LIMIT_OPTIONS = [30, 50, 90]  # km/h


def distance_between(node_a, node_b, positions):
    x1, y1 = positions[node_a]
    x2, y2 = positions[node_b]
    return math.sqrt((x1 - x2) ** 2 + (y1 - y2) ** 2)


def main():

    random.seed(RANDOM_SEED)
 
    # Step 1: create node positions
    # Instead of placing nodes at fully random positions (which tends
    # to leave empty gaps and create isolated clusters), we place them
    # on a grid with a small random "jitter". This spreads nodes out
    # evenly across the map, like real intersections in a city grid,
    # while still looking natural instead of perfectly straight.
    positions = {}
    grid_size = math.ceil(math.sqrt(NUMBER_OF_NODES))
    spacing = 10 / grid_size
 
    grid_cells = [(row, col) for row in range(grid_size) for col in range(grid_size)]
    random.shuffle(grid_cells)
 
    for node_id in range(NUMBER_OF_NODES):
        row, col = grid_cells[node_id]
        base_x = col * spacing + spacing / 2
        base_y = row * spacing + spacing / 2
        jitter_x = random.uniform(-spacing * 0.3, spacing * 0.3)
        jitter_y = random.uniform(-spacing * 0.3, spacing * 0.3)
        x = round(base_x + jitter_x, 2)
        y = round(base_y + jitter_y, 2)
        positions[node_id] = (x, y)

    # Step 2: connect every node to the network (spanning tree)
    # Real roads mostly connect nearby intersections, not ones on
    # opposite sides of the city. So instead of picking a random
    # already-connected node, we connect each new node to its
    # NEAREST already-connected node. This is what makes the map
    # look like a real road layout instead of a tangled mess.
    all_nodes = list(range(NUMBER_OF_NODES))
    random.shuffle(all_nodes)
 
    edges = []  # list of (source, target) pairs
    connected_nodes = [all_nodes[0]]
    remaining_nodes = all_nodes[1:]
 
    for node in remaining_nodes:
        nearest_node = None
        nearest_distance = None
        for existing_node in connected_nodes:
            d = distance_between(node, existing_node, positions)
            if nearest_distance is None or d < nearest_distance:
                nearest_distance = d
                nearest_node = existing_node
 
        edges.append((node, nearest_node))
        connected_nodes.append(node)

    # Step 3: add extra edges so every node connects to its nearby
    # neighbours (not just the single nearest one from the spanning
    # tree). This is what stops the map from looking like separate
    # clusters - every node gets 2-3 local connections, like a real
    # street grid where each intersection touches several roads.
    NEIGHBOURS_PER_NODE = 3
 
    for node in all_nodes:
        others = [n for n in all_nodes if n != node]
        others_sorted_by_distance = sorted(
            others, key=lambda n: distance_between(node, n, positions)
        )
        nearest_few = others_sorted_by_distance[:NEIGHBOURS_PER_NODE]
 
        for other in nearest_few:
            edge_already_exists = (node, other) in edges or (other, node) in edges
            if not edge_already_exists:
                edges.append((node, other))


    # Step 4: create a side cluster connected by only ONE bridge edge.
    # Pick a random "anchor" node, then choose its nearest neighbours
    # to form the cluster, so the side cluster is grouped together in
    # space (like a small suburb) instead of scattered randomly.
    anchor_node = random.choice(all_nodes)
    nodes_by_distance_to_anchor = sorted(
        all_nodes, key=lambda n: distance_between(n, anchor_node, positions)
    )
    side_cluster_nodes = nodes_by_distance_to_anchor[:SIDE_CLUSTER_SIZE]
    main_nodes = [n for n in all_nodes if n not in side_cluster_nodes]
 
    # Remove any edges that accidentally connect the side cluster to
    # the main network in more than one place
    cleaned_edges = []
    for (a, b) in edges:
        a_in_side = a in side_cluster_nodes
        b_in_side = b in side_cluster_nodes
        both_in_side = a_in_side and b_in_side
        both_in_main = (not a_in_side) and (not b_in_side)
 
        if both_in_side or both_in_main:
            cleaned_edges.append((a, b))
        # if the edge crosses between side and main, we skip it here
        # and add exactly one bridge edge back in below
 
    # Add exactly one bridge edge connecting the two groups.
    # Pick the closest pair of nodes between the two groups so the
    # bridge looks like a real connecting road, not a random long line.
    bridge_node_main = None
    bridge_node_side = None
    bridge_distance = None
    for m in main_nodes:
        for s in side_cluster_nodes:
            d = distance_between(m, s, positions)
            if bridge_distance is None or d < bridge_distance:
                bridge_distance = d
                bridge_node_main = m
                bridge_node_side = s
 
    cleaned_edges.append((bridge_node_main, bridge_node_side))
 
    edges = cleaned_edges
 
    print("Bottleneck node to expect:", bridge_node_main)
    print("Total nodes:", NUMBER_OF_NODES)
    print("Total edges:", len(edges))
 
    # Step 5 + 6: calculate attributes and save to CSV files
    with open(SCRIPT_DIR / f"nodes{NUMBER_OF_NODES}.csv", "w", newline="") as file:
        writer = csv.writer(file)
        writer.writerow(["id", "x", "y"])
        for node_id in range(NUMBER_OF_NODES):
            x, y = positions[node_id]
            writer.writerow([node_id, x, y])
 
    with open(SCRIPT_DIR / f"edges{NUMBER_OF_NODES}.csv", "w", newline="") as file:
        writer = csv.writer(file)
        writer.writerow(["source", "target", "distance_km", "travel_time_min", "speed_limit_kmh"])
        for (source, target) in edges:
            distance_km = round(distance_between(source, target, positions), 2)
            speed_limit_kmh = random.choice(SPEED_LIMIT_OPTIONS)
            travel_time_min = round((distance_km / speed_limit_kmh) * 60, 2)
            writer.writerow([source, target, distance_km, travel_time_min, speed_limit_kmh])
 
    print("Saved nodes.csv and edges.csv")

if __name__ == "__main__":
    main()