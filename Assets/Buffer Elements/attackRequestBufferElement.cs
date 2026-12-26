using Unity.Entities;
using Unity.Mathematics;

public struct attackRequestBufferElement : IBufferElementData
{
    public Entity attacker;
    public float3 origin;
    public float3 direction;
    public float damage;
    public float3 size;
}
