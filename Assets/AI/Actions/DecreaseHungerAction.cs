using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Decrease Hunger", story: "Hunger is decreased by [amount] on [HungerManager]", category: "Action", id: "8e6679c48fd00b8a1314c696c8621aa0")]
public partial class DecreaseHungerAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Amount;
    [SerializeReference] public BlackboardVariable<HungerManager> HungerManager;
    protected override Status OnStart()
    {
        HungerManager.Value.DecreaseHunger(Amount.Value);
        return Status.Success;

    }
}

