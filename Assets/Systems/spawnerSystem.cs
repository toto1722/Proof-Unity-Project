using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

partial struct spawnerSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<spawnerComponent>();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {

    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Unity.Collections.Allocator.Temp);

        foreach (RefRO<spawnerComponent> spawner in SystemAPI.Query<RefRO<spawnerComponent>>())
        {
            ProcessSpawner(ref ecb, spawner);
        }
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
        state.Enabled = false;
    }

    [BurstCompile]
    public void ProcessSpawner(ref EntityCommandBuffer ecb, RefRO<spawnerComponent> spawner)
    {
        Random rng = new Random(1234);
        int count = spawner.ValueRO.spawnCount;
        NativeArray<Entity> spawnedEntities = new NativeArray<Entity>(count, Allocator.Temp);
        ecb.Instantiate(spawner.ValueRO.cubePrefab, spawnedEntities);
        for (int i = 0; i < count; i++)
        {
            float3 randomPosition = new float3(
                rng.NextFloat(-10f, 10f),
                1.5f,
                rng.NextFloat(-10f, 10f)
            );
            ecb.SetComponent(spawnedEntities[i], LocalTransform.FromPosition(randomPosition));
            float3 vel = new float3(
                0f,
                1f,
                0f
            );
            ecb.AddComponent(spawnedEntities[i], new cubeVelocity() { velocity = vel, interval = 3f, timer = 0f }); 

        }
        
        spawnedEntities.Dispose();
    }

}
