using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "openDoorman", story: "[Open] [Doorman] with [key] or [tool]", category: "Action", id: "d5bd38b1ce6b451df58c6e4ec463a3d4")]
public partial class OpenDoormanAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> Open;
    [SerializeReference] public BlackboardVariable<GameObject> Doorman;
    [SerializeReference] public BlackboardVariable<bool> Key;
    [SerializeReference] public BlackboardVariable<bool> Tool;

    protected override Status OnStart()
    {
        if (Open.Value == true)
        return Status.Success;

        if (Key.Value == false && Tool.Value == false)
        return Status.Failure;

        Open.Value = true;
        Doorman.Value.SetActive(false);

        if (Doorman.Value == null)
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

