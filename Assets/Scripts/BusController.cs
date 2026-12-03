using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class BusController : MonoBehaviour
{

    public float BusSpeed;

    public float stopDistance;
    public float distanceTravelled;
    public Transform cameraTransform;

    public bool crashTriggered = false;
    public Image damageOverlay;

    void Update()
    {
        if (distanceTravelled >= stopDistance && !crashTriggered)
        {
            crashTriggered = true;
            BusSpeed = 0f;
            StartCoroutine(CrashSequence());
            return;
        }



        float movement = BusSpeed * Time.deltaTime;

        transform.position -= new Vector3(movement, 0, 0);

        distanceTravelled += movement;
    }
    IEnumerator CrashSequence()
    {
        StartCoroutine(ShakeCamera());
        StartCoroutine(HeadImpact());
        StartCoroutine(RedFlash());
        StartCoroutine(BusCrash());

        yield return null;
    }
    IEnumerator ShakeCamera()
    {
        Vector3 originalPos = cameraTransform.localPosition;

        float duration = 0.35f;
        float strength = 0.2f;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            cameraTransform.localPosition =
                originalPos + Random.insideUnitSphere * strength;

            yield return null;
        }

        cameraTransform.localPosition = originalPos;
    }
    IEnumerator HeadImpact()
    {

        Quaternion startRot = cameraTransform.localRotation;

        Quaternion hitRot =
            startRot * Quaternion.Euler(25f, 0f, 0f);

        float timer = 0f;

        while (timer < 0.1f)
        {
            timer += Time.deltaTime;

            cameraTransform.localRotation =
                Quaternion.Lerp(startRot, hitRot, timer / 0.1f);

            yield return null;
        }

        timer = 0f;

        while (timer < 0.4f)
        {
            timer += Time.deltaTime;

            cameraTransform.localRotation =
                Quaternion.Lerp(hitRot, startRot, timer / 0.4f);

            yield return null;
        }

        cameraTransform.localRotation = startRot;
    }
    IEnumerator RedFlash()
    {
        damageOverlay.gameObject.SetActive(true);
        float timer = 0f;

        while (timer < 0.2f)
        {
            timer += Time.deltaTime;

            Color c = damageOverlay.color;
            c.a = Mathf.Lerp(0f, 0.5f, timer / 0.2f);

            damageOverlay.color = c;

            yield return null;
        }

        timer = 0f;

        while (timer < 2f)
        {
            timer += Time.deltaTime;

            Color c = damageOverlay.color;
            c.a = Mathf.Lerp(0.5f, 0f, timer / 1f);

            damageOverlay.color = c;

            yield return null;
        }
        damageOverlay.gameObject.SetActive(false);
    }
    IEnumerator BusCrash()
    {
        Vector3 startPos = transform.position;

        Vector3 pushedPos =
            startPos + new Vector3(-3f, 0f, 3f);

        Quaternion startRot = transform.rotation;

        Quaternion tippedRot =
            startRot * Quaternion.Euler(0f, -163f, 0f);

        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime;

            transform.position =
                Vector3.Lerp(startPos, pushedPos, timer);

            transform.rotation =
                Quaternion.Lerp(startRot, tippedRot, timer);

            yield return null;
        }
    }
}