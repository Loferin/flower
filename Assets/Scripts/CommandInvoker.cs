using System.Collections.Generic;
using UnityEngine;

public class CommandInvoker : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private GameObject spawnPrefab;
    [SerializeField] private Transform player;
    
    private const int HISTORY_LIMIT = 10;
    
    private List<ICommand> history = new List<ICommand>();
    private Queue<ICommand> rightClickQueue = new Queue<ICommand>();

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        
        if (Input.GetMouseButtonDown(0))
        {
            ICommand moveCmd = new MoveCharacterCommand(player);
            ExecuteCommand(moveCmd, worldPos);
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            ICommand spawnCmd = new SpawnPrefabCommand(spawnPrefab);
            ICommand queuedCmd = new QueuedSpawnCommand(spawnCmd, worldPos);
            rightClickQueue.Enqueue(queuedCmd);
        }
        
        if (Input.GetMouseButtonDown(2))
        {
            UndoLastCommand();
        }
        
        if (Input.GetKeyDown(KeyCode.Return))
        {
            ExecuteRightClickQueue();
        }
    }

    public void ExecuteCommand(ICommand command, Vector2 position)
    {
        command.Invoke(position);
        history.Add(command);
        
        if (history.Count > HISTORY_LIMIT)
        {
            history.RemoveAt(0);
        }
    }

    private void UndoLastCommand()
    {
        if (history.Count == 0) return;
        
        int lastIndex = history.Count - 1;
        ICommand lastCmd = history[lastIndex];
        lastCmd.Undo();
        history.RemoveAt(lastIndex);
    }

    private void ExecuteRightClickQueue()
    {
        while (rightClickQueue.Count > 0)
        {
            ICommand cmd = rightClickQueue.Dequeue();
            ExecuteCommand(cmd, Vector2.zero); 
        }
    }
}
