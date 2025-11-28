using UnityEngine;

public class ItemObject : MonoBehaviour
{
    public ItemSO item;
    public int amount = 1;

    public AudioClip SoundPickUp;

    public void SetAmount(int newamount)
    {
        amount = newamount;
    }

    public void RandomAmount()
    {
        amount = Random.Range(1, item.maxStack + 1);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            other.GetComponent<Player>().inventory.AddItem(item, amount);
            PlayPickUpSound();
            Destroy(gameObject);
        }

    }

    private void PlayPickUpSound()
    {
        if (SoundPickUp != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySFX(SoundPickUp);
        }
    }

    public virtual void UseItem(Player player)
    {
        Debug.Log($"ใช้ไอเทม: {item.itemName}");
    }
}
