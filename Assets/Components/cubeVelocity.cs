using Unity.Entities;
using Unity.Mathematics;

public struct cubeVelocity : IComponentData
{
    public float interval;
    public float timer;
    public float3 velocity;
}
