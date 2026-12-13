using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Get Hunger Level", story: "Get [HungerLevel] from [HungerManager]", category: "Action", id: "a0c6e72905adef659c0bf3bc399dc126")]
public partial class GetHungerLevelAction : Action
{
    [SerializeReference] public BlackboardVariable<int> HungerLevel;
    [SerializeReference] public BlackboardVariable<HungerManager> HungerManager;

    protected override Status OnStart()
    {
        HungerLevel.Value = HungerManager.Value.hungerLevel;
        return Status.Success;
    }
}

