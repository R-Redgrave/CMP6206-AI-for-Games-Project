using UnityEngine;
using System.Collections.Generic;

/* https://www.youtube.com/watch?v=-L-WgKMFuhE
https://www.youtube.com/watch?v=mZfyt03LDH4
https://github.com/SebLague/Pathfinding/blob/master/Episode%2003%20-%20astar/Assets/Scripts/Pathfinding.cs
https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/mathf/abs
https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/mathf/min
https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/transform/position */

// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/iteration-statements

public class Pathfinding : MonoBehaviour
{
    public PathfindingGrid grid;
    public Transform seeker;
    public Transform target;

    void Start()
    {
        //FindPath(seeker.position, target.position);
    }

    public void FindPath(Vector3 startPosition, Vector3 targetPosition)
    {
        grid.path = null;

        Node startNode = grid.NodeFromWorldPoint(startPosition);
        Node targetNode = grid.NodeFromWorldPoint(targetPosition);

        if (!startNode.walkable || !targetNode.walkable)
        {
            return;
        }

        List<Node> openNodes = new List<Node>();
        List<Node> closedNodes = new List<Node>();

        startNode.gCost = 0;

        openNodes.Add(startNode);

        while (openNodes.Count > 0)
        {
            Node currentNode = openNodes[0];

            foreach (Node node in openNodes)
            {
                if (node.fCost < currentNode.fCost)
                {
                    currentNode = node;
                }
            }

            openNodes.Remove(currentNode);
            closedNodes.Add(currentNode);

            if (currentNode == targetNode)
            {
                RetracePath(startNode, targetNode);
                return;
            }

            foreach (Node neighbour in grid.GetNeighbours(currentNode))
            {
                if (!neighbour.walkable || closedNodes.Contains(neighbour))
                {
                    continue;
                }

                int movementCost = currentNode.gCost
                    + GetDistance(currentNode, neighbour);

                if (movementCost < neighbour.gCost
                    || !openNodes.Contains(neighbour))
                {
                    neighbour.gCost = movementCost;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openNodes.Contains(neighbour))
                    {
                        openNodes.Add(neighbour);
                    }
                }
            }
        }
    }

    void RetracePath(Node startNode, Node targetNode)
    {
        List<Node> path = new List<Node>();

        Node currentNode = targetNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.parent;
        }

        path.Reverse();

        grid.path = path;
    }

    int GetDistance(Node a, Node b)
    {
        int x = Mathf.Abs(a.gridX - b.gridX);
        int y = Mathf.Abs(a.gridY - b.gridY);

        int diagonal = Mathf.Min(x, y);
        int straight = Mathf.Abs(x - y);

        return diagonal * 14 + straight * 10;
    }
}