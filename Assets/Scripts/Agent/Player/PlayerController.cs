using System;
using System.Collections.Generic;
using App.Runtime.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace App.Runtime.Agent
{
    public class PlayerController : MonoBehaviour, IDamageable
    {
        private Rigidbody2D _rb;
        private Animator _animator;

        #region Serialized Properties
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _currentHealth;
        [SerializeField] private float _moveSpeed = 2f;
        [SerializeField] private float _jumpForce = 10f;
        #endregion

        public float MaxHealth { get => _maxHealth; set => _maxHealth = value; }
        public float CurrentHealth { get => _currentHealth; set => _currentHealth = value; }
        public bool IsAlive { get => _isAlive; set => _isAlive = value; }

        private float _moveInput;
        private float _jumpInput;
        private bool _isGrounded = true;
        private bool _isAlive = true;
        private bool _canMove = true;
        private bool CanMove
        {
            get
            {
                _canMove = _animator.GetBool(AnimatorString.Agent.CanMove);
                return _canMove;
            }
            set
            {
                _canMove = value;
                _animator.SetBool(AnimatorString.Agent.CanMove, value);
            }
        }

        public Action<float> OnHealthChanged { get; set; }

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        void FixedUpdate()
        {
            if (!_isAlive)
            {
                return;
            }
            // Handle moving left and right
            if (CanMove)
            {
                _rb.linearVelocity = new Vector2(_moveInput * _moveSpeed, _rb.linearVelocity.y);
                if (_isGrounded)
                {
                    _animator.SetBool(AnimatorString.Agent.IsRunning, _moveInput != 0);
                }
            }

            // Handle falling
            if (_rb.linearVelocity.y < 0)
            {
                _animator.SetBool(AnimatorString.Agent.IsFalling, true);
                if (IsGroundDetect())
                {
                    _animator.SetTrigger(AnimatorString.Agent.GroundedTrigger);
                }
            }
            else
            {
                _animator.SetBool(AnimatorString.Agent.IsFalling, false);
            }
        }
        public void Move(InputAction.CallbackContext ctx)
        {
            if (!_isAlive)
            {
                return;
            }
            _moveInput = ctx.ReadValue<Vector2>().x;
            SetFacingDirection(_moveInput);
        }
        public void Jump(InputAction.CallbackContext ctx)
        {
            if (!_isGrounded)
            {
                return;
            }
            if (ctx.started)
            {
                _jumpInput = ctx.ReadValue<float>();
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpInput * _jumpForce);
                _isGrounded = false;
                _animator.SetTrigger(AnimatorString.Agent.JumpTrigger);
            }
        }
        public void Attack(InputAction.CallbackContext ctx)
        {
            if (!_isGrounded)
            {
                return;
            }
            if (ctx.started)
            {
                _animator.SetTrigger(AnimatorString.Agent.AttackTrigger);
            }
        }
        public void GotHit()
        {
            _animator.SetTrigger(AnimatorString.Agent.GotHitTrigger);
        }
        public void Dead()
        {
            _animator.SetTrigger(AnimatorString.Agent.DeadTrigger);
        }
        private void SetFacingDirection(float direction)
        {
            if (direction == 0)
            {
                return;
            }
            if (direction > 0 != transform.localScale.x > 0)
            {
                transform.localScale *= new Vector2(-1f, 1f);
            }
        }
        private bool IsGroundDetect()
        {
            List<RaycastHit2D> hits = new();
            ContactFilter2D groundFilter = new() { layerMask = LayerMask.NameToLayer("Ground") };
            if (_rb.Cast(transform.position, _rb.rotation, Vector2.down, groundFilter, hits, 0.01f) > 0)
            {
                _isGrounded = true;
                return true;
            }
            return false;
        }

        public void OnHit(int damage)
        {
            _currentHealth -= damage;
            OnHealthChanged?.Invoke(damage);
            if (_currentHealth > 0)
            {
                _animator.SetTrigger(AnimatorString.Agent.GotHitTrigger);
            }
            else
            {
                _isAlive = false;
                _animator.SetTrigger(AnimatorString.Agent.DeadTrigger);
            }
        }
    }
}