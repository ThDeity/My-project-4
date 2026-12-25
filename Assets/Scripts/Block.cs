using System.Collections;
using UnityEngine;

public class Block : MonoBehaviour, IBlockable
{
    [SerializeField] protected float _timeOfKnockback, _pushForce, _upwardModifier;
    [SerializeField] protected bool _isVertical;

    public void OnBlock(CharacterMovement attacker, Rigidbody2D attackerBody)
    {
        if (attackerBody == null || attacker == null) return;

        float pushDirX = !_isVertical ? -Mathf.Sign(attacker.transform.right.x) : 0;

        Vector2 pushDirection = new Vector2(pushDirX, _upwardModifier).normalized;

        attackerBody.linearVelocity = Vector2.zero;
        attackerBody.AddForce(pushDirection * _pushForce, ForceMode2D.Impulse);

        attacker.EnterKnockback(_timeOfKnockback);
    }
}
