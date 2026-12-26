using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;


[UpdateInGroup(typeof(SimulationSystemGroup))]
[UpdateAfter(typeof(FixedStepSimulationSystemGroup))]
[UpdateBefore(typeof(TransformSystemGroup))]

[BurstCompile]
partial struct playerRotationSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerCommands>();
        state.RequireForUpdate<playerRotationComponent>();
        state.RequireForUpdate<CameraHolderTagComponent>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        Entity cameraHolderEntity = SystemAPI.GetSingletonEntity<CameraHolderTagComponent>();
        RefRW<LocalTransform> cameraHolderTransform = SystemAPI.GetComponentRW<LocalTransform>(cameraHolderEntity);


        foreach ((RefRW<playerRotationComponent> playerRot, RefRO<PlayerCommands> playerCommands, RefRW<LocalTransform> playerTransform) in SystemAPI.Query<RefRW<playerRotationComponent>, RefRO<PlayerCommands>, RefRW<LocalTransform>>())
        {
            float yRotation = playerRot.ValueRO.yRotation + playerCommands.ValueRO.look.x;
            float xRotation = math.clamp(playerRot.ValueRO.xRotation - playerCommands.ValueRO.look.y, -90f,90f);
            playerRot.ValueRW.yRotation = yRotation;
            playerRot.ValueRW.xRotation = xRotation;

            playerTransform.ValueRW.Rotation = quaternion.RotateY(math.radians(yRotation));

            cameraHolderTransform.ValueRW.Rotation = quaternion.RotateX(math.radians(xRotation));
        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
