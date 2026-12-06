
using UnityEngine;

// Система досягнень реалізує інтерфейс ISubscriber
public class AchievementSystem : ISubscriber
{
    private int collectedItems = 0;

    public void UpdateUI()
    {
        collectedItems++;

        Debug.Log("Achievement progress: " + collectedItems + "/3");

        if (collectedItems >= 3)
        {
            Debug.Log("Achievement unlocked: Collector!");
        }
    }
}
