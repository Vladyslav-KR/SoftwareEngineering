using UnityEngine;

public class ExplosiveAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Player throws an explosive bomb!");
    }
}