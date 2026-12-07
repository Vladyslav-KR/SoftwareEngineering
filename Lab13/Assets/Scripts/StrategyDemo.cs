using UnityEngine;

public class StrategyDemo : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            player.SetAttackStrategy(new PoisonAttack());
            player.PerformAttack();
        }
    }
}