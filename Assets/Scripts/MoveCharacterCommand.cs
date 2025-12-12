using UnityEngine;

public class MoveCharacterCommand : ICommand
{
    private Transform character;
    private Vector3 previousPosition;

    public MoveCharacterCommand(Transform character)
    {
        this.character = character;
    }

    public void Invoke(Vector2 position)
    {
        if (character == null) return;
        
        previousPosition = character.position;
        character.position = new Vector3(position.x, position.y, 0);
    }

    public void Undo()
    {
        if (character != null)
        {
            character.position = previousPosition;
        }
    }
}
