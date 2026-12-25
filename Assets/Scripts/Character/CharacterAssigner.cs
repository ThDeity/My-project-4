using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAssigner : MonoBehaviour
{
    [SerializeField] private CharacterSetup[] _characters;
    private int _joinedCount = 0;

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        if (playerInput == null)
            return;

        if (_joinedCount >= _characters.Length)
        {
            Debug.LogWarning("No available character slots!");
            return;
        }

        CharacterSetup character = _characters[_joinedCount];

        if (character.movement == null || character.combat == null)
        {
            Debug.LogError("где компоненты, а?");
            return;
        }

        if (!playerInput.TryGetComponent(out PlayerInputHandler handler))
        {
            Debug.LogError("PlayerInputHandler not found!");
            return;
        }

        handler.AssignCharacter(character.movement, character.combat);
        _joinedCount++;
    }
}
