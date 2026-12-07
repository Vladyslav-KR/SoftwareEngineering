
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Factory/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyType;
    public GameObject enemyPrefab;
}
