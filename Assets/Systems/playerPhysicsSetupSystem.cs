using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;

[UpdateInGroup(typeof(InitializationSystemGroup))]
[BurstCompile]
partial struct playerPhysicsSetupSystem : ISystem
{
    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<playerComponent>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        foreach ((RefRW<PhysicsMass> mass, RefRO<playerComponent> _) in
            SystemAPI.Query<RefRW<PhysicsMass>, RefRO<playerComponent>>())
        {
            var inverseInertia = mass.ValueRO.InverseInertia;
            // freeze X and Z rotation, keep Y
            inverseInertia.x = 0f;
            inverseInertia.z = 0f;
            mass.ValueRW.InverseInertia = inverseInertia;
        }

        // only run once
        state.Enabled = false;
    }
}