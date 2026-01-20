using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

 public class ExperienceController : MonoBehaviour
{
    [SerializeField] private GameObject scene;

    public void OnStartExperience()
    {
        Debug.Log("Iniciando experiência");

        scene.SetActive(true);

        StartCoroutine(
            Scale(scene, Vector3.zero, Vector3.one, 0.5f)
        );
    }

    public void OnEndExperience()
    {
        scene.SetActive(false);
        
        StartCoroutine(
            Scale(scene, scene.transform.localScale, Vector3.zero, 0.3f)
        );
    }

    IEnumerator Scale(GameObject obj, Vector3 from, Vector3 to, float duration)
    {
        float elapsedTime = 0f;
        obj.transform.localScale = from;

        while (elapsedTime < duration)
        {
            obj.transform.localScale =
                Vector3.Lerp(from, to, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        obj.transform.localScale = to;
    }
}
