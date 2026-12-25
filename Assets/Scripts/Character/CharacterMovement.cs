using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CharacterMovement : MonoBehaviour
{
    protected Vector2 _moveInput;
    protected Rigidbody2D _rigidbody2D;
    private CharacterStateMachine _stateMachine;

    [SerializeField] protected float _speed, _jumpForce, dashTime, _dashSpeed;
    [SerializeField] protected int _jumpsCount;
    [SerializeField] protected Animator _animator;
    [SerializeField] private StaminaSystem _staminaSystem;

    protected bool _isFacingRight = true;

    protected const int _maxJumps = 2;

    public Vector2 MoveInput => _moveInput;
    public Rigidbody2D rigidbody2D => _rigidbody2D;
    public float Speed => _speed;
    public float DashTime => dashTime;
    public float DashSpeed => _dashSpeed;
    public Animator Animator => _animator;

    public void SetInput(Vector2 input)
    {
        _moveInput = input;
        _animator.SetFloat("Speed", _moveInput.magnitude);

        if (_moveInput.x > 0.01f && !_isFacingRight)
            Flip();
        else if (_moveInput.x < -0.01f && _isFacingRight)
            Flip();
    }

    public void Jump()
    {
        if (_jumpsCount < _maxJumps)
        {
            _animator.Play("Jump");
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

        _stateMachine = new CharacterStateMachine();
        _stateMachine.Initialize(new 
            NormalState(this, _stateMachine));

        if (_staminaSystem == null)
            _staminaSystem = GetComponent<StaminaSystem>();

        if (_animator == null)
            _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _stateMachine.Update();
    }

    protected void FixedUpdate()
    {
        _stateMachine.FixedUpdate();
    }

    public void Dash() => _stateMachine.ÑurrentState.TryDash();

    public bool TryConsumeStamina(int amount)
    {
        return _staminaSystem != null && _staminaSystem.TryConsume(amount);
    }

    protected void Flip()
    {
        _isFacingRight = !_isFacingRight;
        transform.rotation = _isFacingRight ? Quaternion.identity : Quaternion.Euler(0, 180, 0);
    }

    public void EnterKnockback(float duration)
    {
        if (duration <= 0f) return;
        _stateMachine.ChangeState(new KnockbackState(this, _stateMachine, duration));
    }

    public bool CanAct => _stateMachine.ÑurrentState?.CanAct ?? false;
}
