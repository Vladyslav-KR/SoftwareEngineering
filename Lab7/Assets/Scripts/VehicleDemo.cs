
using UnityEngine;

public class VehicleDemo : MonoBehaviour
{
    void Start()
    {
        // Створення об'єктів
        Car car = new Car(150);
        Bicycle bicycle = new Bicycle(21);

        // Масив об'єктів базового класу
        Vehicle[] vehicles = { car, bicycle };

        // Демонстрація поліморфізму
        foreach (Vehicle vehicle in vehicles)
        {
            vehicle.Move();
        }

        // Виведення додаткових властивостей
        Debug.Log("Car engine power: " + car.EnginePower + " HP");
        Debug.Log("Bicycle gears: " + bicycle.NumberOfGears);
    }
}
