using Unity.Entities;
using Unity.Mathematics;

public struct hitReactionBufferElement : IBufferElementData
{
    public float3 knockbackDirection;
    public float knockbackForce;
    public float damage;
}
