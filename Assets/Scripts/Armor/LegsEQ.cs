using UnityEngine;

public class LegsEQ : ItemObject
{
    [Header("Legs Stats")]
    [SerializeField] private float SpeedBonus = 1.5f;
    public AudioClip SoundLegs;

    public void Equip(Player player)
    {
        player.movementSpeed += SpeedBonus;
        if (gameObject != null)
        {
            gameObject.SetActive(false);
        }

        Debug.Log($"{item.itemName} สวมใส่แล้ว! ได้รับ Speed Bonus: {SpeedBonus}");

        if (SoundLegs != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SoundLegs);
            Debug.Log($"Playing equip sound: {SoundLegs.name}");
        }
    }

    public void Unequip(Player player)
    {
        player.movementSpeed -= SpeedBonus;
        Debug.Log($"{item.itemName} ถูกถอดออก. สูญเสีย Speed Bonus: {SpeedBonus}");
    }
}
