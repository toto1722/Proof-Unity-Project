using Unity.Entities;
using UnityEngine;

public class playerComponentAuthoring : MonoBehaviour
{
    public float speed = 1.2f;
    public float jumpForce = 2.4f;
    public GameObject povGameObject;
}

public class playerComponentBaker : Baker<playerComponentAuthoring>
{
    public override void Bake(playerComponentAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new playerComponent { speed =authoring.speed , jumpForce  = authoring.jumpForce });
        AddComponent(entity, new POVComponent { povEntity = GetEntity(authoring.povGameObject, TransformUsageFlags.Dynamic) });
        AddBuffer<attackRequestBufferElement>(entity);
        AddComponent<JumpRequested>(entity);
        SetComponentEnabled<JumpRequested>(entity, false);
    }
}