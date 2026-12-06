
using UnityEngine;
using System.Collections.Generic;

public class Lab4_Arrays : MonoBehaviour
{
    void Start()
    {
        // Завдання 1: Масив із 5 чисел
        int[] numbers = { 12, 25, 8, 40, 15 };

        Debug.Log("=== ARRAY ===");

        for (int i = 0; i < numbers.Length; i++)
        {
            Debug.Log("Element " + i + ": " + numbers[i]);
        }

        // Завдання 2: Сума, середнє та максимум
        int sum = 0;
        int max = numbers[0];

        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];

            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        float average = (float)sum / numbers.Length;

        Debug.Log("Sum: " + sum);
        Debug.Log("Average: " + average);
        Debug.Log("Maximum: " + max);

        // Завдання 3: Масив імен
        string[] names = { "Anna", "Bohdan", "Ira" };

        Debug.Log("=== NAMES ===");

        foreach (string name in names)
        {
            Debug.Log("Hello, " + name);
        }

        // Завдання 4: Робота зі списком List<int>
        List<int> prices = new List<int>();

        prices.Add(10);
        prices.Add(20);
        prices.Add(30);
        prices.Add(15);
        prices.Add(5);

        Debug.Log("=== LIST ===");
        Debug.Log("Count: " + prices.Count);

        prices.Remove(20);

        Debug.Log("List after Remove:");

        foreach (int price in prices)
        {
            Debug.Log(price);
        }

        // Завдання 5: Пошук і фільтрація
        if (prices.Contains(20))
        {
            Debug.Log("Value found");
        }
        else
        {
            Debug.Log("Value not found");
        }

        List<int> results = new List<int>();

        foreach (int price in prices)
        {
            if (price > 10)
            {
                results.Add(price);
            }
        }

        Debug.Log("Values greater than 10:");

        foreach (int result in results)
        {
            Debug.Log(result);
        }

        // Завдання 6: Середнє значення оцінок
        List<int> grades = new List<int>()
        {
            90, 85, 95, 80, 87
        };

        int gradesSum = 0;

        foreach (int grade in grades)
        {
            gradesSum += grade;
        }

        float gradesAverage = (float)gradesSum / grades.Count;

        Debug.Log("=== STUDENT GRADES ===");
        Debug.Log("Average = " + gradesAverage);

        if (gradesAverage >= 90)
        {
            Debug.Log("Grade: Excellent");
        }
        else if (gradesAverage >= 75)
        {
            Debug.Log("Grade: Good");
        }
        else if (gradesAverage >= 60)
        {
            Debug.Log("Grade: Satisfactory");
        }
        else
        {
            Debug.Log("Grade: Failed");
        }
    }
}


