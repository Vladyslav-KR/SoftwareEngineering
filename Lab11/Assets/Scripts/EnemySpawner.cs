
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public EnemyData[] enemyData;

    public GameObject CreateEnemy(string type)
    {
        foreach (EnemyData data in enemyData)
        {
            if (data != null && data.enemyType == type)
            {
                return Instantiate(data.enemyPrefab);
            }
        }

        Debug.LogWarning("Unknown enemy type: " + type);
        return null;
    }

    public void SpawnGoblin()
    {
        CreateEnemy("Goblin");
    }

    public void SpawnTroll()
    {
        CreateEnemy("Troll");
    
    }
    public void SpawnOrc()
    {
        CreateEnemy("Orc");
    }

}

