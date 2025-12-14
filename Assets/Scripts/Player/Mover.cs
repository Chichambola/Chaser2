using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private float _speed = 3f;
    
    public void Move(Vector3 direction, CharacterController characterController)
    {
        if (characterController.isGrounded)
        {
            Vector3 playerDirection = direction * _speed * Time.deltaTime;
            
            characterController.Move(playerDirection + Vector3.down);
        }
        else
        {
            characterController.Move(Physics.gravity * Time.deltaTime);
        }
    }

    public void Move(Vector3 direction, Rigidbody rigidbody)
    {
        rigidbody.velocity = direction * _speed * Time.deltaTime;
    }

    public Vector3 GetHorizontalSpeed(Vector3 direction)
    {
        return direction * _speed;
    }
}
