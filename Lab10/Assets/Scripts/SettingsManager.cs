
using UnityEngine;

// Singleton для керування налаштуваннями гри
public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    public float MasterVolume { get; private set; } = 1f;
    public int GraphicsQuality { get; private set; }

    private void Awake()
    {
        // Перевірка на дублікати
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }
    private void Start()
    {
        // Встановлення тестових значень
        SetVolume(0.5f);
        SetGraphicsQuality(2);

        // Збереження налаштувань
        Save();

        Debug.Log("Test settings applied!");
    }
    // Зміна гучності
    public void SetVolume(float volume)
    {
        MasterVolume = Mathf.Clamp01(volume);
        AudioListener.volume = MasterVolume;
    }

    // Зміна якості графіки
    public void SetGraphicsQuality(int quality)
    {
        GraphicsQuality = Mathf.Clamp(
            quality, 0, QualitySettings.names.Length - 1
        );

        QualitySettings.SetQualityLevel(GraphicsQuality);
    }

    // Збереження налаштувань
    public void Save()
    {
        PlayerPrefs.SetFloat("MasterVolume", MasterVolume);
        PlayerPrefs.SetInt("GraphicsQuality", GraphicsQuality);
        PlayerPrefs.Save();

        Debug.Log("Settings saved!");
    }

    // Завантаження налаштувань
    public void Load()
    {
        MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        GraphicsQuality = PlayerPrefs.GetInt(
            "GraphicsQuality",
            QualitySettings.GetQualityLevel()
        );

        SetVolume(MasterVolume);
        SetGraphicsQuality(GraphicsQuality);

        Debug.Log("Settings loaded!");
        Debug.Log("Volume: " + MasterVolume);
        Debug.Log("Graphics quality: " + GraphicsQuality);
    }
}

