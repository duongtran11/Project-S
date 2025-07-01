using UnityEngine;

public class NPCController : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Animator _animator;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }
    private void FixedUpdate()
    {

    }
    private void MoveToPosition(Vector2 position)
    {

    }
    private void Jump()
    {

    }
    private void Attack()
    {

    }
    private void Block()
    {

    }
}
