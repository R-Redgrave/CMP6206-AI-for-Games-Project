using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Check_Cleaning_Target", story: "Check if [MessTarget] exists.", category: "Action", id: "4b2f88c607e082861ea9a20488ba9c42")]
public partial class CheckCleaningTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> MessTarget;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (MessTarget == null || MessTarget.Value == null)
        {
            return Status.Failure;
        }
        return Status.Success;
    }
    protected override void OnEnd()
    {
    }
}

