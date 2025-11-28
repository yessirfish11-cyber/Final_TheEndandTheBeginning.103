using UnityEngine;

public class SwordEQ : ItemObject
{
    [Header("Sword Stats")]
    public int DamageBonus = 50;
    public AudioClip SoundSword;

    private readonly Vector3 swordEquipRotation = new Vector3(90, 0, 0);

    public void Equip(Player player, Transform handTransform)
    {
        transform.parent = handTransform;

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(swordEquipRotation);

        player.Damage += DamageBonus;

        if (SoundSword == null)
        {
            Debug.LogWarning("WARNING: SoundSword is not assigned in the Inspector for this item!");
        }
        if (SoundSword != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SoundSword);
            Debug.Log($"Playing equip sound: {SoundSword.name}");
        }
    }

    public void Unequip(Player player)
    {
        player.Damage -= DamageBonus;
        transform.parent = null;
        gameObject.SetActive(false);
    }
}
