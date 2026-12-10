using System.Collections.Generic;
using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine;

[CreateAssetMenu(fileName = "DishData", menuName = "Scriptable Objects/DishData")]
public class DishData : ScriptableObject
{
    public string dishName;
    public int price;

    public List<IngredientData> RecipeData = new(); 
    public string CookingTool;

    [Header("주문 대사")] 
    public List<string> orderTexts = new();
}
