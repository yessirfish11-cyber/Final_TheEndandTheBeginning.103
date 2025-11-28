using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : Enemy
{
    public bool isChasing = false;
    private Player playerTarget;

    public float detectionRange = 15f;
    private void Update()
    {
        float distance = GetDistanPlayer();

        if (distance > detectionRange)
        {
            animator.SetBool("Attack", false);
            Move(Vector3.zero);
            return;
        }

        if (player == null)
        {
            animator.SetBool("Attack", false);
            Move(Vector3.zero);
            return;
        }
        Turn(player.transform.position - transform.position);

        timer -= Time.deltaTime;

        if (distance < 1.5)
        {
            Attack(player);
        }
        else
        {
            animator.SetBool("Attack", false);
            Vector3 direction = (player.transform.position - transform.position).normalized;
            Move(direction);
        }
    }

}

