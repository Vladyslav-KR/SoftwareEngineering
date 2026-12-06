
using UnityEngine;

// Клас Student
public class Student
{
    private string name;
    private int age;
    private double grade;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    public double Grade
    {
        get { return grade; }
        set { grade = value; }
    }

    public Student(string n, int a, double g)
    {
        name = n;
        age = a;
        grade = g;
    }

    public void ShowInfo()
    {
        Debug.Log("Student: " + Name +
                  ", Age: " + Age +
                  ", Grade: " + Grade);
    }
}

// Самостійне завдання 1 і 3: клас Car
public class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public int Mileage { get; set; }

    // Конструктор класу Car
    public Car(string brand, int year, int mileage)
    {
        Brand = brand;
        Year = year;
        Mileage = mileage;
    }

    // Метод збільшення пробігу
    public void Drive()
    {
        Mileage += 10;
        Debug.Log(Brand + " drove 10 km. Mileage: " + Mileage + " km");
    }
}

// Самостійне завдання 2: клас Book
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    // Метод виведення інформації про книгу
    public void DisplayInfo()
    {
        Debug.Log("Book: " + Title +
                  ", Author: " + Author +
                  ", Year: " + Year);
    }
}

// Основний клас Unity
public class Lab6_Classes : MonoBehaviour
{
    void Start()
    {
        // Самостійні завдання 1 і 3
        Car car = new Car("Toyota", 2020, 50000);

        Debug.Log("Initial mileage: " + car.Mileage + " km");
        car.Drive();
        car.Drive();

        // Самостійні завдання 2 і 4
        Book[] books =
        {
            new Book("The Hobbit", "J.R.R. Tolkien", 1937),
            new Book("1984", "George Orwell", 1949),
            new Book("Dune", "Frank Herbert", 1965)
        };

        // Виведення інформації про книги
        foreach (Book book in books)
        {
            book.DisplayInfo();
        }
    }
}
