using Unity.Entities;
using Unity.Mathematics;

public struct meleeAttackComponent : IComponentData
{
    public float damage;
    public float3 size;
    public float cooldownTimer;
    public float cooldown;
}

