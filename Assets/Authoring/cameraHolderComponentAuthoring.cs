using Unity.Entities;
using UnityEngine;

public class cameraHolderComponentAuthoring : MonoBehaviour
{

}

public class cameraHolderComponentBaker : Baker<cameraHolderComponentAuthoring>
{
    public override void Bake(cameraHolderComponentAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new CameraHolderTagComponent { });
    }
}
