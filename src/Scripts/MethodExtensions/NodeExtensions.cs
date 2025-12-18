using System.Collections.Generic;
using Godot;

namespace SilentNight.Scripts.MethodExtensions;

public static class NodeExtensions
{
    public static Node2D GetNearest(this List<Node2D> nodes, Node2D referenceNode)
    {
        Node2D nearestNode = null;
        float shortestDistance = float.MaxValue;

        foreach (var node in nodes)
        {
            float distance = referenceNode.Position.DistanceTo(node.Position);
            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestNode = node;
            }
        }

        return nearestNode;
    }
}