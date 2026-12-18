using System.Collections;
using System.Collections.Generic;

using TMPro;
using UnityEngine;

public class PuzzleTimer : MonoBehaviour
{
    public float timeRemaining = 120f;
    public TMP_Text timerText;
    public GameObject losePanel;

    private bool timerEnded = false;

    void Start()
    {
        Time.timeScale = 1f;

        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }

        UpdateTimerDisplay();
    }

    void Update()
    {
        if (timerEnded)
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
            LoseGame();
        }
    }

    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timerText.text = minutes.ToString("00") + ":" +
                         seconds.ToString("00");
    }

    void LoseGame()
    {
        timerEnded = true;
        timeRemaining = 0;

        UpdateTimerDisplay();

        losePanel.SetActive(true);
        Time.timeScale = 0f;

        Debug.Log("TIME'S UP! YOU LOSE!");
    }
}
