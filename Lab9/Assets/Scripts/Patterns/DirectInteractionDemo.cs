
using UnityEngine;

// Демонстрація прямої взаємодії без Observer
public class DirectInteractionDemo : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("===== DIRECT INTERACTION =====");

        PlayerDirect player = new PlayerDirect();

        player.CollectItem();
    }
}

// Клас гравця напряму звертається до інших класів
public class PlayerDirect
{
    private InventoryDirect inventory = new InventoryDirect();
    private UIDirect ui = new UIDirect();
    private LogDirect log = new LogDirect();

    public void CollectItem()
    {
        Debug.Log("Player collected an item.");

        inventory.AddItem();
        ui.UpdateInventory();
        log.WriteMessage();
    }
}

public class InventoryDirect
{
    public void AddItem()
    {
        Debug.Log("Item added to inventory.");
    }
}

public class UIDirect
{
    public void UpdateInventory()
    {
        Debug.Log("UI updated.");
    }
}

public class LogDirect
{
    public void WriteMessage()
    {
        Debug.Log("Event recorded in log.");
    }
}

