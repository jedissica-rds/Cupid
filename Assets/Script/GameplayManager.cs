using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance { get; private set; }

    [SerializeField] private float gameplayDuration = 15f;

    [SerializeField] private ExperienceController experienceController;

    public bool IsGameplayActive { get; private set; }

    [SerializeField] private GameObject timeUI;

    [SerializeField] private TextMeshProUGUI time;

    [SerializeField] private GameObject replayUI;

    [SerializeField] private TextMeshProUGUI replay;
    private float timer;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    void Update()
    {
        if (!IsGameplayActive)
            return;

        timer -= Time.deltaTime;
        UpdateTimeUI();

        if (timer <= 0f)
        {
            EndGameplay();
        }
    }

    public void StartGameplay()
    {
        timer = gameplayDuration;
        IsGameplayActive = true;

        experienceController.OnStartExperience();

        ScoreManager.Instance.ResetScore();
        ScoreManager.Instance.SetVisible(true);

        timeUI.SetActive(true);
        replayUI.SetActive(false);

        HeartManager.Instance.StartHearts();
    }


    private void EndGameplay()
    {
        IsGameplayActive = false;

        experienceController.OnEndExperience();

        ScoreManager.Instance.SetVisible(false);
        timeUI.SetActive(false);

        HeartManager.Instance.StopHearts();

        replayUI.SetActive(true);
        timeUI.SetActive(false);
    }


    
    private void UpdateTimeUI()
    {
        time.text = "00:" + ((int)timer);
    }


}
