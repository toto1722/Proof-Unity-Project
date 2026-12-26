using Unity.Entities;
using UnityEngine;

public class spawnerAuthoring : MonoBehaviour
{
    public int spawnCount = 10;
    public GameObject cubePrefab;
}

public class spawnerBaker : Baker<spawnerAuthoring>
{
    public override void Bake(spawnerAuthoring authoring)
    {
        var entity = GetEntity(TransformUsageFlags.None);
        AddComponent(entity, new spawnerComponent
        {
            spawnCount = authoring.spawnCount,
            cubePrefab = GetEntity(authoring.cubePrefab, TransformUsageFlags.Dynamic)
        });
    }
}
