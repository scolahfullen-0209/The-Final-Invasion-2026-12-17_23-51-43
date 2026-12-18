using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;

    public float timeRemaining = 90f;

    private bool timerRunning = true;

    void Update()
    {
        if (!timerRunning)
            return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;

            if (timeRemaining < 0)
                timeRemaining = 0;

            UpdateTimerDisplay();
        }
        else
        {
            timerRunning = false;
            timerText.text = "TIME'S UP!";
            Debug.Log("Game Over! Time ran out.");
        }
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = string.Format(
            "TIME: {0:00}:{1:00}",
            minutes,
            seconds
        );
    }
}