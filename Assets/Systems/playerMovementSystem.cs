using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Transforms;
using UnityEngine;


[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
[UpdateBefore(typeof(PhysicsSystemGroup))]
[BurstCompile]

partial struct playerMovementSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerCommands>();
        state.RequireForUpdate<playerComponent>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        PlayerCommands playerCommands = SystemAPI.GetSingleton<PlayerCommands>();

        foreach ((RefRW<LocalTransform> transform , RefRW<PhysicsVelocity> physicsVel, RefRO<playerComponent> playerComp, Entity entity) in SystemAPI.Query<RefRW<LocalTransform>, RefRW<PhysicsVelocity>, RefRO<playerComponent>>().WithEntityAccess())
        {
            float3 forward = math.mul(transform.ValueRO.Rotation, new float3(0, 0, 1));
            float3 right = math.mul(transform.ValueRO.Rotation, new float3(1, 0, 0));
            float up = physicsVel.ValueRO.Linear.y;

            if (SystemAPI.IsComponentEnabled<JumpRequested>(entity))
            {
                SystemAPI.SetComponentEnabled<JumpRequested>(entity, false);
                up = playerComp.ValueRO.jumpForce;
            }

            forward.y = 0f;
            right.y = 0f;
            forward = math.normalize(forward);
            right = math.normalize(right);

            float3 moveDirection = (forward * playerCommands.move.y + right * playerCommands.move.x)
                       * playerComp.ValueRO.speed;



            physicsVel.ValueRW.Linear = new float3(
                moveDirection.x,
                up,
                moveDirection.z
            );



        }
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
