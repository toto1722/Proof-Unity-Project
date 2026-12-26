using Unity.Entities;
using UnityEngine;

public class playerRotationComponentAuthoring : MonoBehaviour
{   

}

public class RotationComponentBaker : Baker<playerRotationComponentAuthoring>
{
    public override void Bake(playerRotationComponentAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new playerRotationComponent{ });
    }
}
