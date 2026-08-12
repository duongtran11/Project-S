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
    [SerializeField] float _moveSpeed = 5f;
    float _moveHorizontal;
    float _moveVertical;
    bool _isRunning;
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
        _rb.linearVelocity = new Vector2(_moveHorizontal * _moveSpeed, _rb.linearVelocity.y);

        if (_moveHorizontal != 0)
        {
            if (_isRunning)
            {
                _state = AnimState.Run;
                _anim.SetInteger("State", (int)_state);
            }
            else
            {
                _state = AnimState.Walk;
                _anim.SetInteger("State", (int)_state);
            }
        }
        else
        {
            _state = AnimState.Idle;
            _anim.SetInteger("State", (int)_state);
        }
        if (_moveHorizontal < 0)
        {
            transform.localScale = new Vector2(-1f, 1f);
        }
        else if (_moveHorizontal > 0)
        {
            transform.localScale = new Vector2(1f, 1f);
        }
    }
}
