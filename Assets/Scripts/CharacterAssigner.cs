using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAssigner : MonoBehaviour
{
    public CharacterMovement[] characterMovements;
    public CharacterCombat[] characterCombats;
    private int _joinedCount = 0;

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        if (_joinedCount < characterMovements.Length)
        {
            PlayerInputHandler handler = playerInput.GetComponent<PlayerInputHandler>();
            handler.AssignCharacter(characterMovements[_joinedCount], characterCombats[_joinedCount]);

            _joinedCount++;
        }
    }
}
