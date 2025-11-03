using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Cooking/Recipe")]
public class RecipeData : ScriptableObject
{
    public List<ItemData> ingredients;
    public ItemData resultDish;
    public float cookingTime;
}