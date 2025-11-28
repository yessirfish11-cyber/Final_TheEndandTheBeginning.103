using UnityEngine;
using System.Collections;

public class Enemy : Character
{
    protected enum State { idel, cheses, attack, death }

    [SerializeField]
    protected float TimeToAttack = 1f;
    protected State currentState = State.idel;
    protected float timer = 0f;

    private Collider col;

    private float deathAnimationDuration = 3f;
    public AudioClip DeathSound;

    public LootDrop[] possibleDrops;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    private void Update()
    {
        if (player == null)
        {
            animator.SetBool("Attack", false);
            return;
        }

        if (currentState == State.death)
        {
            animator.SetBool("Attack", false);
            return;
        }

        Turn(player.transform.position - transform.position);
        timer -= Time.deltaTime;

        if (GetDistanPlayer() < 1.5)
        {
            Attack(player);
        }
        else
        {
            animator.SetBool("Attack", false);
        }
    }


    protected override void Turn(Vector3 direction)
    {
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = lookRotation;
    }
    protected virtual void Attack(Player _player)
    {
        if (timer <= 0)
        {
            _player.TakeDamage(Damage);
            animator.SetBool("Attack", true);
            Debug.Log($"{Name} attacks {_player.Name} for {Damage} damage.");
            timer = TimeToAttack;
        }

    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
    }

    protected void DropLoot()
    {
        if (possibleDrops == null || possibleDrops.Length == 0)
            return;

        foreach (LootDrop loot in possibleDrops)
        {
            if (Random.value <= loot.dropChance)
            {
                int amountToDrop = loot.dropAmount;

                if (amountToDrop > 0)
                {
                    if (loot.item.gamePrefab != null)
                    {
                        Vector3 dropPosition = transform.position;
                        GameObject itemDrop = Instantiate(loot.item.gamePrefab, dropPosition, Quaternion.identity);

                        Debug.Log($"Dropped {amountToDrop} x {loot.item.itemName} at {dropPosition}");
                    }
                    else
                    {
                        Debug.LogWarning($"Item {loot.item.itemName} has no World Prefab assigned (using gamePrefab field)!");
                    }
                }
            }
        }
    }

    public override void Die()
    {
        animator.SetTrigger("Death");

        if (rb != null)
        {
            rb.isKinematic = true;
        }

        if (col != null)
        {
            col.enabled = false;
        }
        currentState = State.death;
        StartCoroutine(HandleDeath());

    }

    private IEnumerator HandleDeath()
    {
        if (DeathSound != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(DeathSound);
            Debug.Log($"Playing death sound for {Name}");
        }

        yield return new WaitForSeconds(deathAnimationDuration);
        DropLoot();
        base.Die();
    }

}
