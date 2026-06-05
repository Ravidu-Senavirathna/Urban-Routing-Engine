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




if __name__ == "__main__":
    main()