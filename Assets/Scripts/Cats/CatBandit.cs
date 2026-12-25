using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CatBandit : BasicCharacterCombat
{
    [SerializeField] protected float _distanceX, _timeToTp, _timeOfTeleportation;
    [SerializeField] protected Transform _point, _timeToTpBar;
    [SerializeField] protected GameObject _mark;

    [Space]
    [Header("Что отключать")]
    [Tooltip("Компоненты отключаются на время тп, чтобы не получить урон и тд")]
    [SerializeField] protected Collider2D _body;
    [SerializeField] protected CharacterMovement _movement;

    protected bool _canTp;
    protected Transform _pointToTp;
    protected float _currentTimeToTp;

    protected void Start() => _timeToTpBar.parent.gameObject.SetActive(false);

    protected void Update()
    {
        if (_canTp)
        {
            _currentTimeToTp += Time.deltaTime;
            _timeToTpBar.localScale = new Vector2((_timeToTp - _currentTimeToTp) / _timeToTp, _timeToTpBar.localScale.y);

            if (_currentTimeToTp >= _timeToTp)
            {
                _canTp = false;
                _pointToTp = null;
                _timeToTpBar.parent.gameObject.SetActive(false);
            }
        }
    }

    protected IEnumerator Tp()
    {
        if (_timeOfTeleportation <= 0)
            yield break;

        _movement.rigidbody2D.linearVelocity = Vector2.zero;

        var gravity = _movement.rigidbody2D.gravityScale;
        _movement.rigidbody2D.gravityScale = 0;

        _movement.EnterKnockback(_timeOfTeleportation);
        _body.enabled = false;

        yield return new WaitForSeconds(_timeOfTeleportation);

        _movement.rigidbody2D.gravityScale = gravity;
        _body.enabled = true;
    }

    public void SetCanTp(Transform point)
    {
        _canTp = true;
        _currentTimeToTp = 0;
        _pointToTp = point;

        _timeToTpBar.parent.gameObject.SetActive(true);
    }

    const float upOffset = 2f;
    public override void Attack()
    {
        if (_canTp)
        {
            //Animator.Play("Tp");

            StartCoroutine(Tp());

            var sign = _pointToTp.eulerAngles.y == 0 ? -1 : 1;
            var position = new Vector2(_pointToTp.position.x + sign * _distanceX, _pointToTp.position.y + upOffset);
            transform.parent.DOMove(position, _timeOfTeleportation);

            _canTp = false;
            _currentTimeToTp = _timeToTp;
            _pointToTp = null;

            _timeToTpBar.parent.gameObject.SetActive(false);
            return;
        }

        var dir = ChangeDirection();

        Animator.SetFloat("X", dir.x);
        Animator.SetFloat("Y", dir.y);

        Animator.Play("Attack");
    }

    public override void UltAttack()
    {
        var dir = ChangeDirection();

        Animator.SetFloat("X", dir.x);
        Animator.SetFloat("Y", dir.y);

        Animator.Play("Ult");
    }

    protected void ThrowObj(GameObject obj)
    {
        float roatZ = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        var rot = Quaternion.Euler(0f, 0f, roatZ);

        var projectile = Instantiate(obj, _point.position, rot).GetComponent<Bullet>();
        projectile.SetOwner(gameObject);
    }

    protected void ThrowMark() { ThrowObj(_mark); }
}
