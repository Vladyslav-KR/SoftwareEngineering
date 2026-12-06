
using UnityEngine;

// Singleton для керування налаштуваннями гри
public class SettingsManager
{
    private static SettingsManager instance;

    public static SettingsManager Instance
    {
        get
        {
            if (instance == null)
                instance = new SettingsManager();

            return instance;
        }
    }

    public float musicVolume = 0.8f;
    public bool soundEnabled = true;

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        Debug.Log("Music volume: " + musicVolume);
    }

    public void ToggleSound()
    {
        soundEnabled = !soundEnabled;
        Debug.Log("Sound enabled: " + soundEnabled);
    }
}
