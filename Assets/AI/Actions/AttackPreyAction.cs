using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Attack Prey", story: "Attack [Prey]", category: "Action", id: "8868d2bd2a8e7d82c18ea8ea4105a979")]
public partial class AttackPreyAction : Action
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

