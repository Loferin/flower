using UnityEngine;

public class QueuedSpawnCommand : ICommand
{
    private ICommand innerCommand;
    private Vector2 targetPosition;

    public QueuedSpawnCommand(ICommand innerCommand, Vector2 position)
    {
        this.innerCommand = innerCommand;
        this.targetPosition = position;
    }

    public void Invoke(Vector2 _)
    {
        innerCommand.Invoke(targetPosition);
    }

    public void Undo()
    {
        innerCommand.Undo();
    }
}

