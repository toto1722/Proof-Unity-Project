using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

[CreateAfter(typeof(spawnerSystem))]
partial struct moveCubesSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        
        state.RequireForUpdate<cubeVelocity>();

    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        new MoveJob
        {
            deltaTime = SystemAPI.Time.DeltaTime
        }.ScheduleParallel();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}

[BurstCompile]
partial struct MoveJob : IJobEntity
{
    public float deltaTime;

    public void Execute(ref LocalTransform transform, ref cubeVelocity velocity)
    {
        velocity.timer += deltaTime;
        if (velocity.timer >= velocity.interval)
        {
            transform.Position += velocity.velocity;
            velocity.timer = 0f;
        }
    }
}
