using UnityEngine;

public interface IBlockable
{
    void OnBlock( CharacterMovement attacker, Rigidbody2D attackerBody);
}