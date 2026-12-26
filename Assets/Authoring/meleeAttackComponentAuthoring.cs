using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class meleeAttackComponentAuthoring : MonoBehaviour
{
    public float damage;
    public float3 size;
    public float cooldown;
}

public class meleeAttackComponentBaker : Baker<meleeAttackComponentAuthoring>
{
    public override void Bake(meleeAttackComponentAuthoring authoring)
    {
        Entity entity = GetEntity(TransformUsageFlags.Dynamic);

       
        meleeAttackComponent component = new meleeAttackComponent
        {
            damage = authoring.damage,
            size = authoring.size,
            cooldown = authoring.cooldown,
            cooldownTimer = 0
        };
        
        AddComponent(entity, component);

    }
}
