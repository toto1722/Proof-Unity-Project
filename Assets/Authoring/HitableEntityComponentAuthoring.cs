using UnityEngine;
using Unity.Entities;

public class HitableEntityComponentAuthoring : MonoBehaviour
{

}

public class HitableEntityComponentBaker : Baker<HitableEntityComponentAuthoring>
{
    public override void Bake(HitableEntityComponentAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);
        AddComponent(entity, new hitableEntityComponent());
        AddBuffer<hitReactionBufferElement>(entity);
    }
}
