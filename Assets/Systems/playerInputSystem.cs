using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

[UpdateInGroup(typeof(SimulationSystemGroup), OrderFirst = true)]
[UpdateBefore(typeof(FixedStepSimulationSystemGroup))]
public partial class playerInputSystem : SystemBase
{
    private PlayerInputActions _actions;
    private float sensitivity = 0.1f;
    protected override void OnCreate()
    {
        _actions = new PlayerInputActions();

        _actions.Player.Enable();

        RequireForUpdate<PlayerCommands>();
        RequireForUpdate<playerComponent>();
    }

    protected override void OnDestroy()
    {
        // always disable and dispose when system is destroyed
        _actions.Player.Disable();
        _actions.Dispose();
    }

    protected override void OnUpdate()
    {
        RefRW<PlayerCommands> playerCommands = SystemAPI.GetSingletonRW<PlayerCommands>();
        Entity playerEntity = SystemAPI.GetSingletonEntity<playerComponent>();
        playerCommands.ValueRW.move = (float2)_actions.Player.Move.ReadValue<Vector2>();
        playerCommands.ValueRW.look = (float2)_actions.Player.Look.ReadValue<Vector2>() * sensitivity;


        if (_actions.Player.Jump.WasPressedThisFrame())
        {
            SystemAPI.SetComponentEnabled<JumpRequested>(playerEntity, true);
        }
        playerCommands.ValueRW.attack = _actions.Player.Attack.WasPressedThisFrame();
    }
}
