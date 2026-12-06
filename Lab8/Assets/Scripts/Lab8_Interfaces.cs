

using System.Collections.Generic;
using UnityEngine;

// ==========================================
// 1. ІНТЕРФЕЙС IDamageable
// ==========================================

public interface IDamageable
{
    void TakeDamage(int amount);
}

// Клас Enemy реалізує IDamageable
public class Enemy : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Enemy took " + amount + " damage!");
    }
}

// Клас Player реалізує IDamageable
public class Player : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Player lost " + amount + " HP!");
    }
}

// Клас Boss реалізує IDamageable
public class Boss : IDamageable
{
    public void TakeDamage(int amount)
    {
        Debug.Log("Boss enraged! Damage received: " + amount);
    }
}


// ==========================================
// 2. АБСТРАКТНИЙ КЛАС WEAPON
// ==========================================

public abstract class Weapon
{
    protected string name;

    public Weapon(string name)
    {
        this.name = name;
    }

    public abstract void Attack();

    public void ShowInfo()
    {
        Debug.Log("Weapon: " + name);
    }
}

// Похідний клас Sword
public class Sword : Weapon
{
    public Sword(string name) : base(name)
    {
    }

    public override void Attack()
    {
        Debug.Log("Swing sword!");
    }
}

// Похідний клас Bow
public class Bow : Weapon
{
    public Bow(string name) : base(name)
    {
    }

    public override void Attack()
    {
        Debug.Log("Shoot arrow!");
    }
}


// ==========================================
// 3. ДОДАТКОВЕ ЗАВДАННЯ: ІНТЕРФЕЙСИ
// ==========================================

public interface IMovable
{
    void Move();
}

public interface IAttackable
{
    void Attack();
}

// Клас Character реалізує два інтерфейси
public class Character : IMovable, IAttackable
{
    public void Move()
    {
        Debug.Log("Character is moving.");
    }

    public void Attack()
    {
        Debug.Log("Character is attacking.");
    }
}


// ==========================================
// 4. САМОСТІЙНА РОБОТА: IINTERACTABLE
// ==========================================

public interface IInteractable
{
    void Interact();
}

// Клас Door
public class Door : IInteractable
{
    public void Interact()
    {
        Debug.Log("The door opens.");
    }
}

// Клас Chest
public class Chest : IInteractable
{
    public void Interact()
    {
        Debug.Log("The chest opens. Items found!");
    }
}

// Клас NPC
public class NPC : IInteractable
{
    public void Interact()
    {
        Debug.Log("You interact with the NPC.");
    }

    public void Talk()
    {
        Debug.Log("NPC: Hello, traveler!");
    }
}


// ==========================================
// 5. САМОСТІЙНА РОБОТА: SHAPE
// ==========================================

// Абстрактний клас Shape
public abstract class Shape
{
    public abstract float GetArea();
}

// Клас Circle
public class Circle : Shape
{
    private float radius;

    public Circle(float radius)
    {
        this.radius = radius;
    }

    public override float GetArea()
    {
        return Mathf.PI * radius * radius;
    }
}

// Клас Rectangle
public class Rectangle : Shape
{
    private float width;
    private float height;

    public Rectangle(float width, float height)
    {
        this.width = width;
        this.height = height;
    }

    public override float GetArea()
    {
        return width * height;
    }
}


// ==========================================
// 6. ОСНОВНИЙ КЛАС UNITY
// ==========================================

public class Lab8_Interfaces : MonoBehaviour
{
    void Start()
    {
        // Завдання 1-3. Робота з IDamageable
        Debug.Log("===== IDamageable INTERFACE =====");

        List<IDamageable> characters = new List<IDamageable>
        {
            new Player(),
            new Enemy(),
            new Boss()
        };

        foreach (IDamageable character in characters)
        {
            character.TakeDamage(20);
        }


        // Завдання 4-5. Абстрактний клас Weapon
        Debug.Log("===== ABSTRACT CLASS WEAPON =====");

        Weapon sword = new Sword("Excalibur");
        Weapon bow = new Bow("Longbow");

        sword.ShowInfo();
        sword.Attack();

        bow.ShowInfo();
        bow.Attack();


        // Завдання 6. Масив Weapon[]
        Debug.Log("===== WEAPON POLYMORPHISM =====");

        Weapon[] weapons =
        {
            new Sword("Steel Sword"),
            new Bow("Hunter Bow")
        };

        foreach (Weapon weapon in weapons)
        {
            weapon.Attack();
        }


        // Завдання 7. Інтерфейси IMovable та IAttackable
        Debug.Log("===== MULTIPLE INTERFACES =====");

        Character hero = new Character();

        hero.Move();
        hero.Attack();


        // Самостійна робота. Інтерфейс IInteractable
        Debug.Log("===== IINTERACTABLE =====");

        IInteractable[] interactableObjects =
        {
            new Door(),
            new Chest(),
            new NPC()
        };

        foreach (IInteractable obj in interactableObjects)
        {
            obj.Interact();
        }

        NPC npc = new NPC();
        npc.Talk();


        // Самостійна робота. Абстрактний клас Shape
        Debug.Log("===== ABSTRACT CLASS SHAPE =====");

        Shape[] shapes =
        {
            new Circle(5f),
            new Rectangle(4f, 6f),
            new Circle(3f),
            new Rectangle(2f, 8f)
        };

        foreach (Shape shape in shapes)
        {
            Debug.Log("Area: " + shape.GetArea().ToString("F2"));
        }
    }
}
