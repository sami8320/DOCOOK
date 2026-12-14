using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DishData", menuName = "Scriptable Objects/DishData")]
public class DishData : ScriptableObject
{
    public string dishName;
    public int price;
    public int level;

    public List<IngredientData> RecipeData = new(); 
    public string CookingTool;
    public Sprite cookImage;

    [Header("주문 대사")] 
    public List<string> orderTexts = new();
}
