using UnityEngine;

//https://www.youtube.com/watch?v=nhiFx28e7JY
/*https://www.youtube.com/watch?v=mZfyt03LDH4 */
//https://github.com/SebLague/Pathfinding/blob/master/Episode%2003%20-%20astar/Assets/Scripts/Node.cs

public class Node 
{
    public bool walkable; // Determins where Elanor can travel  using the nodes
    public Vector3 worldPosition; // Stores position in Unity scene

    public int gridX;
    public int gridY;

    public int gCost;
    public int hCost;

    public Node parent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Node(bool _walkable, Vector3 _worldPosition,
        int _gridX, int _gridY) // constructor
    {
        walkable = _walkable;
        worldPosition = _worldPosition;
        gridX = _gridX;
        gridY = _gridY;
    }

    public int fCost
    {
        get
        {
            return gCost + hCost;
        }
    }
}
