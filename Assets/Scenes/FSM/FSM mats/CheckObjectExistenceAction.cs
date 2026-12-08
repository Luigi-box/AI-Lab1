using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "checkObjectExistence", story: "Does [Thing] exist?", category: "Action", id: "47bd0c22281c6faeae8d014a71adb282")]
public partial class CheckObjectExistenceAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Thing;
    protected override Status OnStart()
    {
        if (Thing.Value == null)
        return Status.Failure;

        if (!Thing.Value.activeInHierarchy)
        return Status.Failure;

        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

