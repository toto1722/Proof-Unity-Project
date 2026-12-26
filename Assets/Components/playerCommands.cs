using Unity.Entities;
using Unity.Mathematics;

public struct PlayerCommands : IComponentData
{
    public float2 move;
    public float2 look;
    public bool attack;
}

public struct JumpRequested : IComponentData, IEnableableComponent { }