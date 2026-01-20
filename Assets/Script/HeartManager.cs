using System.Collections.Generic;
using UnityEngine;

public class HeartManager : MonoBehaviour
{
    public static HeartManager Instance { get; private set; }

    [Header("Referências")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private GameObject heartAPrefab;
    [SerializeField] private GameObject heartBPrefab;


    [Header("Orbita")]
    [SerializeField] private int heartCount = 8;
    [SerializeField] private float orbitRadius = 1.0f;
    [SerializeField] private float orbitHeight = 7.0f;
    [SerializeField] private float rotationSpeed = 30f;

    private readonly List<GameObject> activeHearts = new List<GameObject>();
    private List<float> heartHeights = new List<float>();


    private Transform playerAnchor;
    private float currentAngle;

    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void StartHearts()
    {
        CreatePlayerAnchor();
        SpawnHearts();
    }

    public void StopHearts()
{
    foreach (var heart in activeHearts)
    {
        if (heart != null)
            Destroy(heart);
    }

    activeHearts.Clear();
    heartHeights.Clear();
}


    void Update()
    {
        if (playerAnchor == null)
            return;

        if (!GameplayManager.Instance.IsGameplayActive)

        {
        activeHearts.Clear();
        heartHeights.Clear();
        return;
        }

        RotateHearts();

    }

    private void CreatePlayerAnchor()
    {
        GameObject anchorGO = new GameObject("PlayerAnchor");
        anchorGO.transform.position = cameraTransform.position;
        anchorGO.transform.rotation = Quaternion.identity;

        playerAnchor = anchorGO.transform;
    }

    private void SpawnHearts()
    {
        activeHearts.Clear();
        heartHeights.Clear();

        for (int i = 0; i < heartCount; i += 2)
        {
            GameObject selectedPrefab =
                Random.value > 0.5f ? heartAPrefab : heartBPrefab;

            CreateHeart(i, selectedPrefab);

            CreateHeart(i + 1, selectedPrefab);
        }
    }

    private void CreateHeart(int index, GameObject prefab)
    {
        float height = Random.Range(0.05f, 0.1f);
        heartHeights.Add(height);

        Vector3 offset = GetOrbitOffset(index);
        offset.y = height;

        GameObject heart = Instantiate(
            prefab,
            playerAnchor.position + offset,
            Quaternion.identity,
            playerAnchor
        );

        activeHearts.Add(heart);
    }




    private void RotateHearts()
    {
        currentAngle += rotationSpeed * Time.deltaTime;

        for (int i = 0; i < activeHearts.Count; i++)
        {
            if (activeHearts[i] == null)
                continue;

            Vector3 offset = GetOrbitOffset(i);
            activeHearts[i].transform.position =
                playerAnchor.position + offset;
            activeHearts[i].transform.LookAt(playerAnchor);
        }
    }

    private Vector3 GetOrbitOffset(int index)
    {
        float angle = currentAngle + (360f / heartCount) * index;
        float radians = angle * Mathf.Deg2Rad;

        float x = Mathf.Cos(radians) * orbitRadius;
        float z = Mathf.Sin(radians) * orbitRadius;

        return new Vector3(x, heartHeights[index], z);
    }

    void LateUpdate()
{
    if (playerAnchor != null && cameraTransform != null)
    {
        playerAnchor.position = cameraTransform.position;
    }
}

}

public static class ListExtensions
{
    public static void Shuffle<T>(this IList<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rnd = Random.Range(i, list.Count);
            (list[i], list[rnd]) = (list[rnd], list[i]);
        }
    }
}
