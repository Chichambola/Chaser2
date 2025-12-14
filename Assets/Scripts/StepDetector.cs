using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

public class StepDetector : MonoBehaviour
{
    [SerializeField] private float _maxHeight = 0.3f;
    [SerializeField] private float _checkDistance = 0.5f;
    [SerializeField] private float _strength = 3f;
    [SerializeField] private LayerMask _groundLayer;
    public float Strength => _strength;
    
    public bool CanStepOver(Vector3 direction, Collider collider)
    {
        Bounds bounds = collider.bounds;

        float minBoundY = bounds.min.y;

        Vector3 pointLow = new Vector3(bounds.center.x, minBoundY, bounds.center.z);
        Vector3 pointHigh = new Vector3(bounds.center.x, minBoundY + _maxHeight, bounds.center.z);
        
        bool isMinDistanceReached = Physics.Raycast(pointLow, direction, _checkDistance, _groundLayer);
        bool isMaxDistanceReached = !Physics.Raycast(pointHigh, direction, _checkDistance, _groundLayer);

        return isMinDistanceReached && isMaxDistanceReached;
    }
}
