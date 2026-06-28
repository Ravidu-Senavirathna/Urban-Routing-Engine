import csv
import os
import matplotlib.pyplot as plt

# Get the folder where this Python file is located
BASE_DIR = os.path.dirname(os.path.abspath(__file__))

NODES_FILE = os.path.join(BASE_DIR, "nodes.csv")
EDGES_FILE = os.path.join(BASE_DIR, "edges.csv")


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

    # ==========================================
    # ENTER YOUR PATH HERE
    # ==========================================

    path = [0, 3, 45, 6, 49, 5, 10]

    # ==========================================

    positions = load_nodes(NODES_FILE)
    edges = load_edges(EDGES_FILE)

    # ------------------------------------------
    # Check that every consecutive pair exists
    # ------------------------------------------

    edge_set = set(edges)

    print("\nChecking path...")

    valid_path = True

    for i in range(len(path) - 1):

        source = path[i]
        target = path[i + 1]

        if (source, target) in edge_set:
            print(f"✓ {source} -> {target}")

        else:
            print(f"✗ {source} -> {target} DOES NOT EXIST")
            valid_path = False

    print()

    if not valid_path:
        print("WARNING: The supplied path contains missing edges.")
        print("Only edges that actually exist in the graph will be highlighted.\n")

    # ------------------------------------------
    # Create set of valid path edges
    # ------------------------------------------

    path_edges = set()

    for i in range(len(path) - 1):

        source = path[i]
        target = path[i + 1]

        if (source, target) in edge_set:
            path_edges.add((source, target))

    # ------------------------------------------
    # Draw graph
    # ------------------------------------------

    plt.figure(figsize=(9, 9))

    # Draw edges
    for source, target in edges:

        x1, y1 = positions[source]
        x2, y2 = positions[target]

        if (source, target) in path_edges:

            # Highlight shortest path
            plt.plot(
                [x1, x2],
                [y1, y2],
                color="red",
                linewidth=4,
                zorder=2
            )

        else:

            # Normal edges
            plt.plot(
                [x1, x2],
                [y1, y2],
                color="lightgray",
                linewidth=1,
                zorder=1
            )

    # ------------------------------------------
    # Draw nodes
    # ------------------------------------------

    path_nodes = set(path)

    for node_id, (x, y) in positions.items():

        if node_id in path_nodes:

            plt.scatter(
                x,
                y,
                color="red",
                s=180,
                zorder=3
            )

        else:

            plt.scatter(
                x,
                y,
                color="steelblue",
                s=120,
                zorder=2
            )

        # Node ID
        plt.text(
            x,
            y,
            str(node_id),
            fontsize=8,
            ha="center",
            va="center",
            color="white",
            fontweight="bold",
            zorder=4
        )

    # ------------------------------------------
    # Formatting
    # ------------------------------------------

    plt.title("Road Network with Shortest Path")
    plt.xlabel("x")
    plt.ylabel("y")

    plt.gca().set_aspect("equal")

    plt.tight_layout()

    plt.show()


if __name__ == "__main__":
    main()
