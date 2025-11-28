using UnityEngine;

public class HeadEQ : ItemObject
{
    [Header("Head Stats")]
    [SerializeField] private int HealthBonus = 25;
    public AudioClip SoundHead;

    public void Equip(Player player)
    {
        player.maxHealth += HealthBonus;
        player.health += HealthBonus;

        if (gameObject != null)
        {
            gameObject.SetActive(false);
        }

        Debug.Log($"{item.itemName} สวมใส่แล้ว! ได้รับ Health Bonus: {HealthBonus}");

        if (SoundHead != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SoundHead);
            Debug.Log($"Playing equip sound: {SoundHead.name}");
        }
    }

    public void Unequip(Player player)
    {
        player.maxHealth -= HealthBonus;

        if (player.health > player.maxHealth)
        {
            player.health = player.maxHealth;
        }

        Debug.Log($"{item.itemName} ถูกถอดออก. สูญเสีย Health Bonus: {HealthBonus}");
    }
}
