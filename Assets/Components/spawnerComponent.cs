using Unity.Entities;

public struct spawnerComponent : IComponentData
{
    public int spawnCount;
    public Entity cubePrefab;
}
