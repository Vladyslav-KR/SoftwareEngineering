
using UnityEngine;

public class MeleeAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Player attacks with sword!");
    }
}
