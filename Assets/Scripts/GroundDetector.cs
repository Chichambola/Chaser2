using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    [SerializeField] private float _checkDistance = 1f;
    [SerializeField] private LayerMask _groundLayer;
    
    private bool _isOnGround;

    public bool GroundDetected => _isOnGround;
    
    private void FixedUpdate()
    {
        if (Physics.Raycast(transform.position, Vector3.down, _checkDistance, _groundLayer, QueryTriggerInteraction.Ignore))
            _isOnGround = true;
        else
            _isOnGround = false;
    }

    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, Vector3.down);
    }
}
