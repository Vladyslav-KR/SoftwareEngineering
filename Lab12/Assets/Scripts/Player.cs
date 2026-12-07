using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static event Action<int> OnHealthChanged;

    private int health = 100;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        health = Mathf.Max(health, 0);

        Debug.Log("Player took damage. Health: " + health);

        OnHealthChanged?.Invoke(health);
    }
}
