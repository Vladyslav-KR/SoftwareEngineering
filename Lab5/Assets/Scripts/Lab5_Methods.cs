
using UnityEngine;
using System;

public class Lab5_Methods : MonoBehaviour
{
    void Start()
    {
        // Завдання 1: Метод без параметрів
        Hello();

        // Завдання 2: Метод із параметром
        GreetUser("Anna");
        GreetUser("Bohdan");
        GreetUser("Ira");

        // Завдання 3: Метод, який повертає значення
        int product = Multiply(5, 4);
        Debug.Log("Multiply: " + product);

        // Завдання 4: Використання out
        Square(6, out int squareResult);
        Debug.Log("Square: " + squareResult);

        // Додаткова демонстрація ref
        int number = 10;
        Increase(ref number);
        Debug.Log("After ref: " + number);

        // Завдання 5: Сума парних елементів масиву
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8 };
        Debug.Log("Sum of even numbers: " + SumEven(numbers));

        // Завдання 6: Мінімум, максимум і середнє
        int a = 12, b = 25, c = 8;

        Debug.Log("Minimum: " + FindMin(a, b, c));
        Debug.Log("Maximum: " + FindMax(a, b, c));
        Debug.Log("Average: " + FindAverage(a, b, c));
    }

    // Метод без параметрів
    void Hello()
    {
        Debug.Log("Hello, World!");
    }

    // Метод із параметром
    void GreetUser(string name)
    {
        Debug.Log("Hello, " + name + "!");
    }

    // Метод повертає добуток двох чисел
    int Multiply(int a, int b)
    {
        return a * b;
    }

    // Метод використовує out для повернення квадрата числа
    void Square(int value, out int result)
    {
        result = value * value;
    }

    // Метод використовує ref для зміни переданої змінної
    void Increase(ref int value)
    {
        value++;
    }

    // Метод обчислює суму парних елементів масиву
    int SumEven(int[] numbers)
    {
        int sum = 0;

        foreach (int n in numbers)
        {
            if (n % 2 == 0)
                sum += n;
        }

        return sum;
    }

    // Пошук мінімального числа
    int FindMin(int a, int b, int c)
    {
        return Mathf.Min(a, b, c);
    }

    // Пошук максимального числа
    int FindMax(int a, int b, int c)
    {
        return Mathf.Max(a, b, c);
    }

    // Обчислення середнього арифметичного
    float FindAverage(int a, int b, int c)
    {
        return (a + b + c) / 3f;
    }
}

