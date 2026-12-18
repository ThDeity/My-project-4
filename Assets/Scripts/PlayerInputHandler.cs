using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private CharacterMovement _target;
    private CharacterCombat _combat;

    public void AssignCharacter(CharacterMovement character, CharacterCombat combat) { 
        _target = character;
        _combat = combat;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (_target == null || _combat == null) return;

        _target.SetInput(context.ReadValue<Vector2>());
        _combat.SetInput(context.ReadValue<Vector2>());
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (_target == null || !context.performed) return;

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

        _combat.SetBlock();
    }

    public void OnSimpleAttack(InputAction.CallbackContext context)
    {
        if (_combat == null || !context.performed) return;

        _combat.SimpleAttack();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        Debug.Log("1");
        if (_combat == null || !context.performed) return;

        Debug.Log("dsfsdfdsffddssssssssssssssssss");
        _combat.Attack();
    }

    public void OnUltAttack(InputAction.CallbackContext context)
    {

    }
}