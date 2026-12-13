using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Any Prey", story: "Find [prey]", category: "Action", id: "ffd5bbaeb3246bc54c60917e28b304f0")]
public partial class FindAnyPreyAction : Action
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

