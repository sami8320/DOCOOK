using UnityEngine;
using System.Collections.Generic;
using System;

public class IngredientInputManager : MonoBehaviour
{
    public static IngredientInputManager Instance;

    [Serializable]
    private class KeyBinding
    {
        public KeyCode key;
        public IngredientData ingredient;
    }

    [Serializable]
    private class CookingToolBinding
    {
        public KeyCode key;
        public string cookingTool;
    }

    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private List<KeyBinding> bindings = new();
    [SerializeField] private List<CookingToolBinding> cbindings = new();
    public List<IngredientData> currentIngredients = new();
    public string cookingTool;

    public bool isComplete;
    private bool isSelectCooingTool;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (isComplete) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Complete();
            return;
        }

        if (!isSelectCooingTool)
        {
            for (int i = 0; i < cbindings.Count; i++)
            {
                CookingToolBinding binding = cbindings[i];
                if (Input.GetKeyDown(binding.key))
                {
                    cookingTool = binding.cookingTool;
                    isSelectCooingTool = true;
                }
            }
        }

        else
        {
            for (int i = 0; i < bindings.Count; i++)
            {
                KeyBinding binding = bindings[i];
                if (Input.GetKeyDown(binding.key)) AddIngredient(binding.ingredient);
            }
        }
    }

    public void InitDish()
    {
        currentIngredients.Clear();
        isComplete = false;
        isSelectCooingTool = false;
        cookingTool = "";
    }

    private void AddIngredient(IngredientData ingredient)
    {
        currentIngredients.Add(ingredient);
        Debug.Log($"{ingredient.ingredientName} 추가");
        // 재료 UI 갱신 추가해야핢
    }    

    private void Complete()
    {
        Debug.Log("요리완성");
        isComplete = true;
    }
}
