using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class ArrowController : MonoBehaviour
{
    private Rigidbody body;

    [Header("Configurações")]
    [SerializeField] private float penetrationDepth = 0.1f;
    [SerializeField] private float destroyAfter = 5f;

    private bool wasLaunched = false;
    private bool isStuck = false;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!wasLaunched || isStuck)
            return;

        if (collision.gameObject.CompareTag("arrow"))
            return;

        if (collision.contactCount == 0)
            return;

        StickToSurface(collision);
    }

    private void StickToSurface(Collision collision)
    {
        isStuck = true;

        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
        body.useGravity = false;

        ContactPoint contact = collision.contacts[0];

        transform.position = contact.point + contact.normal * penetrationDepth;
        transform.rotation = Quaternion.LookRotation(-contact.normal);

        transform.SetParent(collision.transform);
    }

    public void TryToLaunch()
    {
        if (wasLaunched)
            return;

        wasLaunched = true;

        body.isKinematic = false;
        body.useGravity = true;

        StartCoroutine(DestroyAfterDelay());
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(destroyAfter);
        Destroy(gameObject);
    }
}
