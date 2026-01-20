using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartController : MonoBehaviour
{
    private Rigidbody body;

    [SerializeField] private HeartData heartInfo;

    [Header("Configurações")]
    [SerializeField] private float destroyAfter = 0.5f;

    private bool wasHit;

    void Awake()
    {
        wasHit = false;
        body = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("arrow") && !wasHit)
        {
            Debug.Log("entrou em colisão com um coração do tipo" + heartInfo.heartType.ToString());
            TargetController.Instance.NotifyHeartHit(heartInfo);
            wasHit = true;
            StartCoroutine(DestroyAfterDelay());
        }
        else
        {
            return;
        }
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(destroyAfter);
        Destroy(gameObject);
    }

}
