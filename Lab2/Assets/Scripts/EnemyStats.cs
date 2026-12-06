
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public string enemyName = "Orc";
    public int attack = 25;
    public int health = 80;
    public float speed = 3.5f;

    public int playerHealth = 100;

    void Start()
    {
        Debug.Log("Enemy: " + enemyName);
        Debug.Log("Attack: " + attack);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed);

        int damage = attack;
        playerHealth -= damage;

        Debug.Log(enemyName + " deals " + damage + " damage");
        Debug.Log("Player remaining health: " + playerHealth);
    }
}

