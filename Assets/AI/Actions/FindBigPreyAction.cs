using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Big Prey", story: "Find big [prey]", category: "Action", id: "e53b6d2b4e7621099165dac198d96ae5")]
public partial class FindBigPreyAction : Action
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

