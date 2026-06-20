import csv
import matplotlib.pyplot as plt
 
NODES_FILE = "nodes.csv"
EDGES_FILE = "edges.csv"


def load_nodes(filename):
    positions = {}
    with open(filename, newline="") as file:
        reader = csv.DictReader(file)
        for row in reader:
            node_id = int(row["id"])
            x = float(row["x"])
            y = float(row["y"])
            positions[node_id] = (x, y)
    return positions

def load_edges(filename):
    edges = []
    with open(filename, newline="") as file:
        reader = csv.DictReader(file)
        for row in reader:
            source = int(row["source"])
            target = int(row["target"])
            edges.append((source, target))
    return edges

def main():
    pass



if __name__ == "__main__":
    main()