
using UnityEngine;

public class Lab3_ControlFlow : MonoBehaviour
{
    void Start()
    {
        // 1. Оператор if
        int score = 15;

        if (score > 10)
        {
            Debug.Log("Score is greater than 10");
        }

        // 2. Оператор if...else
        int health = 8;

        if (health > 10)
        {
            Debug.Log("Health is high");
        }
        else
        {
            Debug.Log("Health is low or equal to 10");
        }

        // 3. Оператор switch
        int level = 2;

        switch (level)
        {
            case 1:
                Debug.Log("Easy");
                break;
            case 2:
                Debug.Log("Medium");
                break;
            case 3:
                Debug.Log("Hard");
                break;
            default:
                Debug.Log("Invalid level");
                break;
        }

        // 4. Цикл for: числа від 1 до 5
        for (int i = 1; i <= 5; i++)
        {
            Debug.Log("For: " + i);
        }

        // 5. Цикл while: числа від 5 до 1
        int counter = 5;

        while (counter >= 1)
        {
            Debug.Log("While: " + counter);
            counter--;
        }

        // 6. Цикл do...while
        int inputNumber = 3;

        do
        {
            Debug.Log("Input number: " + inputNumber);
            inputNumber--;
        }
        while (inputNumber > 0);

        // 7. Сума парних чисел від 1 до 50
        int sum = 0;

        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 == 0)
            {
                sum += i;
            }
        }

        Debug.Log("Sum of even numbers from 1 to 50: " + sum);
    }
}

