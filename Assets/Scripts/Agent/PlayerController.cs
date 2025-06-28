using UnityEngine;
using UnityEngine.InputSystem;

namespace App.Runtime.Agent
{
    public class PlayerController : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private Animator _animator;
        private PlayerInput _input;
        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            _input = GetComponent<PlayerInput>();
        }

    }
}