using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Reset FoxesEaten", story: "Reset [FoxesEaten]", category: "Action", id: "d50344ef151ccc7daa9cd6704515f792")]
public partial class ResetFoxesEatenAction : Action
{
    [SerializeReference] public BlackboardVariable<int> FoxesEaten;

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

