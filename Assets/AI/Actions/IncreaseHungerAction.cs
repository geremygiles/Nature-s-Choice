using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Increase Hunger", story: "[Hunger] is increased by [amount]", category: "Action", id: "6ec863a36b5b76eac4ab017b4971b207")]
public partial class IncreaseHungerAction : Action
{
    [SerializeReference] public BlackboardVariable<int> Hunger;
    [SerializeReference] public BlackboardVariable<int> Amount;
    protected override Status OnStart()
    {
        Hunger.Value += Amount.Value;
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

