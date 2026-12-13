using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Hunt Prey", story: "Hunt [prey]", category: "Action", id: "0b617f3d7332c138015ae0b07caf35d1")]
public partial class HuntPreyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Prey;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

