using UnityEngine;
using System.Collections.Generic;

public class PathfindingGrid : MonoBehaviour
{

    public LayerMask unwalkable; // LayerMask identifies obstcle layers.
    public Vector2 gridWorldSize; // Determins grid coverage.
    public float nodeRadius; // Determind size of nodes.

    Node[,] grid; // 2-dimensional arry storing nodes.
    float nodeDiameter;
    int gridSizeX, gridSizeY; // Calculates how many nodes fit across the grid.

    public List<Node> path;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void Awake()
    {
        nodeDiameter = nodeRadius * 2;

        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);

        CreateGrid();
    }

    void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];

        Vector3 worldBottomLeft = transform.position
            - Vector3.right * gridWorldSize.x / 2
            - Vector3.forward * gridWorldSize.y / 2;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector3 worldPoint = worldBottomLeft
                    + Vector3.right * (x * nodeDiameter + nodeRadius)
                    + Vector3.forward * (y * nodeDiameter + nodeRadius);

                bool walkable = !Physics.CheckSphere(
                    worldPoint,
                    nodeRadius,
                    unwalkable
                );

                grid[x, y] = new Node(walkable, worldPoint, x, y);
            }
        }

    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        for (int x = node.gridX - 1; x <= node.gridX + 1; x++)
        {
            for (int y = node.gridY - 1; y <= node.gridY + 1; y++)
            {
                if (x == node.gridX && y == node.gridY)
                    continue;

                if (x >= 0 && x < gridSizeX && y >= 0 && y < gridSizeY)
                {
                    neighbours.Add(grid[x, y]);
                }
            }
        }

        return neighbours;
    }

    public Node NodeFromWorldPoint(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - transform.position;

        int x = Mathf.FloorToInt(
            (localPosition.x + gridWorldSize.x / 2) / nodeDiameter);

        int y = Mathf.FloorToInt(
            (localPosition.z + gridWorldSize.y / 2) / nodeDiameter);

        x = Mathf.Clamp(x, 0, gridSizeX - 1);
        y = Mathf.Clamp(y, 0, gridSizeY - 1);

        return grid[x, y];
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position,
            new Vector3(gridWorldSize.x, 1, gridWorldSize.y));

        if (grid != null)
        {
            foreach (Node n in grid)
            {
                Gizmos.color = n.walkable ? Color.white : Color.red;

                if (path != null)
                {
                    if (path.Contains(n))
                        Gizmos.color = Color.black;
                }

                Gizmos.DrawCube(n.worldPosition,
                    Vector3.one * (nodeDiameter - 0.1f));

            }
        }
    }
}