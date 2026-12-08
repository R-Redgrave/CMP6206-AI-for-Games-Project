using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Check_Cleaning_Target", story: "[Self] check if [MessTarget] is narby", category: "Action", id: "4b2f88c607e082861ea9a20488ba9c42")]
public partial class CheckCleaningTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> MessTarget;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate() // currently checks for existing mess.
    {
        //if (MessTarget == null || MessTarget.Value == null)
        //{
        //    return Status.Failure;
        //}
        //return Status.Success;

        if (Self == null || Self.Value == null || MessTarget == null || MessTarget.Value == null)
        {
            return Status.Failure;
        }

        vector3 elanor = Self.target.transform.position;
        Vector3 mess = MessTarget.Value.transform.position;

        mess.y = elanor.y;

        floatr distance = Vector3.Distance(elanor, mess);

        if (distance <= 5f)
            return Status.success;

        return Status.Failure;
    }

    protected override void OnEnd()
    {
    }
}

