using UnityEngine;

public class SettingsManagerDemo : MonoBehaviour
{
    void Start()
    {
        Debug.Log("===== SINGLETON SETTINGS TEST =====");

        SettingsManager.Instance.SetMusicVolume(0.5f);
        SettingsManager.Instance.ToggleSound();

        Debug.Log("Music volume: " +
            SettingsManager.Instance.musicVolume);

        Debug.Log("Sound enabled: " +
            SettingsManager.Instance.soundEnabled);
    }
}
