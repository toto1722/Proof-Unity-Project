using Unity.Entities;
using UnityEngine;

public class PlayerCommandsAuthoring : MonoBehaviour
{   

}

public class PlayerCommandsBaker : Baker<PlayerCommandsAuthoring>
{
    public override void Bake(PlayerCommandsAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new PlayerCommands { });
    }
}