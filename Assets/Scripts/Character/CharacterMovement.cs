using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovement : MonoBehaviour
{
    private Vector2 _moveInput;
    private Rigidbody2D _rigidbody2D;

    [SerializeField] private float _speed, _jumpForce;
    [SerializeField] private int _jumpsCount;

    private const int _maxJumps = 2;

    public void SetInput(Vector2 input) => _moveInput = input;

    public void Jump()
    {
        if (_jumpsCount < _maxJumps)
        {
            _jumpsCount++;

            _rigidbody2D.linearVelocity = new Vector2(_rigidbody2D.linearVelocity.x, 0f);
            _rigidbody2D.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.GetContact(0).normal.y > 0.5f)
            _jumpsCount = 0;
    }

    private void Awake() => _rigidbody2D = GetComponent<Rigidbody2D>();

    private void Update()
    {
        _rigidbody2D.linearVelocity = new Vector2(_moveInput.normalized.x * _speed, _rigidbody2D.linearVelocity.y);

        transform.rotation = _moveInput.normalized.x >= 0 ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
    }
}
