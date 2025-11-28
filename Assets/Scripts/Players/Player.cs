using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEditor.Progress;


public class Player : Character
{
    [Header("Hand setting")]
    public Transform RightHand;
    public Transform LeftHand;

    public ItemObject currentWeaponModel;
    public ItemObject currentShieldModel;

    public ItemObject currentHeadModel;
    public ItemObject currentBodyModel;
    public ItemObject currentLegsModel;

    public Inventory inventory;

    private Coroutine poisonCoroutine;

    Vector3 _inputDirection;
    bool _isAttacking = false;
    bool _isInteract = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        health = maxHealth;
    }

    public void FixedUpdate()
    {
        Move(_inputDirection);
        Turn(_inputDirection);
        Attack(_isAttacking);
        Interact(_isInteract);
    }
    public void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        _inputDirection = new Vector3(x, 0, y);
        if (Input.GetMouseButtonDown(0))
        {
            _isAttacking = true;
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            _isInteract = true;
        }

    }

    public void ApplyPoison(int damagePerTick, float duration)
    {
        if (poisonCoroutine != null)
        {
            StopCoroutine(poisonCoroutine);
        }

        poisonCoroutine = StartCoroutine(PoisonEffect(damagePerTick, duration));
        Debug.Log($"{Name} is poisoned! {damagePerTick} damage/sec for {duration} seconds.");
    }

    private IEnumerator PoisonEffect(int damagePerTick, float duration)
    {
        float endTime = Time.time + duration;

        // ตราบใดที่เวลายังไม่หมด
        while (Time.time < endTime)
        {
            TakeDamage(damagePerTick);
            yield return new WaitForSeconds(1f);
        }

        Debug.Log($"{Name} is no longer poisoned.");
        poisonCoroutine = null; 
    }
    public void Attack(bool isAttacking)
    {
        if (isAttacking)
        {
            animator.SetTrigger("Attack");
            var e = InFront as Idestoryable;
            if (e != null)
            {
                e.TakeDamage(Damage);
                Debug.Log($"{gameObject.name} attacks for {Damage} damage.");
            }
            _isAttacking = false;
        }
    }
    private void Interact(bool interactable)
    {
        if (interactable)
        {
            IInteractable e = InFront as IInteractable;
            if (e != null)
            {
                e.Interact(this);
            }
            _isInteract = false;

        }
    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        GameManager._instance.UpdateHealthBar(health, maxHealth);
    }

    public override void Heal(int amount)
    {
        base.Heal(amount);
        GameManager._instance.UpdateHealthBar(health, maxHealth);
    }

    public void EquipModel(ItemSO itemSO, ItemObject newModel)
    {
        if (newModel == null) return;

        UnequipModel(itemSO.equipmentType);

        if (itemSO.equipmentType == ItemSO.EquipmentType.Weapon)
        {
            SwordEQ swordComponent = newModel.GetComponent<SwordEQ>();
            if (swordComponent != null)
            {
                swordComponent.Equip(this, RightHand);
                currentWeaponModel = swordComponent;
                Debug.Log($"Sword Equipped. Current Weapon set: {currentWeaponModel.name}");
            }
        }
        else if (itemSO.equipmentType == ItemSO.EquipmentType.Shield)
        {
            Shield shieldComponent = newModel.GetComponent<Shield>();
            if (shieldComponent != null)
            {
                shieldComponent.Equip(this, LeftHand);
                currentShieldModel = shieldComponent;
                Debug.Log($"Shield Equipped. currentShieldModel set to: {currentShieldModel.name}");
            }
            else
            {
                Debug.LogError("Error: Cannot find Shield component on the instantiated model.");
            }
        }
        else if (itemSO.equipmentType == ItemSO.EquipmentType.Head)
        {
            HeadEQ headComponent = newModel.GetComponent<HeadEQ>();
            if (headComponent != null)
            {
                headComponent.Equip(this); 
                currentHeadModel = headComponent;

                newModel.gameObject.SetActive(false);
                Debug.Log($"Head Equipped: {itemSO.itemName}");
            }
        }

        else if (itemSO.equipmentType == ItemSO.EquipmentType.Body)
        {
            BodyEQ bodyComponent = newModel.GetComponent<BodyEQ>();
            if (bodyComponent != null)
            {
                bodyComponent.Equip(this);
                currentBodyModel = bodyComponent;
                newModel.gameObject.SetActive(false);
                Debug.Log($"Body Equipped: {itemSO.itemName}");
            }
        }

        else if (itemSO.equipmentType == ItemSO.EquipmentType.Legs)
        {
            LegsEQ legsComponent = newModel.GetComponent<LegsEQ>();
            if (legsComponent != null)
            {
                legsComponent.Equip(this);
                currentLegsModel = legsComponent;
                newModel.gameObject.SetActive(false);
                Debug.Log($"Legs Equipped: {itemSO.itemName}");
            }
        }
        else
        {
            Debug.LogWarning($"EquipModel called for unhandled EquipmentType: {itemSO.equipmentType}");
        }

    }


    public void UnequipModel(ItemSO.EquipmentType type)
    {
        if (type == ItemSO.EquipmentType.Weapon && currentWeaponModel != null)
        {
            GameObject modelToDestroy = currentWeaponModel.gameObject;
            currentWeaponModel = null;

            if (modelToDestroy != null)
            {
                Destroy(modelToDestroy);
                Debug.Log($"Weapon model destroyed: {modelToDestroy.name}");
            }
        }
        else if (type == ItemSO.EquipmentType.Shield && currentShieldModel != null)
        {
            GameObject modelToDestroy = currentShieldModel.gameObject;
            currentShieldModel = null;

            if (modelToDestroy != null)
            {
                Destroy(modelToDestroy);
                Debug.Log($"Shield model destroyed: {modelToDestroy.name}");
            }
        }

        if (type == ItemSO.EquipmentType.Head && currentHeadModel != null)
        {
            if (currentHeadModel is HeadEQ head)
            {
                head.Unequip(this);
            }
            Destroy(currentHeadModel.gameObject);
            currentHeadModel = null;
        }

        else if (type == ItemSO.EquipmentType.Body && currentBodyModel != null)
        {
            if (currentBodyModel is BodyEQ body)
            {
                body.Unequip(this);
            }
            Destroy(currentBodyModel.gameObject);
            currentBodyModel = null;
        }

        else if (type == ItemSO.EquipmentType.Legs && currentLegsModel != null)
        {
            if (currentLegsModel is LegsEQ legs)
            {
                legs.Unequip(this);
            }
            Destroy(currentLegsModel.gameObject);
            currentLegsModel = null;
        }
    }
}
