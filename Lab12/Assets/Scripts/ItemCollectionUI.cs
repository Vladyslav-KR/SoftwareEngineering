using UnityEngine;

public class ItemCollectionUI : MonoBehaviour
{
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
        Debug.Log("ItemCollectionUI: Received item — " + itemName);
    }
}