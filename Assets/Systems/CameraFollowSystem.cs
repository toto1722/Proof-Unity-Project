using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

[UpdateInGroup(typeof(PresentationSystemGroup))]
public partial class CameraFollowSystem : SystemBase
{
    private Transform _cameraTransform;

    protected override void OnCreate()
    {
        RequireForUpdate<CameraHolderTagComponent>();
    }

    protected override void OnStartRunning()
    {
        _cameraTransform = Camera.main.transform;
    }

    protected override void OnUpdate()
    {
        LocalToWorld ltw = SystemAPI.GetComponent<LocalToWorld>(
            SystemAPI.GetSingletonEntity<CameraHolderTagComponent>()
        );

        _cameraTransform.SetPositionAndRotation(ltw.Position, ltw.Rotation);
    }
}