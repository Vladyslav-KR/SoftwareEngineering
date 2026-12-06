

using UnityEngine;

// Базовий клас Character
public class Character
{
    public string name;
    public int health;

    // Конструктор базового класу
    public Character(string name, int health)
    {
        this.name = name;
        this.health = health;
    }

    // Метод виведення інформації
    public void ShowInfo()
    {
        Debug.Log("Name: " + name + ", Health: " + health);
    }

    // Віртуальний метод
    public virtual void Action()
    {
        Debug.Log(name + " performs an action.");
    }
}

// Похідний клас Warrior
public class Warrior : Character
{
    public int strength;

    public Warrior(string name, int health, int strength)
        : base(name, health)
    {
        this.strength = strength;
    }

    // Метод атаки
    public void Attack()
    {
        Debug.Log(name + " attacks! Strength: " + strength);
    }

    // Перевизначення методу Action
    public override void Action()
    {
        Debug.Log("Warrior attacks!");
    }

    // Використання base
    public void ShowDetails()
    {
        base.ShowInfo();
        Debug.Log("Strength: " + strength);
    }
}

// Похідний клас Mage
public class Mage : Character
{
    public int mana;

    public Mage(string name, int health, int mana)
        : base(name, health)
    {
        this.mana = mana;
    }

    // Метод використання заклинання
    public void CastSpell()
    {
        Debug.Log(name + " casts a spell! Mana: " + mana);
    }

    // Перевизначення методу Action
    public override void Action()
    {
        Debug.Log("Mage casts a spell!");
    }

    // Використання base
    public void ShowDetails()
    {
        base.ShowInfo();
        Debug.Log("Mana: " + mana);
    }
}


// Основний клас Unity
public class Lab7_Inheritance : MonoBehaviour
{
    void Start()
    {
        // Створення об'єктів
        Warrior warrior = new Warrior("Aragorn", 120, 80);
        Mage mage = new Mage("Gandalf", 90, 100);

        // Завдання 1–2. Виклик методів класів
        warrior.ShowInfo();
        warrior.Attack();

        mage.ShowInfo();
        mage.CastSpell();

        // Завдання 3. Демонстрація поліморфізму
        Character character1 = warrior;
        Character character2 = mage;

        character1.Action();
        character2.Action();

        // Завдання 4. Використання base
        warrior.ShowDetails();
        mage.ShowDetails();

        // Завдання 5. Масив об'єктів базового класу
        Character[] characters = { warrior, mage };

        foreach (Character character in characters)
        {
            character.Action();
        }
    }
}
