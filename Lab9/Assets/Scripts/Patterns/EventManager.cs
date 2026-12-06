
using System.Collections.Generic;
using UnityEngine;

// Менеджер подій для патерна Observer
public class EventManager
{
    private List<ISubscriber> subscribers = new List<ISubscriber>();

    // Підписка на подію
    public void Subscribe(ISubscriber subscriber)
    {
        if (!subscribers.Contains(subscriber))
        {
            subscribers.Add(subscriber);
            Debug.Log("Subscriber added.");
        }
    }

    // Відписка від події
    public void Unsubscribe(ISubscriber subscriber)
    {
        if (subscribers.Remove(subscriber))
        {
            Debug.Log("Subscriber removed.");
        }
    }

    // Сповіщення всіх підписників
    public void NotifySubscribers()
    {
        foreach (ISubscriber subscriber in subscribers)
        {
            subscriber.UpdateUI();
        }
    }
}
