using UnityEngine;

public class TargetController : MonoBehaviour
{
    public static TargetController Instance { get; private set; }

    private HeartType? lastHeartType = null;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void NotifyHeartHit(HeartData heart)
    {
        if (lastHeartType == null)
        {
            lastHeartType = heart.heartType;
            Debug.Log($"Primeiro coração atingido: {heart.heartType}");
            return;
        }

        if (lastHeartType == heart.heartType)
        {
            Debug.Log($"PAR ATINGIDO! Tipo: {heart.heartType}");
            lastHeartType = null;
            ScoreManager.Instance.AddScore(heart.points);
        }
        else
        {
            Debug.Log($"Sequência quebrada. Esperado {lastHeartType}, recebeu {heart.heartType}");
            lastHeartType = heart.heartType;
        }
    }
}
