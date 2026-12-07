
using UnityEngine;

public class Player : MonoBehaviour
{
    private IAttackStrategy currentAttack;

    private void Start()
    {
        SetAttackStrategy(new MeleeAttack());
        Debug.Log("Player is ready. Default attack: Melee");
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SetAttackStrategy(new MeleeAttack());
            PerformAttack();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetAttackStrategy(new RangedAttack());
            PerformAttack();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetAttackStrategy(new MagicAttack());
            PerformAttack();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SetAttackStrategy(new ExplosiveAttack());
            PerformAttack();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SetAttackStrategy(new PoisonAttack());
            PerformAttack();
        }
    }


    public void SetAttackStrategy(IAttackStrategy strategy)
    {
        currentAttack = strategy;
    }

    public void PerformAttack()
    {
        if (currentAttack != null)
        {
            currentAttack.Attack();
        }
    }
}

