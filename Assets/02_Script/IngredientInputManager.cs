using UnityEngine;
using UnityEngine.UI;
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
    
    [SerializeField] private SpawnedDish dishPrefab;
    [SerializeField] private DishData wrongDish;
    public SpawnedDish spawnedDish;

    private Ingredient spawned;
    public bool isComplete;
    private bool isCompleting;
    private bool isSelectCooingTool;
    [SerializeField] private Vector2 cDishSize = new Vector2(100f, 100f);

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (isCompleting) return;

        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            InitDish();
            Debug.Log("삭제됨");
        }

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
        foreach (CookingToolBinding binding in cbindings)
        {
            if (binding.ToolObject != null) binding.ToolObject.SetActive(false);
        }

        if (spawnedDish != null)
        {
            Destroy(spawnedDish.gameObject); 
            spawnedDish = null;
        }
        else
        {
            DeleteIngredient(false);
        }

        currentIngredients.Clear();
        isComplete = false;
        isCompleting = false;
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

    private void DeleteIngredient(bool createDish)
    {   
        DishData resultDish = createDish ? FindDish() : null;
        Ingredient[] oldIngredients = ingredients.ToArray();
        ingredients.Clear();

        Sequence sequence = DOTween.Sequence();

        foreach (Ingredient ingredient in oldIngredients)
        {
            Ingredient target = ingredient;
            RectTransform rect = target.GetComponent<RectTransform>();

            rect.DOKill();

            sequence.Append(rect.DOScale(Vector3.zero, 0.16f).SetEase(Ease.InBack).OnComplete(() => Destroy(target.gameObject)));

            sequence.AppendInterval(0.06f);
        }

        sequence.OnComplete(() =>
        {
            if (createDish)
            {
                if (resultDish == null)
                {
                    isCompleting = false;
                    return;
                }

                SpawnDish(resultDish);
                isComplete = true;
                isCompleting = false;
            }
        });
    }

    private void SpawnDish(DishData resultDish)
    {
        RectTransform sourceRect =
        cookingTool == "c" ? spawnPoint2 : GetToolRect();

        spawnedDish = Instantiate(dishPrefab, sourceRect.parent, false);
        spawnedDish.SetData(resultDish);
        spawnedDish.GetComponent<Image>().sprite = resultDish.cookImage;

        RectTransform rect = spawnedDish.GetComponent<RectTransform>();

        rect.anchorMin = sourceRect.anchorMin;
        rect.anchorMax = sourceRect.anchorMax;
        rect.pivot = sourceRect.pivot;
        rect.anchoredPosition = sourceRect.anchoredPosition;
        rect.sizeDelta = cookingTool == "c" ? cDishSize : sourceRect.sizeDelta;

        Vector3 finalScale = rect.localScale;
        rect.localScale = Vector3.zero;
        rect.localRotation = Quaternion.Euler(0f, 0f, -10f);

        Sequence appear = DOTween.Sequence();
        appear.Append(rect.DOScale(finalScale * 1.15f, 0.35f).SetEase(Ease.OutBack));
        appear.Join(rect.DOLocalRotate(Vector3.zero, 0.35f).SetEase(Ease.OutBack));
        appear.Append(rect.DOScale(finalScale, 0.12f).SetEase(Ease.OutQuad));
        appear.Append(rect.DOPunchScale(finalScale * 0.06f, 0.18f, 4, 0.5f));
        appear.SetLink(spawnedDish.gameObject);
    }

    private DishData FindDish()
    {
        foreach (DishData orderDish in customerManager.dishDatas)
        {
            if (orderDish.CookingTool != cookingTool) continue;
            if (orderDish.RecipeData.Count != currentIngredients.Count) continue;

            bool matches = true;

            for (int i = 0; i < orderDish.RecipeData.Count; i++)
            {
                if (orderDish.RecipeData[i] != currentIngredients[i])
                {
                    matches = false;
                    break;
                }
            }

            if (matches) return orderDish;
        }

        return wrongDish; // 잘못된 요리로 바꿀것
    }

    private RectTransform GetToolRect()
{
    CookingToolBinding binding =
        cbindings.Find(item => item.cookingTool == cookingTool);

        if (binding == null || binding.ToolObject == null)
            return spawnPoint;

    return binding.ToolObject.GetComponent<RectTransform>();
}


    private void Complete()
    {
        if (isComplete || isCompleting) return;

        Debug.Log("요리완성");
        isCompleting = true;
        DeleteIngredient(true);
    }
}
