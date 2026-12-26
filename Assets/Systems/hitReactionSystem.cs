using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;


[UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
[UpdateBefore(typeof(PhysicsSystemGroup))]
[UpdateAfter(typeof(playerMovementSystem))]
partial struct hitReactionSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<hitableEntityComponent>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        foreach ((RefRO<hitableEntityComponent> hitableComponent, RefRW<PhysicsVelocity> velocity, Entity entity) in SystemAPI.Query<RefRO<hitableEntityComponent>, RefRW<PhysicsVelocity>>().WithEntityAccess())
        {
            DynamicBuffer<hitReactionBufferElement> hitReactionBuffer = SystemAPI.GetBuffer<hitReactionBufferElement>(entity);
            foreach (hitReactionBufferElement hitReaction in hitReactionBuffer)
            {
                velocity.ValueRW.Linear += hitReaction.knockbackDirection * hitReaction.knockbackForce;
            }

            hitReactionBuffer.Clear();
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
