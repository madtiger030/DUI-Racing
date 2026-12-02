using UnityEngine;
using System.Collections;

public class CrashEffects : MonoBehaviour
{
    public Transform cameraTransform;

    public IEnumerator ShakeCamera()
    {
        Vector3 originalPos = cameraTransform.localPosition;

        float duration = 0.5f;
        float strength = 0.2f;

        float timer = 0;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            cameraTransform.localPosition =
                originalPos + Random.insideUnitSphere * strength;

            yield return null;
        }

        cameraTransform.localPosition = originalPos;

    }
    public IEnumerator TiltCamera()
    {
        Quaternion startRot = cameraTransform.rotation;

        Quaternion targetRot =
            Quaternion.Euler(
                cameraTransform.eulerAngles.x + 10,
                cameraTransform.eulerAngles.y,
                cameraTransform.eulerAngles.z - 30);

        float timer = 0;

        while (timer < 0.5f)
        {
            timer += Time.deltaTime;

            cameraTransform.rotation =
                Quaternion.Lerp(startRot, targetRot, timer / 0.5f);

            yield return null;
        }
    }
}