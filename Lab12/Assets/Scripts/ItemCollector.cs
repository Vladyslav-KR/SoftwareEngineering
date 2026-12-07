
using UnityEngine;
using System;

public class ItemCollector : MonoBehaviour
{
    public static event Action<string> OnItemCollected;

    private void Update()
    {
        // Натиснення C імітує підбір предмета
        if (Input.GetKeyDown(KeyCode.C))
        {
            CollectItem("Health Potion");
        }
    }

    public void CollectItem(string itemName)
    {
        Debug.Log("Player collected: " + itemName);

        OnItemCollected?.Invoke(itemName);
    }
}
