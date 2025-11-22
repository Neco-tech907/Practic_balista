using System;
using DefaultNamespace;
using Input;
using UnityEngine;

namespace Cannon
{
    public class CannonController : MonoBehaviour
    {
        [SerializeField] private float cannonSpeed = 1f;
        [SerializeField] private float cannonRotationSpeed = 5f;
        
        private InputSystem _inputSystem;

        private void Awake()
        {
            _inputSystem = InputSystemSingleton.Instance.InputSystem;
            var ballisticController = GetComponentInChildren<BallisticController>();
            
            _inputSystem.Control.Shoot.started += ctx => ballisticController.Fire();
        }

        private void Update()
        {
            Movement();
            Rotate();
        }

        private void Movement()
        {
            var movement = _inputSystem.Control.WASD.ReadValue<Vector2>();
            var move = transform.right * movement.x + transform.forward * movement.y;
            transform.position += move * (Time.deltaTime * cannonSpeed);
        }

        private void Rotate()
        {
            var rotation = _inputSystem.Control.Rotate.ReadValue<float>();
            transform.eulerAngles += Vector3.up * (rotation * cannonRotationSpeed * Time.deltaTime);
        }
    }
}