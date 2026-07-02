using System;
using System.Collections.Generic;
using System.Text;

namespace UrbanRoutingEngine
{
    public class ReachabilityResult
    {
        public List<int> ReachableNodeIds;
        public Dictionary<int, double> DistanceToEachNode;

        public ReachabilityResult(List<int> reachableNodeIds, Dictionary<int, double> distanceToEachNode)
        {
            ReachableNodeIds = reachableNodeIds;
            DistanceToEachNode = distanceToEachNode;
        }
    }
}