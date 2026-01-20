using System.Collections;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Referências")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform cameraTransform;

    [Header("Configurações de Posicionamento")]
    [SerializeField] private float holdDistance = 0.5f;
    [SerializeField] private float verticalOffset = -0.15f;
    [SerializeField] private float horizontalOffset = 0.1f;
    [SerializeField] private float followSpeed = 10f;

    private GameObject currentArrow;

    public bool HasArrow => currentArrow != null;
    public GameObject CurrentArrow => currentArrow;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    void Start()
    {
        Restock();
    }

    void Update()
    {
        if (!HasArrow)
        {
            ProjectileSimulator.Instance?.ClearPath();
            return;
        }

        HandleArrowPosition();
        HandleLaunchFlow();
        UpdateTrajectory();
    }

    private void HandleArrowPosition()
    {
        Vector3 targetPosition =
            cameraTransform.position +
            cameraTransform.forward * holdDistance +
            cameraTransform.up * verticalOffset +
            cameraTransform.right * horizontalOffset;

        currentArrow.transform.position = Vector3.Lerp(
            currentArrow.transform.position,
            targetPosition,
            Time.deltaTime * followSpeed
        );

        currentArrow.transform.rotation = Quaternion.Lerp(
            currentArrow.transform.rotation,
            Quaternion.LookRotation(cameraTransform.forward),
            Time.deltaTime * followSpeed
        );
    }

    private void HandleLaunchFlow()
    {
        LaunchController.Instance.HandleInput();

        if (InputHandler.WasReleased() && LaunchController.Instance.CurrentForce > 0f)
        {
            Launch();
        }
    }

    private void UpdateTrajectory()
    {
        if (currentArrow == null)
        {
            return;
        }
        var body = currentArrow.GetComponent<Rigidbody>();
        if (body == null) return;

        float speed = LaunchController.Instance.CurrentForce / body.mass;

        ProjectileSimulator.Instance?.PredictTrajectory(
            currentArrow.transform.position,
            speed,
            cameraTransform.forward
        );
    }

    private void Launch()
    {
        var body = currentArrow.GetComponent<Rigidbody>();
        body.isKinematic = false;
        body.useGravity = true;

        body.AddForce(
            cameraTransform.forward * LaunchController.Instance.CurrentForce,
            ForceMode.Impulse
        );

        currentArrow.GetComponent<ArrowController>()?.TryToLaunch();

        currentArrow = null;
        LaunchController.Instance.ResetCharge();

        ProjectileSimulator.Instance?.ClearPath();

        StartCoroutine(RestockWithDelay(0.3f));
    }

    private IEnumerator RestockWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Restock();
    }

    private void Restock()
    {
        if (HasArrow || arrowPrefab == null) return;

        currentArrow = Instantiate(
            arrowPrefab,
            cameraTransform.position,
            cameraTransform.rotation
        );

        var body = currentArrow.GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }
}
