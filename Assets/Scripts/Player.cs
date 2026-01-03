using System;
using FSM.Runtime.Core;
using FSM.Runtime.Data;
using PlayerInput;
using PlayerMovement;
using PlayerMovement.States;
using PlayerMovement.States.Data;
using UnityEngine;
using VContainer;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform _camera, _bottomPoint;
    [SerializeField] private PlayerCameraSettings _cameraSettings;
    [SerializeField] private FSMDataObject _states;
    
    [Inject] private readonly IObjectResolver _objectResolver;
    
    private FSMBehaviour _behaviour;
    private CameraMovement _cameraMovement;

    private void Start()
    {
        var movementShared = new PlayerTransformAccess(transform, _bottomPoint);
        _cameraMovement = new CameraMovement(_objectResolver.Resolve<InputHandlerBase>(), _cameraSettings, _camera, movementShared);
        _behaviour = FSMBehaviour.Create(_states, new PlayerStatesFactory(movementShared, _objectResolver));
    }

    private void Update()
    {
        _behaviour?.Update();
        _cameraMovement?.Update();
    }

    private void FixedUpdate()
    {
        _behaviour?.FixedUpdate();
    }

    private void LateUpdate()
    {
        _behaviour.LateUpdate();
    }

    private void OnDestroy()
    {
        _behaviour?.Stop();
    }
}


