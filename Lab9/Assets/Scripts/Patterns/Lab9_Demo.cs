
using UnityEngine;

public class Lab9_Demo : MonoBehaviour
{
    void Start()
    {
        // 1. Демонстрація Singleton
        Debug.Log("===== SINGLETON =====");

        GameManager.Instance.AddScore(10);
        Debug.Log("Current score: " + GameManager.Instance.score);

        GameManager.Instance.AddScore(20);
        Debug.Log("Updated score: " + GameManager.Instance.score);


        // 2. Демонстрація Observer
        Debug.Log("===== OBSERVER =====");

        EventManager eventManager = new EventManager();
        AchievementSystem achievement = new AchievementSystem();

        eventManager.Subscribe(achievement);

        // Імітація трьох зібраних предметів
        eventManager.NotifySubscribers();
        eventManager.NotifySubscribers();
        eventManager.NotifySubscribers();

        // Відписка від подій
        eventManager.Unsubscribe(achievement);
        eventManager.NotifySubscribers();
    }
}

