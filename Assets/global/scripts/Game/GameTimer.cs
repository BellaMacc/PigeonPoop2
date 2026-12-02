using System.Collections;
using TMPro;
using UnityEngine;
using System;


public class GameTimer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameController gameController;
    [Header("Timer Settings")]
    [SerializeField] private float timerDuration = 300f;
    [SerializeField] private bool startOnAwake = false;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;

    
    

    private float timeRemaining;
    private Coroutine timerCoroutine;

    private bool isRunning;
    private bool isPaused;

    public float TimeRemaining => timeRemaining;
    public bool IsRunning => isRunning;
    public bool IsPaused => isPaused;

    private void Start()
    {
        timeRemaining = timerDuration;
        UpdateTimerDisplay();

        if (startOnAwake)
            StartTimer();
    }

    public void StartTimer()
    {
        StopTimer();

        timeRemaining = timerDuration;
        isRunning = true;
        isPaused = false;

        timerCoroutine = StartCoroutine(TimerCountdown());

    }

    public void PauseTimer()
    {
        if (!isRunning || isPaused)
            return;

        isPaused = true;
    }

    public void ResumeTimer()
    {
        if (!isRunning || !isPaused)
            return;

        isPaused = false;
    }

    public void StopTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
            timerCoroutine = null;
        }

        isRunning = false;
        isPaused = false;
    }

    private IEnumerator TimerCountdown()
    {
        while (timeRemaining > 0)
        {
            if (!isPaused)
            {
                timeRemaining -= Time.deltaTime;

                if (timeRemaining < 0)
                    timeRemaining = 0;

                UpdateTimerDisplay();
            }

            yield return null;
        }

        isRunning = false;
        timerCoroutine = null;

        OnTimerEnd();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void OnTimerEnd()
    {
        gameController.HandleEndGame();
    }
}