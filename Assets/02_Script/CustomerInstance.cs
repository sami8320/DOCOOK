using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class CustomerInstance : MonoBehaviour
{
    public event Action OnCustomerTimeEnded;
    
    public CustomerData customerData;
    public DishData orderDish;

    [SerializeField] private GameObject cursor;
    [SerializeField] private Image timerImage;
    [SerializeField] private GameObject textBar;
    [SerializeField] private TMP_Text orderText;

    [Header("타이머 관련")]
    [SerializeField] private float minTimer;
    [SerializeField] private float maxTimer;
    private float remainingSeconds;
    private float duration;
    private bool isWaiting;
    private bool isPlayingOrderTexts;

    private void Update()
    {
        if (!isWaiting) return;

        remainingSeconds -= Time.deltaTime;
        timerImage.fillAmount = remainingSeconds > 0f ? remainingSeconds / duration : 0f;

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
        orderDish = dData;
    }

    public void PlayOrderTexts()
    {
        if (isPlayingOrderTexts) return;
        isPlayingOrderTexts = true;
        StartCoroutine(PlayOrderTextsCoroutine());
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

        SetTimer();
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
        // 시간 초과로 손님 퇴장
        OnCustomerTimeEnded.Invoke();
        GameObject.Destroy(gameObject);
    }
}
