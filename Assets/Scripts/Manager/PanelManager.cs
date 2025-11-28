using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PanelManager : MonoBehaviour
{
    public GameObject inventoryPanel;
    public GameObject craftPanel;
    public GameObject equipmentPanel;

    private void Start()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }

        if (equipmentPanel != null)
        {
            equipmentPanel.SetActive(false);
        }

        if (craftPanel != null)
        {
            craftPanel.SetActive(false);
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            bool newActiveState = inventoryPanel != null && !inventoryPanel.activeSelf;

            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(newActiveState);
            }
            if (equipmentPanel != null)
            {
                equipmentPanel.SetActive(newActiveState);
            }

            if (newActiveState && craftPanel != null)
            {
                craftPanel.SetActive(false);
            }
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            if (craftPanel != null)
            {
                craftPanel.SetActive(!craftPanel.activeSelf);
            }
        }
    }
}
