
using UnityEngine;

public class ItemCollectionStats : MonoBehaviour
{
    private int collectedItems = 0;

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
        collectedItems++;

        Debug.Log("Statistics: Collected items: " + collectedItems);
    }
}
