using App.Runtime.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace App.Runtime.Agent
{
    public class PlayerController : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private Animator _animator;

        #region Serialized Properties
        [SerializeField] private float _moveVelocity = 2f;
        [SerializeField] private float _jumpForce = 2f;
        #endregion

        private float _moveInput;
        private float _jumpInput;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        void FixedUpdate()
        {
            _rb.linearVelocity = new Vector2(_moveInput * _moveVelocity, _jumpInput * _jumpForce);
        }
        public void Move(InputAction.CallbackContext ctx)
        {
            _moveInput = ctx.ReadValue<Vector2>().x;
            _animator.SetBool(AnimatorString.Agent.IsRunning, _moveInput != 0);
            SetFacingDirection(_moveInput);
        }
        public void Jump(InputAction.CallbackContext ctx)
        {
            _jumpInput = ctx.ReadValue<bool>() ? 1 : 0;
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
    }
}