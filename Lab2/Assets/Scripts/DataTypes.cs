
using UnityEngine;

public class DataTypes : MonoBehaviour
{
    public int health = 100;
    public float speed = 5.5f;
    public string playerName = "Hero";
    public bool isAlive = true;

    public int numberA = 10;
    public int numberB = 5;

    void Start()
    {
        Debug.Log("Player name: " + playerName);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed);
        Debug.Log("Is alive: " + isAlive);

        // Arithmetic operations
        Debug.Log("Sum: " + (numberA + numberB));
        Debug.Log("Difference: " + (numberA - numberB));
        Debug.Log("Product: " + (numberA * numberB));

        // Logical check
        bool hasHealth = health > 0;
        Debug.Log("Health is greater than 0: " + hasHealth);

        // String concatenation
        Debug.Log("Player " + playerName + " has " + health + " health points.");
    }
}

