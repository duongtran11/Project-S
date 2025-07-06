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

        private float _moveInput;
        private float _jumpInput;
        public bool _isGrounded = true;
        public bool _isJumping;
        public bool _isFalling;
        public bool _isAttacking;
        public bool IsAttacking
        {
            get
            {
                _isAttacking = _animator.GetBool(AnimatorString.Agent.IsAttackSingle);
                return _isAttacking;
            }
            set
            {
                _isAttacking = value;
            }
        }

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        void FixedUpdate()
        {
            // Handle moving left and right
            if (!IsAttacking)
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
                _isFalling = true;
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
                _isJumping = true;
                _animator.SetTrigger(AnimatorString.Agent.JumpTrigger);
            }
        }
        public void Attack(InputAction.CallbackContext ctx)
        {
            if (_isGrounded)
            {
                _isAttacking = true;
                _animator.SetBool(AnimatorString.Agent.IsAttackSingle, true);
            }
        }
        public void AttackCombo(InputAction.CallbackContext ctx)
        {
            if (_isGrounded)
            {
                _isAttacking = true;
                _animator.SetBool(AnimatorString.Agent.IsAttackCombo, true);
            }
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
            if (_currentHealth <= _maxHealth)
            {
                _currentHealth -= damage;
            }
            if (_currentHealth < 0)
            {
                _animator.SetTrigger(AnimatorString.Agent.DeadTrigger);
            }
        }
    }
}