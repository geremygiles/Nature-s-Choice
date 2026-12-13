using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Fox", story: "Find [Fox]", category: "Action", id: "685390f577443511d0d009ba094d1004")]
public partial class FindFoxAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Fox;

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

