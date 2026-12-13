using DG.Tweening;
using NUnit.Framework;
using UnityEngine;

public class SceneSliderController : MonoBehaviour
{
    [SerializeField] private RectTransform storePanel;
    [SerializeField] private RectTransform cookingPanel;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private IngredientInputManager ingredientInputManager;
    [SerializeField] private float duration = 0.45f;

    private bool isCooking;
    private bool isTransitioning;

    private void Start()
    {
        float width = ((RectTransform)cookingPanel.parent).rect.width;

        storePanel.anchoredPosition = Vector2.zero;
        cookingPanel.anchoredPosition = new Vector2(width, 0f);

        ingredientInputManager.enabled = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow)) MovePanel(false);
        else if (Input.GetKeyDown(KeyCode.DownArrow)) MovePanel(true);
    }

    private void MovePanel(bool showCooking)
    {
        if (isTransitioning || isCooking == showCooking) return;

        isTransitioning = true;
        customerManager.SetStoreInputEnabled(false);
        ingredientInputManager.enabled = false;

        float width = ((RectTransform)cookingPanel.parent).rect.width;

        Vector2 target = showCooking ? Vector2.zero : new Vector2(width, 0f);
        cookingPanel.DOAnchorPos(target, duration).SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                isCooking = showCooking;
                isTransitioning = false;
                ingredientInputManager.enabled = showCooking;
                customerManager.SetStoreInputEnabled(!showCooking);
            });
    }
}
