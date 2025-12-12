using UnityEngine;

public class SpawnPrefabCommand : ICommand
{
    private GameObject prefab;
    private GameObject spawnedInstance;

    public SpawnPrefabCommand(GameObject prefab)
    {
        this.prefab = prefab;
    }

    public void Invoke(Vector2 position)
    {
        spawnedInstance = Object.Instantiate(prefab, position, Quaternion.identity);
    }

    public void Undo()
    {
        if (spawnedInstance != null)
        {
            Object.Destroy(spawnedInstance);
            spawnedInstance = null;
        }
    }
}
