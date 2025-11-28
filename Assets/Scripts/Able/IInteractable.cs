using UnityEngine;

public interface IInteractable
{
    bool isInteractable { get; set; }
    void Interact(Player player);
}
