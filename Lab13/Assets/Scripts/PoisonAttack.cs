using UnityEngine;

public class PoisonAttack : IAttackStrategy
{
    public void Attack()
    {
        Debug.Log("Player uses poison attack!");
    }
}
