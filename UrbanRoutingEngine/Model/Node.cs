using System;

namespace UrbanRoutingEngine.Models
{
    public class Node
    {
        public int Id { get; }
        public double X { get; }
        public double Y { get; }
        public string Name { get; }

        public Node(int id, double x, double y, string name)
        {
            Id = id;
            X = x;
            Y = y;
            Name = name;
        }

        public override string ToString()
        {
            return Name + " (" + Id + ")";
        }
    }
}