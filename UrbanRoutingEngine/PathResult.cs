using System;
using System.Collections.Generic;
using System.Text;

namespace UrbanRoutingEngine
{
    public class PathResult
    {
        public List<int> Path;
        public double TotalCost;

        public PathResult(List<int> path, double totalCost)
        {
            Path = path;
            TotalCost = totalCost;
        }
    }
}