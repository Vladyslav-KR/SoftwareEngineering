

using UnityEngine;

public class HealthUI : MonoBehaviour
{
    private void OnEnable()
    {
        Player.OnHealthChanged += UpdateHealth;
    }

    private void OnDisable()
    {
        Player.OnHealthChanged -= UpdateHealth;
    }

    private void UpdateHealth(int value)
    {
        Debug.Log("HealthUI: Player health is " + value);
    }
}
