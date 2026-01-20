using UnityEngine;

public class InitialSetup : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject introUI;

    private bool experienceStarted = false;

    void Start()
    {
        introUI.SetActive(true);
    }

    public void OnClickStartExperience()
    {
        if (experienceStarted)
            return;

        experienceStarted = true;

        introUI.SetActive(false);
        
        GameplayManager.Instance.StartGameplay();
    }
}
