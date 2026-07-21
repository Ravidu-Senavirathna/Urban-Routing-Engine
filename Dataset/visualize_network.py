import csv
import os
import matplotlib.pyplot as plt
 
# Get the folder where this Python file is located
BASE_DIR = os.path.dirname(os.path.abspath(__file__))

NODES_FILE = os.path.join(BASE_DIR, "nodes500.csv")
EDGES_FILE = os.path.join(BASE_DIR, "edges500.csv")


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
    positions = load_nodes(NODES_FILE)
    edges = load_edges(EDGES_FILE)
 
    plt.figure(figsize=(9, 9))
 
    # Draw edges first, so nodes sit on top of them
    for (source, target) in edges:
        x1, y1 = positions[source]
        x2, y2 = positions[target]
        plt.plot([x1, x2], [y1, y2], color="gray", linewidth=1, zorder=1)
 
    # Draw nodes
    for node_id, (x, y) in positions.items():
        plt.scatter(x, y, color="steelblue", s=120, zorder=2)
        plt.text(x, y, str(node_id), fontsize=8, ha="center", va="center",
                  color="white", zorder=3)
 
    plt.title("Road Network Map")
    plt.xlabel("x")
    plt.ylabel("y")
    plt.gca().set_aspect("equal")
    plt.tight_layout()
    plt.show()
    print("Saved network_map.png")

if __name__ == "__main__":
    main()