using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Timed_Navigation", story: "[Agent] moves towards [target]", category: "Action", id: "bfacc4c3b329d68e7f3c7a28e064dcb8")]
public partial class TimedNavigationAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    float startTime;

    protected override Status OnStart()
    {
        startTime = Time.time;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Agent == null || Target == null ||
            Agent.Value == null || Target.Value == null)
        {
            return Status.Failure;
        }

        Vector3 position = Agent.Value.transform.position;
        Vector3 destination = Target.Value.transform.position;

        destination.y = position.y;

        if (Vector3.Distance(position, destination) < 0.5f)
            return Status.Success;

        if (Time.time - startTime > 8f)
            return Status.Failure;

        Agent.Value.transform.position = Vector3.MoveTowards(
            position, destination, 2f * Time.deltaTime);

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}

