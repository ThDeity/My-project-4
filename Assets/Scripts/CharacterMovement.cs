using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovement : MonoBehaviour
{
    protected Vector2 _moveInput;
    protected Rigidbody2D _rigidbody2D;

    [SerializeField] protected float _speed, _jumpForce;
    [SerializeField] protected int _jumpsCount;
    protected bool _isFacingRight = true;

    protected const int _maxJumps = 2;

    public void SetInput(Vector2 input)
    {
        _moveInput = input;
        HandleFlip();
    }

    public void Jump()
    {
        if (_jumpsCount < _maxJumps)
        {
            _jumpsCount++;

            _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, 0f);
            _rigidbody2D.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
        }
    }

    protected void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.GetContact(0).normal.y > 0.5f)
            _jumpsCount = 0;
    }

    protected void Awake() => _rigidbody2D = GetComponent<Rigidbody2D>();

    protected void Update() => _rigidbody2D.linearVelocity = new Vector2(_moveInput.normalized.x * _speed, _rigidbody2D.linearVelocity.y);

    protected void HandleFlip()
    {
        if (_moveInput.x > 0.01f && !_isFacingRight)
            Flip();
        else if (_moveInput.x < -0.01f && _isFacingRight)
            Flip();
    }

    protected void Flip()
    {
        _isFacingRight = !_isFacingRight;
        transform.rotation = _isFacingRight ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
    }
}
