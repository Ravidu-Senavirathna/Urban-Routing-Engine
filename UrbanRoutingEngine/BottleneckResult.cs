using System;
using System.Collections.Generic;
using System.Text;

namespace UrbanRoutingEngine
{
    public class BottleneckResult
    {
        public List<int> ArticulationPoints;
        public List<Bridge> Bridges;

        public BottleneckResult(List<int> articulationPoints, List<Bridge> bridges)
        {
            ArticulationPoints = articulationPoints;
            Bridges = bridges;
        }
    }
}
