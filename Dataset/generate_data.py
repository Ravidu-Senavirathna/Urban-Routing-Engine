import csv
import math
import random


NUMBER_OF_NODES = 25
EXTRA_EDGES = 35          # extra edges added on top of the spanning tree
SIDE_CLUSTER_SIZE = 4     # how many nodes go into the side cluster
RANDOM_SEED = 42          # keep this fixed so results are repeatable
 
SPEED_LIMIT_OPTIONS = [30, 50, 90]  # km/h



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
 

if __name__ == "__main__":
    main()