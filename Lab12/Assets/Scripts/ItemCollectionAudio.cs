using UnityEngine;

public class ItemCollectionAudio : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip collectSound;

    private void OnEnable()
    {
        ItemCollector.OnItemCollected += HandleItemCollected;
    }

    private void OnDisable()
    {
        ItemCollector.OnItemCollected -= HandleItemCollected;
    }

    private void HandleItemCollected(string itemName)
    {
        if (audioSource != null && collectSound != null)
        {
            audioSource.PlayOneShot(collectSound);
        }

        Debug.Log("ItemCollectionAudio: Sound notification for " + itemName);
    }
}