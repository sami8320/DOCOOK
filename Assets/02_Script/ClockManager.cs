using UnityEngine;
using System;
using TMPro;
using System.Collections;

public class ClockManager : MonoBehaviour
{
    public event Action OnHourPassed;

    public float timer;

    [SerializeField] private TMP_Text clockText;
    
    [Header("손님 방문 간격 (게임 기준 시간, 분)")]
    [SerializeField] private int minVisiteMinutes;
    [SerializeField] private int maxVisiteMinutes;

    private int TotalGameMinutes = 11 * 60;

    private float elapsedSeconds;
    private bool isRunning;

    private void Start()
    {
        StartTimer();
    }
    public void StartTimer()
    {
        elapsedSeconds = 0f;
        isRunning = true;;
        SetClockText(9* 60);

        StartCoroutine(CustomerArrivalRoutine());
    }

    private void Update()
    {
        if (!isRunning) return;

        elapsedSeconds += Time.deltaTime;

        float progress = Mathf.Clamp01(elapsedSeconds / timer);
        int totalMinutes = Mathf.FloorToInt(Mathf.Lerp(9 * 60, 20 * 60, progress));

        SetClockText(totalMinutes);

        if (progress >= 1f)
        {
            isRunning = false;
            Debug.Log("게임 종료");
            // 게임 종료 함수 넣기
        }
    }

    private void SetClockText(int totalMinutes)
    {
        int hour = totalMinutes / 60;
        int minute = totalMinutes % 60 / 10 * 10;
        clockText.text = $"{hour:00}:{minute:00}";
    }

    private IEnumerator CustomerArrivalRoutine()
    {
        while (isRunning)
        {
            int minMinutes = Mathf.Max(1, Mathf.Min(minVisiteMinutes, maxVisiteMinutes));
            int maxMinutes = Mathf.Max(minMinutes, Mathf.Max(minVisiteMinutes, maxVisiteMinutes));

            int intervalMinutes = UnityEngine.Random.Range(minMinutes, maxMinutes + 1);

            float waitSeconds = timer * intervalMinutes / TotalGameMinutes;
            yield return new WaitForSeconds(waitSeconds);

            if (!isRunning || elapsedSeconds >= timer) yield break;

            OnHourPassed.Invoke();
        }
    }
}
