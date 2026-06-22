using System;

namespace UrbanRoutingEngine.Models
{
    public class Node
    {
        public int Id { get; }
        public double X { get; }
        public double Y { get; }

        public Node(int id, double x, double y)
        {
            Id = id;
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"Node({Id})";
        }
    }
}