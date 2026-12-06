

using UnityEngine;

// Базовий клас Vehicle
public class Vehicle
{
    public virtual void Move()
    {
        Debug.Log("Vehicle is moving.");
    }
}

// Похідний клас Car
public class Car : Vehicle
{
    public int EnginePower { get; set; }

    public Car(int enginePower)
    {
        EnginePower = enginePower;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log("Car is driving. Engine power: " + EnginePower + " HP.");
    }
}

// Похідний клас Bicycle
public class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }

    public Bicycle(int numberOfGears)
    {
        NumberOfGears = numberOfGears;
    }

    public override void Move()
    {
        base.Move();
        Debug.Log("Bicycle is riding. Number of gears: " + NumberOfGears + ".");
    }
}
