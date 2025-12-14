using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private Mover _mover;
    [SerializeField] private Transform _target;
    [SerializeField] private float _minDistanceToTarget = 10f;
    [SerializeField] private GroundDetector _groundDetector;
    [SerializeField] private StepDetector _stepDetector;
    
    private Rigidbody _rigidbody;
    private CapsuleCollider _collider;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<CapsuleCollider>();
    }

    private void FixedUpdate()
    {
        if (_target == null)
            return;
        
        Vector3 distance = _target.position - transform.position;

        if (distance.sqrMagnitude <= _minDistanceToTarget)
        {
            Vector3 speed = new Vector3(0f, _rigidbody.velocity.y, 0f); 
            
            _mover.Move(speed, _rigidbody);
            
            return;
        }
        
        Vector3 direction = new Vector3(distance.x, 0f, distance.z).normalized;

        Vector3 desiredHorizontalSpeed = _mover.GetHorizontalSpeed(direction);

        Debug.Log($"Ground: " + _groundDetector.GroundDetected);
        Debug.Log($"Step: " + _stepDetector.CanStepOver(direction, _collider));
        
        if (_groundDetector.GroundDetected && _stepDetector.CanStepOver(direction, _collider))
        {
            float speedY = MathF.Max(_rigidbody.velocity.y, _stepDetector.Strength);
            
            _rigidbody.velocity =
                new Vector3(desiredHorizontalSpeed.x, speedY, desiredHorizontalSpeed.z);
        }
        else
        {
            _rigidbody.velocity =
                new Vector3(desiredHorizontalSpeed.x, _rigidbody.velocity.y, desiredHorizontalSpeed.z);
        }
    }
}
