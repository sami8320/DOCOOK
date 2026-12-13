using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class CustomerInstance : MonoBehaviour
{
    public event Action OnCustomerRemoved;
    
    public CustomerData customerData;
    public DishData orderDish;

    [SerializeField] private GameObject cursor;
    [SerializeField] private Image timerImage;
    [SerializeField] private GameObject textBar;
    [SerializeField] private TMP_Text orderText;
    [SerializeField] private GameObject Visuals;
    [SerializeField] private Image customerImage;

    [Header("타이머 관련")]
    [SerializeField] private float minTimer;
    [SerializeField] private float maxTimer;
    private float remainingSeconds;
    private float duration;

    [Header("평판 관련")]
    [SerializeField] private int maxReputation; // 최대로 얻을 수 있는 평판 점수
    [SerializeField] private int mistakePenalty; // 오더 실수시 몇점 깎이는지
    [SerializeField] private int timePenalty; // 시간 초과시 깎이는 점수
    [SerializeField] private int timePenaltyStartTime; // 점수가 깎이기 시작하는 시간
    [SerializeField] private int mistakePenaltyMoney; // 오더 실수시 깎이는 돈

    private int currentReputation;

    private bool isWaiting;
    public bool isPlayingOrderTexts;
    public bool isEndedOrderTexts;

    private void Update()
    {
        if (!isWaiting) return;

        remainingSeconds -= Time.deltaTime;

        timerImage.fillAmount = remainingSeconds > 0f ? remainingSeconds / duration : 0f;

        if (remainingSeconds <= timePenaltyStartTime)
        {
            float ratio = Mathf.Clamp01(remainingSeconds / timePenaltyStartTime);
            currentReputation = Mathf.CeilToInt(maxReputation * ratio);
        }

        if (remainingSeconds <= 0f)
        {
            remainingSeconds  = 0f;
            isWaiting = false;
            OnWaitTimeEnded();
        }
    }

    public void Refresh(bool isSelect)
    {
        cursor.SetActive(isSelect);
    }

    public void EnterCustomer(CustomerData cData, DishData dData)
    {
        customerData = cData;
        customerImage.sprite = cData.customerImage;
        orderDish = dData;
        SetTimer();
    }

    public void RefreshVisuals(bool isHide)
    {
        if (isHide == true) Visuals.SetActive(false);
        else Visuals.SetActive(true);
    }

    public void PlayOrderTexts()
    {
        if (isPlayingOrderTexts) return;
        isPlayingOrderTexts = true;
        StartCoroutine(PlayOrderTextsCoroutine());
    }

    public void TakeOrder()
    {
        if (!IngredientInputManager.Instance.isComplete)
        {
            Debug.Log("요리가 완성되지 않음");
            return;
        }

        bool isPerfect = CheckCompleteDish();

        if (isPerfect)
        {
            Debug.Log("주문받은 음식을 제출함");
            ScoreManager.Instance.Reputation += currentReputation;
            ScoreManager.Instance.Money += orderDish.price;
            ScoreManager.Instance.RefreshUI();
            IngredientInputManager.Instance.InitDish();
            RemoveSelf();
        }

        else if (!isPerfect)
        {
            Debug.Log("잘못된 음식을 제출함");
            ScoreManager.Instance.Reputation -= mistakePenalty;
            ScoreManager.Instance.Money -= mistakePenaltyMoney;
            ScoreManager.Instance.RefreshUI();
            IngredientInputManager.Instance.InitDish();
            RemoveSelf();
        }
    }

    private bool CheckCompleteDish()
    {
        if (orderDish.CookingTool != IngredientInputManager.Instance.cookingTool) return false;
        if (orderDish.RecipeData.Count != IngredientInputManager.Instance.currentIngredients.Count) return false;

        for (int i = 0; i < orderDish.RecipeData.Count; i++)
        {
            if (orderDish.RecipeData[i] != IngredientInputManager.Instance.currentIngredients[i]) return false;
        }

        return true;
    }

    private IEnumerator PlayOrderTextsCoroutine()
    {
        textBar.SetActive(true);

        for (int i = 0; i < orderDish.orderTexts.Count; i++)
        {
            orderText.text = orderDish.orderTexts[i];
            yield return null;
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter));
        }

        isEndedOrderTexts = true;
    }

    private void SetTimer()
    {
        remainingSeconds = UnityEngine.Random.Range(minTimer, maxTimer);
        timerImage.gameObject.SetActive(true);
        duration = remainingSeconds;
        isWaiting = true;
    }

    private void OnWaitTimeEnded()
    {
        // 시간 초과
        ScoreManager.Instance.Reputation -= timePenalty;
        ScoreManager.Instance.RefreshUI();
        RemoveSelf();
    }

    private void RemoveSelf()
    {
        OnCustomerRemoved?.Invoke();
        Destroy(gameObject);
    }
}
