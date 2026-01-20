using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI score;
    [SerializeField] private GameObject scoreUI;

    private float currentScore;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void SetVisible(bool isVisible = true)
    {
        scoreUI.SetActive(isVisible);
    }

    public void AddScore(float value)
    {
        if (!GameplayManager.Instance.IsGameplayActive)
            return;

        currentScore += value;
        UpdateScoreUI();
    }


    public void ResetScore()
    {
        currentScore = 0f;
        UpdateScoreUI();
    }


    public float GetScore()
    {
        return currentScore;
    }

    private void UpdateScoreUI()
    {
        score.text = "< Score: " + currentScore + " >";
    }

}

