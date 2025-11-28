using UnityEngine;

public class Potion : ItemObject
{
    public AudioClip HealSound;
    public override void UseItem(Player player)
    {
        if (item is PotionItemSO potionItemSO)
        {
            player.Heal(potionItemSO.healAmount);
            Debug.Log($"ผู้เล่นใช้ {item.itemName} ฟื้นฟูพลังชีวิต {potionItemSO.healAmount}");
            PlayHealSound();
        }
        else
        {
            Debug.LogWarning($"ไอเทม {item.itemName} ไม่ใช่ PotionItemSO แต่ถูกเรียกใช้ด้วย PotionObject");
        }
        Destroy(gameObject);
    }

    private void PlayHealSound()
    {
        if (HealSound != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(HealSound);
            Debug.Log($"Playing heal sound: {HealSound.name}");
        }
    }
}
