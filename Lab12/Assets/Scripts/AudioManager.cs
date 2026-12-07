using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private void OnEnable()
    {
        Player.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDisable()
    {
        Player.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(int health)
    {
        Debug.Log("AudioManager: Player health changed to " + health);
    }
}