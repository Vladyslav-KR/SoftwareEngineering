
using UnityEngine;

public class SettingsTester : MonoBehaviour
{
    private void Start()
    {
        SettingsManager.Instance.SetVolume(0.5f);
        SettingsManager.Instance.SetGraphicsQuality(1);

        SettingsManager.Instance.Save();

        Debug.Log("Test settings saved!");
    }
}
