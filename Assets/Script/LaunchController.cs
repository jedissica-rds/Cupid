using UnityEngine;

public class LaunchController : MonoBehaviour
{
    public static LaunchController Instance { get; private set; }

    [Header("Configurações de Lançamento")]
    [SerializeField] private float minLaunchForce = 5f;
    [SerializeField] private float maxLaunchForce = 25f;
    [SerializeField] private float maxChargeTime = 2f;

    private float currentLaunchForce;
    private float chargeTime;
    private bool isCharging;

    public float CurrentForce => currentLaunchForce;
    public float ChargeProgress => Mathf.Clamp01(chargeTime / maxChargeTime);
    public bool IsCharging => isCharging;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    void Start()
    {
        ResetCharge();
    }

    public void HandleInput()
    {
        if (InputHandler.IsHolding() && !isCharging)
        {
            StartCharging();
        }

        if (isCharging && InputHandler.IsHolding())
        {
            UpdateCharging();
        }

        if (InputHandler.WasReleased() && isCharging)
        {
            StopCharging();
        }
    }

    private void StartCharging()
    {
        isCharging = true;
        chargeTime = 0f;
    }

    private void UpdateCharging()
    {
        chargeTime += Time.deltaTime;
        float progress = ChargeProgress;
        currentLaunchForce = Mathf.Lerp(minLaunchForce, maxLaunchForce, progress);
    }

    private void StopCharging()
    {
        isCharging = false;
    }

    public void ResetCharge()
    {
        isCharging = false;
        chargeTime = 0f;
        currentLaunchForce = minLaunchForce;
    }
}
