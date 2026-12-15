using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovement : MonoBehaviour
{
    protected Vector2 _moveInput;
    protected Rigidbody2D _rigidbody2D;

    [SerializeField] protected float _speed, _jumpForce, dashTime, dashCd, _dashSpeed;
    [SerializeField] protected int _jumpsCount;
    [SerializeField] protected Transform[] _staminas;

    protected float _dashTime, _dashCd;
    protected bool _isFacingRight = true;
    protected float _currentStamina;

    protected const int _maxJumps = 2;

    public void SetInput(Vector2 input)
    {
        _moveInput = input;

        if (_moveInput.x > 0.01f && !_isFacingRight)
            Flip();
        else if (_moveInput.x < -0.01f && _isFacingRight)
            Flip();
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

    protected void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _currentStamina = _staminas.Length;
    }

    protected void Update()
    {
        if (_dashTime <= 0f && _currentStamina < _staminas.Length)
        {
            _currentStamina += Time.deltaTime / dashCd;
            _currentStamina = Mathf.Min(_currentStamina, _staminas.Length);
        }

        UpdateStaminaUI();
    }

    protected void FixedUpdate()
    {
        _rigidbody2D.linearVelocity = new Vector2(_moveInput.normalized.x * _speed, _rigidbody2D.linearVelocity.y);

        if (_dashTime > 0)
        {
            _rigidbody2D.AddForce(transform.right * _dashSpeed, ForceMode2D.Impulse);
            _dashTime -= Time.deltaTime;
        }
    }

    public void Dash()
    {
        if (_dashTime > 0f || _currentStamina < 1f) return;

        _currentStamina -= 1f;
        _dashTime = dashTime;
    }

    protected void UpdateStaminaUI()
    {
        for (int i = 0; i < _staminas.Length; i++)
        {
            float fillAmount = Mathf.Clamp01(_currentStamina - i);

            Vector3 scale = _staminas[i].localScale;
            scale.x = fillAmount;
            _staminas[i].localScale = scale;
        }
    }

    protected void Flip()
    {
        _isFacingRight = !_isFacingRight;
        transform.rotation = _isFacingRight ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
    }
}
