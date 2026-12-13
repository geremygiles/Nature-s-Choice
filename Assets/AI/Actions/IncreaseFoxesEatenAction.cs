using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Increase FoxesEaten", story: "Increase [FoxesEaten]", category: "Action", id: "c053232529b7378b1dfff8fd9a7e3e28")]
public partial class IncreaseFoxesEatenAction : Action
{
    [SerializeReference] public BlackboardVariable<int> FoxesEaten;

    protected override Status OnStart()
    {
        FoxesEaten.Value++;
        return Status.Success;
    }
}

