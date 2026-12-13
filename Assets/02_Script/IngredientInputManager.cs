using UnityEngine;
using System.Collections.Generic;
using System;
using DG.Tweening;

public class IngredientInputManager : MonoBehaviour
{
    public static IngredientInputManager Instance;

    [SerializeField] private Ingredient ingredientPrefab;
    [SerializeField] private RectTransform spawnPoint;
    [SerializeField] private RectTransform spawnPoint2;
    [SerializeField] private Vector2 randomOffset = new Vector2(12f, 12f);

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
        public GameObject ToolObject;
    }

    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private List<KeyBinding> bindings = new();
    [SerializeField] private List<CookingToolBinding> cbindings = new();
    public List<IngredientData> currentIngredients = new();
    private List<Ingredient> ingredients = new();
    public string cookingTool;

    private Ingredient spawned;
    public bool isComplete;
    private bool isSelectCooingTool;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (isComplete) return;

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            
            Debug.Log("삭제됨");
        }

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
                    if (binding.ToolObject != null) binding.ToolObject.SetActive(true);
                    isSelectCooingTool = true;
                }
            }

            for (int i = 0; i < bindings.Count; i++)
            {
                KeyBinding binding = bindings[i];
                if (Input.GetKeyDown(binding.key)) 
                {
                    cookingTool = "None";
                    isSelectCooingTool = true;
                    AddIngredient(binding.ingredient);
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
        spawned = null;
    }

    private void AddIngredient(IngredientData ingredient)
    {
        currentIngredients.Add(ingredient);
        Debug.Log($"{ingredient.ingredientName} 추가");
        // 재료 UI 갱신 추가해야핢

        SpawnIngredient(ingredient);
    }   

    private void SpawnIngredient(IngredientData data)
    {   
        RectTransform targetSpawnPoint = cookingTool == "c" ? spawnPoint2 : spawnPoint;

        spawned = Instantiate(ingredientPrefab, targetSpawnPoint.parent, false);
        ingredients.Add(spawned);
        spawned.SetData(data);

        RectTransform rect = spawned.GetComponent<RectTransform>();

        Vector2 offset = new Vector2(UnityEngine.Random.Range(-randomOffset.x, randomOffset.x), UnityEngine.Random.Range(-randomOffset.y, randomOffset.y));

        rect.anchoredPosition = targetSpawnPoint.anchoredPosition + offset;
        rect.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-6f, 6f));
        rect.SetAsLastSibling();

        Vector3 targetScale = rect.localScale;
        rect.localScale = Vector3.zero;

        rect.DOScale(targetScale, 0.25f).SetEase(Ease.OutBack).SetLink(spawned.gameObject);
    }

    private void Complete()
    {
        Debug.Log("요리완성");
        isComplete = true;
    }
}
