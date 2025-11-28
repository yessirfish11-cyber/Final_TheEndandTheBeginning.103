using UnityEngine;

public class BodyEQ : ItemObject    
{
    [Header("Body Stats")]
    [SerializeField] private int DefenseBonus = 15;
    public AudioClip SoundBody;
    public void Equip(Player player)
    {
        player.Deffent += DefenseBonus;
        if (gameObject != null)
        {
            gameObject.SetActive(false);
        }

        Debug.Log($"{item.itemName} สวมใส่แล้ว! ได้รับ Defense Bonus: {DefenseBonus}");

        if (SoundBody != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SoundBody);
            Debug.Log($"Playing equip sound: {SoundBody.name}");
        }
    }
    public void Unequip(Player player)
    {
        player.Deffent -= DefenseBonus;
        Debug.Log($"{item.itemName} ถูกถอดออก. สูญเสีย Defense Bonus: {DefenseBonus}");
    }
}
