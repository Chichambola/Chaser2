using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    private PlayerControls _playerControls;
    private Vector3 _horizontalPosition;

    public Vector3 HorizontalDirection => _horizontalPosition;
    
    private void Awake()
    {
        _playerControls = new PlayerControls();
    }

    private void OnEnable()
    {
        _playerControls.Enable();
    }

    private void OnDisable()
    {
        _playerControls.Disable();
    }

    private void Update()
    {
        _horizontalPosition = _playerControls.Walking.Walk.ReadValue<Vector3>();
    }
}
