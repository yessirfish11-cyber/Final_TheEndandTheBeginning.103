using UnityEngine;

public class PoisonEnemy : EnemyMove
{
    [Header("Poison Setting")]
    [SerializeField]
    private int PoisonDamagePerTick = 5;
    [SerializeField]
    private float PoisonDuration = 5f;

    protected override void Attack(Player _player)
    {
        if (timer <= 0)
        {
            _player.TakeDamage(Damage);

            // 'ApplyPoison' will create a Poison 'Object' and add it to the 'Player' List.
            _player.ApplyPoison(PoisonDamagePerTick, PoisonDuration);

            animator.SetBool("Attack", true);
            Debug.Log($"{Name} attacks {_player.Name} for {Damage} damage and applies poison.");
            timer = TimeToAttack;
        }
    }

}
