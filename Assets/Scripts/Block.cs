using System.Collections;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] protected float _timeOfKnockback, _pushForce, _upwardModifier;
    [SerializeField] protected bool _isVertical;

    public void OnBlock(CharacterMovement character)
    {
        Rigidbody2D rigidbody2D = character.GetComponent<Rigidbody2D>();
        if (rigidbody2D != null)
        {
            StartCoroutine(BlockSpeed(character));

            float pushDirX = !_isVertical ? -Mathf.Sign(character.transform.right.x) : 0;
            Debug.Log(pushDirX);

            Vector2 pushDirection = new Vector2(pushDirX, _upwardModifier).normalized;

            rigidbody2D.linearVelocity = Vector2.zero;
            rigidbody2D.AddForce(pushDirection * _pushForce, ForceMode2D.Impulse);
        }
    }

    public IEnumerator BlockSpeed(CharacterMovement character)
    {
        if (_timeOfKnockback <= 0)
            yield return null;

        character.enabled = false;

        yield return new WaitForSeconds(_timeOfKnockback);

        character.enabled = true;
    }
}
