using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Physics;
using UnityEngine;


[UpdateInGroup(typeof(SimulationSystemGroup))]
[UpdateAfter(typeof(meleeAttackSystem))]
partial struct attackProcessingSystem : ISystem
{

    private BlobAssetReference<Unity.Physics.Collider> _attackBox;

    [BurstCompile]
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<playerComponent>();
        state.RequireForUpdate<hitableEntityComponent>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        EntityCommandBuffer ecb = new EntityCommandBuffer(Allocator.Temp);

        var collisionWorld =SystemAPI.GetSingleton<PhysicsWorldSingleton>().CollisionWorld;

        var hits = new NativeList<ColliderCastHit>(Allocator.Temp);

        foreach ((RefRO<playerComponent> pComponent, Entity entity) in SystemAPI.Query<RefRO<playerComponent>>().WithEntityAccess())
        {
            DynamicBuffer<attackRequestBufferElement> attackBuffer = SystemAPI.GetBuffer<attackRequestBufferElement>(entity);

            foreach (attackRequestBufferElement attack in attackBuffer)
            {

                var boxGeometry = new BoxGeometry
                {
                    Center = float3.zero,
                    Orientation = quaternion.identity,
                    Size = attack.size, 
                    BevelRadius = 0.01f,
                    
                };

                var boxCollider = Unity.Physics.BoxCollider.Create(boxGeometry, CollisionFilter.Default);

                float3 fullDirection = math.normalize(attack.direction);

                float3 right = math.normalize(math.cross(math.up(), fullDirection));
                float3 up = math.normalize(math.cross(fullDirection, right));
                quaternion boxRotation = quaternion.LookRotation(fullDirection, up);


                float3 boxCenter = attack.origin + fullDirection * (attack.size.z / 2f);

                //DrawBox(boxCenter, boxRotation, attack.size, 5f);

                var castInput = new ColliderCastInput(
                            boxCollider,
                            boxCenter,
                            boxCenter,
                            boxRotation
                );

                collisionWorld.CastCollider(castInput, ref hits);

                foreach (var hit in hits)
                {
                    Entity hitEntity = collisionWorld.Bodies[hit.RigidBodyIndex].Entity;
                    if (hitEntity == attack.attacker) continue; // don't hit yourself

                    if (SystemAPI.HasComponent<hitableEntityComponent>(hitEntity))
                    {
                        ecb.AppendToBuffer(hitEntity, new hitReactionBufferElement
                        {
                            damage = attack.damage,
                            knockbackDirection = fullDirection,
                            knockbackForce = 20f
                        });
                    }
                }

                boxCollider.Dispose();
                hits.Clear();
            }

            attackBuffer.Clear();
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
        hits.Dispose();
    }

    [BurstCompile]
    public void OnDestroy(ref SystemState state)
    {
        
    }

    void DrawBox(float3 center, quaternion rotation, float3 size, float duration)
    {
        // extract axes from rotation
        float3 fwd = math.mul(rotation, new float3(0, 0, 1)) * size.z / 2f;
        float3 right = math.mul(rotation, new float3(1, 0, 0)) * size.x / 2f;
        float3 up = math.mul(rotation, new float3(0, 1, 0)) * size.y / 2f;

        // 8 corners
        float3 FTR = center + fwd + up + right;
        float3 FTL = center + fwd + up - right;
        float3 FBR = center + fwd - up + right;
        float3 FBL = center + fwd - up - right;
        float3 BTR = center - fwd + up + right;
        float3 BTL = center - fwd + up - right;
        float3 BBR = center - fwd - up + right;
        float3 BBL = center - fwd - up - right;

        // front face
        UnityEngine.Debug.DrawLine(FTR, FTL, Color.red, duration);
        UnityEngine.Debug.DrawLine(FBR, FBL, Color.red, duration);
        UnityEngine.Debug.DrawLine(FTR, FBR, Color.red, duration);
        UnityEngine.Debug.DrawLine(FTL, FBL, Color.red, duration);

        // back face
        UnityEngine.Debug.DrawLine(BTR, BTL, Color.red, duration);
        UnityEngine.Debug.DrawLine(BBR, BBL, Color.red, duration);
        UnityEngine.Debug.DrawLine(BTR, BBR, Color.red, duration);
        UnityEngine.Debug.DrawLine(BTL, BBL, Color.red, duration);

        // connecting edges
        UnityEngine.Debug.DrawLine(FTR, BTR, Color.red, duration);
        UnityEngine.Debug.DrawLine(FTL, BTL, Color.red, duration);
        UnityEngine.Debug.DrawLine(FBR, BBR, Color.red, duration);
        UnityEngine.Debug.DrawLine(FBL, BBL, Color.red, duration);
    }
}
