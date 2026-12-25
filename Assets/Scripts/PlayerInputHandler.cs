using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private CharacterMovement _target;
    private CharacterCombat _combat;

    public void AssignCharacter(CharacterMovement character, CharacterCombat combat)
    {
        if (character == null || combat == null)
        {
            Debug.LogError("Cannot assign null character components!");
            return;
        }

        _target = character;
        _combat = combat;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (_target == null || _combat == null) return;

        Vector2 input = context.ReadValue<Vector2>();

        _target.SetInput(input);
        _combat.SetInput(input);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (_target == null || !context.performed) return;
        if (!_target.CanAct) return;

        _target.Jump();
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (_target == null || !context.performed) return;

        _target.Dash();
    }

    public void OnBlock(InputAction.CallbackContext context)
    {
        if (_combat == null || !context.performed) return;
        if (!_target.CanAct) return;

        _combat.SetBlock();
    }

    public void OnSimpleAttack(InputAction.CallbackContext context)
    {
        if (_combat == null || !context.performed) return;
        if (!_target.CanAct) return;

        _combat.SimpleAttack();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (_combat == null || !context.performed) return;
        if (!_target.CanAct) return;

        _combat.Attack();
    }

    public void OnUltAttack(InputAction.CallbackContext context)
    {
        if (_combat == null || !context.performed) return;
        if (!_target.CanAct) return;

        _combat.UltAttack();
    }
}