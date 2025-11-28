using UnityEngine;
using System.Collections.Generic;
using System.Collections;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Crafting/Create New Recipe", order = 0)]
public class CraftRecipe : ScriptableObject
{
    [Header("Recipr")]
    public ItemSO[] recipeItems = new ItemSO[9];

    [Header("Output Item")]
    public ItemSO outputItem;
    public int outputStack = 1;
}
