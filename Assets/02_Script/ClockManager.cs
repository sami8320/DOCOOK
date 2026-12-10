using UnityEngine;
using System;
using TMPro;

public class ClockManager : MonoBehaviour
{
    public event Action OnHourPassed;

    public float timer;

    [SerializeField] private TMP_Text clockText;

    private float elapsedSeconds;
    private int previousHour;
    private bool isRunning;

    private void Start()
    {
        StartTimer();
    }
    public void StartTimer()
    {
        elapsedSeconds = 0f;
        isRunning = true;
        previousHour = 9;
        SetClockText(9* 60);
    }

    private void Update()
    {
        if (!isRunning) return;

        elapsedSeconds += Time.deltaTime;

        float progress = Mathf.Clamp01(elapsedSeconds / timer);
        int totalMinutes = Mathf.FloorToInt(Mathf.Lerp(9 * 60, 20 * 60, progress));

        // 게임 시간 1시간마다 손님 생성
        if (totalMinutes / 60 > previousHour)
        {
            previousHour++;
            OnHourPassed.Invoke();
        }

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
}
