using UnityEngine;

public class Shield : ItemObject
{
    public int DeffentBonus = 30;
    public AudioClip SoundShield;

    private readonly Vector3 shieldEquipRotation = new Vector3(0, 0, 0);

    public void Equip(Player player, Transform handTransform)
    {
        transform.parent = handTransform;

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(shieldEquipRotation);

        player.Deffent += DeffentBonus;

        if (SoundShield != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SoundShield);
            Debug.Log($"Playing equip sound: {SoundShield.name}");
        }
    }

    public void Unequip(Player player)
    {
        player.Deffent -= DeffentBonus;

        transform.parent = null;

        gameObject.SetActive(false);
    }
}
