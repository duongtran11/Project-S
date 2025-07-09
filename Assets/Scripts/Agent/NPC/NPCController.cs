using System;
using App.Runtime.Utilities;
using UnityEngine;

namespace App.Runtime.Agent
{
    public class NPCController : MonoBehaviour, IDamageable
    {
        private Rigidbody2D _rb;
        private Animator _animator;

        #region Serialized field
        [SerializeField] private PlayerController _target;
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private float _currentHealth;
        [SerializeField] private float _walkSpeed = 1f;
        [SerializeField] private float _runSpeed = 2f;
        [SerializeField] private float _jumpForce = 5f;
        [SerializeField] private float _maxRangeToRun = 10f;
        #endregion

        public float MaxHealth { get => _maxHealth; set => _maxHealth = value; }
        public float CurrentHealth { get => _currentHealth; set => _currentHealth = value; }
        public bool IsAlive { get => _isAlive; set => _isAlive = value; }

        private bool _isGrounded = true;
        private bool _isAlive = true;
        private bool _detected = false;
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
        public bool Detected
        {
            get { return _detected; }
            set { _detected = value; }
        }

        public bool IsBlocking { get; private set; }
        public Action<float> OnHealthChanged { get; set; }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }
        private void FixedUpdate()
        {
            if (!_target.IsAlive)
            {
                return;
            }
            if (!_isAlive)
            {
                return;
            }
            if (_detected)
            {
                Attack();
            }
            else
            {
                if (Mathf.Abs(_target.transform.position.x - transform.position.x) <= _maxRangeToRun)
                {
                    Walk();
                }
                else
                {
                    Run();
                }
            }
        }
        private void Walk()
        {
            if (!CanMove)
            {
                return;
            }
            int direction = SetFacingDirection();
            _rb.linearVelocity = new Vector2(_walkSpeed * direction, _rb.linearVelocity.y);
            _animator.SetTrigger(AnimatorString.Agent.WalkTrigger);
        }
        private void Run()
        {
            if (!CanMove)
            {
                return;
            }
            int direction = SetFacingDirection();
            _rb.linearVelocity = new Vector2(_runSpeed * direction, _rb.linearVelocity.y);
            _animator.SetTrigger(AnimatorString.Agent.RunTrigger);
        }
        private void Jump()
        {
            if (!_isGrounded)
            {
                return;
            }
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
            _animator.SetTrigger(AnimatorString.Agent.JumpTrigger);
        }
        private void Attack()
        {
            if (!_isGrounded)
            {
                return;
            }
            _animator.SetBool(AnimatorString.NPC.Attack01Trigger, true);
        }
        private void Block()
        {
            if (!_isGrounded)
            {
                return;
            }
            IsBlocking = true;
            _animator.SetBool(AnimatorString.Agent.IsBlocking, true);
        }
        private int SetFacingDirection()
        {
            var direction = _target.transform.position.x >= transform.position.x ? 1 : -1;
            if (direction > 0 != transform.localScale.x > 0)
            {
                transform.localScale *= new Vector2(-1f, 1f);
            }
            return direction;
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