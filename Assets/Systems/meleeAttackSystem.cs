using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[UpdateInGroup(typeof(SimulationSystemGroup))]
[UpdateAfter(typeof(TransformSystemGroup))]
partial struct meleeAttackSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<PlayerCommands>();
        state.RequireForUpdate<meleeAttackComponent>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);
        PlayerCommands playerCommands = SystemAPI.GetSingleton<PlayerCommands>();

        foreach ((RefRW<meleeAttackComponent> meleeAttack, RefRO<POVComponent> playerPOV ,Entity entity) in SystemAPI.Query<RefRW<meleeAttackComponent>, RefRO<POVComponent>>().WithEntityAccess())
        {
            if (meleeAttack.ValueRO.cooldownTimer > 0)
            {
                meleeAttack.ValueRW.cooldownTimer -= SystemAPI.Time.DeltaTime;
            }

            else if (playerCommands.attack)
            {
                LocalToWorld povTransform = SystemAPI.GetComponent<LocalToWorld>(playerPOV.ValueRO.povEntity);

                ecb.AppendToBuffer(entity, new attackRequestBufferElement
                {
                    attacker = entity,
                    origin = povTransform.Position,
                    direction = povTransform.Forward,
                    damage = meleeAttack.ValueRO.damage,
                    size = meleeAttack.ValueRO.size
                });
                meleeAttack.ValueRW.cooldownTimer = meleeAttack.ValueRO.cooldown;
            }
        }
        
        ecb.Playback(state.EntityManager);
        ecb.Dispose();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }
}
