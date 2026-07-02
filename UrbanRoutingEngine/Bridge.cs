using System;
using System.Collections.Generic;
using System.Text;

namespace UrbanRoutingEngine
{
    public class Bridge
    {
        public int NodeA;
        public int NodeB;

        public Bridge(int nodeA, int nodeB)
        {
            NodeA = nodeA;
            NodeB = nodeB;
        }

        public override string ToString()
        {
            return "Bridge(" + NodeA + " - " + NodeB + ")";
        }
    }
}