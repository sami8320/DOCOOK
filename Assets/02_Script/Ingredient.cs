using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Ingredient : MonoBehaviour
{
    [SerializeField] IngredientData ingredientData;

    [SerializeField] private Image image;

    public void SetData(IngredientData data)
    {
        ingredientData = data;
        image.sprite = data.ingredientImage;
    }
}
