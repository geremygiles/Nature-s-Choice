using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander", story: "[Self] will wander with [WanderManager]", category: "Action", id: "013f6a5e9d1b690bdf3f2bc6eb4eee8c")]
public partial class WanderAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<WanderManager> WanderManager;

    protected override Status OnStart()
    {
        WanderManager.Value.Wander();
        return Status.Success;
    }
}

