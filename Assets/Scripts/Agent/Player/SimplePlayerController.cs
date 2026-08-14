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
    // AnimState State
    // {
    //     get
    //     {
    //         return _state;
    //     }
    //     set
    //     {
    //         if (_state != value)
    //         {
    //             _state = value;
    //         }
    //     }
    // }
    [SerializeField] float _walkSpeed = 5f;
    [SerializeField] float _runSpeed = 10f;
    [SerializeField] float _jumpForce = 5f;
    [SerializeField] float _groundCheckDistance = 0.5f;
    float _moveHorizontal;
    float _moveVertical;
    bool _isJumping;
    bool _isRunning;
    bool _isGrounded;
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
    }
    void Update()
    {
        _isRunning = Input.GetKey(KeyCode.LeftShift);
        _moveHorizontal = Input.GetAxis("Horizontal");
        _moveVertical = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _isJumping = true;
            _state = AnimState.Jump;
            _anim.SetInteger("State", (int)_state);
        }
        else
        {
            Move();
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
            _rb.AddForceY(_jumpForce, ForceMode2D.Impulse);
            _isJumping = false;
        }
    }

    void Move()
    {
        if (_moveHorizontal != 0)
        {
            if (_isRunning)
            {
                _state = AnimState.Run;
                _rb.linearVelocity = new Vector2(_moveHorizontal * _runSpeed, _rb.linearVelocity.y);
                _anim.SetInteger("State", (int)_state);
            }
            else
            {
                _state = AnimState.Walk;
                _rb.linearVelocity = new Vector2(_moveHorizontal * _walkSpeed, _rb.linearVelocity.y);
                _anim.SetInteger("State", (int)_state);
            }
        }
        else
        {
            _state = AnimState.Idle;
            _anim.SetInteger("State", (int)_state);
        }
    }

    void DetectGround()
    {
        List<RaycastHit2D> hits = new List<RaycastHit2D>();
        ContactFilter2D contactFilter = new ContactFilter2D()
        {
            layerMask = LayerMask.GetMask("Ground"),
            useLayerMask = true
        };
        if (Physics2D.Raycast(transform.position, Vector2.down, contactFilter, hits, _groundCheckDistance) > 0)
        {
            _isGrounded = true;
            Debug.Log($"Ground game object {hits[0].collider.gameObject.name}");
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
