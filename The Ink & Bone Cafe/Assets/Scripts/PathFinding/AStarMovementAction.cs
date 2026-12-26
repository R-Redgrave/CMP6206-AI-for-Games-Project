using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AStarMovement", story: "[Agent] follows AStar to [Target]", category: "Action", id: "e7658c0c3074e2d62723e04111f1b8a3")]
public partial class AStarMovementAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    Pathfinding pathfinder;
    int pathIndex;
    float speed = 2f;

    protected override Status OnStart()
    {
        pathfinder = GameObject.Find("Path_Finding").GetComponent<Pathfinding>();
        pathfinder.grid = GameObject.Find("Path_Finding").GetComponent<PathfindingGrid>();
        pathIndex = 0;

        if (pathfinder == null || pathfinder.grid == null)
            return Status.Failure;

        pathfinder.FindPath(Agent.Value.transform.position,
            Target.Value.transform.position);

        if (pathfinder.grid.path == null)
            return Status.Failure;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (pathIndex >= pathfinder.grid.path.Count)
            return Status.Success;

        Transform agent = Agent.Value.transform;

        Vector3 nextNode = pathfinder.grid.path[pathIndex].worldPosition;
        nextNode.y = agent.position.y;

        agent.position = Vector3.MoveTowards(
            agent.position, nextNode, speed * Time.deltaTime);

        if (agent.position == nextNode)
        {
            pathIndex++;
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

