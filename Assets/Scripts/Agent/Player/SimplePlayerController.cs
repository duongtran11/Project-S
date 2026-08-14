using System.Collections.Generic;
using UnityEngine;

public class SimplePlayerController : MonoBehaviour
{
    public enum AnimState
    {
        Idle = 0,
        Walk = 1,
        Run = 2,
        Jump = 3,
    }
    Rigidbody2D _rb;
    Animator _anim;
    AnimState _state = AnimState.Idle;
    AnimState State
    {
        get 
        { 
            return _state; 
        }
        set
        {
            _state = value;
            _anim.SetInteger("State", (int)_state);
        }
    }
    AnimState _newState;
    [SerializeField] float _walkSpeed = 5f;
    [SerializeField] float _runSpeed = 10f;
    [SerializeField] float _jumpForce = 5f;
    [SerializeField] float _groundCheckDistance = 0.5f;
    float _moveHorizontal;
    bool _isJumping;
    bool _isRunning;
    bool _isGrounded;
    float _speed;
    List<RaycastHit2D> hits = new List<RaycastHit2D>();
    ContactFilter2D contactFilter;
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();

        contactFilter = new ContactFilter2D()
        {
            layerMask = LayerMask.GetMask("Ground"),
            useLayerMask = true
        };
    }
    void Update()
    {
        _isRunning = Input.GetKey(KeyCode.LeftShift);
        _moveHorizontal = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _isJumping = true;
        }

        if (_moveHorizontal < 0)
        {
            transform.localScale = new Vector2(-1f, 1f);
        }
        else if (_moveHorizontal > 0)
        {
            transform.localScale = new Vector2(1f, 1f);
        }

        DetectGround();
    }

    void FixedUpdate()
    {
        if (_isJumping)
        {
            _rb.AddForce(new Vector2(_speed, _jumpForce), ForceMode2D.Impulse);
            _isJumping = false;
        }
        
        if (_isGrounded)
        {
            Move();
        }

        UpdateAnimationState();
    }

    void UpdateAnimationState()
    {
        if (!_isGrounded)
        {
            State = AnimState.Jump;
        }
        else
        {
            if (_moveHorizontal != 0)
            {
                if (_isRunning)
                {
                    State = AnimState.Run;
                }
                else
                {
                    State = AnimState.Walk;
                }
            }
            else
            {
                State = AnimState.Idle;
            }
        }
    }

    void Move()
    {
        _speed = _isRunning ? _runSpeed : _walkSpeed;
        _rb.linearVelocity = new Vector2(_moveHorizontal * _speed, _rb.linearVelocity.y);
    }

    void DetectGround()
    {
        if (Physics2D.Raycast(transform.position, Vector2.down, contactFilter, hits, _groundCheckDistance) > 0)
        {
            _isGrounded = true;
        }
        else
        {
            _isGrounded = false;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, Vector2.down * _groundCheckDistance);
    }
}
