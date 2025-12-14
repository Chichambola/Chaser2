using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private Mover _mover;

    private void FixedUpdate()
    {
        _mover.Move(_inputReader.HorizontalDirection, _characterController);
    }
}
