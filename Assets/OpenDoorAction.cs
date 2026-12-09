using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "OpenDoor", story: "[DoorBlocker] gameobject. [HasKey] Boolean. [HasTool] Boolean. [DoorOpen] Boolean.", category: "Action", id: "42124e90e500a843aafa183d46f2fab0")]
public partial class OpenDoorAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> DoorBlocker;
    [SerializeReference] public BlackboardVariable<bool> HasKey;
    [SerializeReference] public BlackboardVariable<bool> HasTool;
    [SerializeReference] public BlackboardVariable<bool> DoorOpen;

    protected override Status OnStart()
    {
        if (DoorOpen.Value) 
        { 
            return Status.Success; 
        }
            

        if (!HasKey.Value && !HasTool.Value)
        {
            return Status.Failure;
        }
            

        if (DoorBlocker.Value == null)
        {
            return Status.Failure;
        }
            

        DoorBlocker.Value.SetActive(false);

        DoorOpen.Value = true;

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

