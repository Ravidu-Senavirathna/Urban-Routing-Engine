import csv
import math
import random


NUMBER_OF_NODES = 25
EXTRA_EDGES = 35          # extra edges added on top of the spanning tree
SIDE_CLUSTER_SIZE = 4     # how many nodes go into the side cluster
RANDOM_SEED = 42          # keep this fixed so results are repeatable
 
SPEED_LIMIT_OPTIONS = [30, 50, 90]  # km/h


def distance_between(node_a, node_b, positions):
    x1, y1 = positions[node_a]
    x2, y2 = positions[node_b]
    return math.sqrt((x1 - x2) ** 2 + (y1 - y2) ** 2)


def main():

    random.seed(RANDOM_SEED)
 
    # Step 1: create node positions
    positions = {}
    for node_id in range(NUMBER_OF_NODES):
        x = round(random.uniform(0, 10), 2)
        y = round(random.uniform(0, 10), 2)
        positions[node_id] = (x, y)

    # Step 2: connect every node to the network (spanning tree)
    # We keep a list of nodes already connected, and one by one
    # attach a new node to a random node that is already connected.
    all_nodes = list(range(NUMBER_OF_NODES))
    random.shuffle(all_nodes)
 
    edges = []  # list of (source, target) pairs
    connected_nodes = [all_nodes[0]]
    remaining_nodes = all_nodes[1:]
 
    for node in remaining_nodes:
        random_existing_node = random.choice(connected_nodes)
        edges.append((node, random_existing_node))
        connected_nodes.append(node)

    # Step 3: add some extra random edges for realism
    added = 0
    tries = 0
    while added < EXTRA_EDGES and tries < EXTRA_EDGES * 10:
        tries += 1
        a = random.choice(all_nodes)
        b = random.choice(all_nodes)
 
        if a == b:
            continue
 
        edge_already_exists = (a, b) in edges or (b, a) in edges
        if edge_already_exists:
            continue
 
        edges.append((a, b))
        added += 1


    # Step 4: create a side cluster connected by only ONE bridge edge
    side_cluster_nodes = all_nodes[:SIDE_CLUSTER_SIZE]
    main_nodes = all_nodes[SIDE_CLUSTER_SIZE:]
 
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

    # Add exactly one bridge edge connecting the two groups
    bridge_node_main = random.choice(main_nodes)
    bridge_node_side = random.choice(side_cluster_nodes)
    cleaned_edges.append((bridge_node_main, bridge_node_side))
 
    edges = cleaned_edges
 
    print("Bottleneck node to expect:", bridge_node_main)
    print("Total nodes:", NUMBER_OF_NODES)
    print("Total edges:", len(edges))


    # Step 5 + 6: calculate attributes and save to CSV files
    with open("nodes.csv", "w", newline="") as file:
        writer = csv.writer(file)
        writer.writerow(["id", "x", "y"])
        for node_id in range(NUMBER_OF_NODES):
            x, y = positions[node_id]
            writer.writerow([node_id, x, y])


    with open("edges.csv", "w", newline="") as file:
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