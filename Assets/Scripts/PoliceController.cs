using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class PoliceController : MonoBehaviour
{
    public float PoliceSpeed;

    public float stopDistance;
    public float distanceTravelled;

    public Light redLight;
    public Light blueLight;
    private bool activated = false;

    void Start()
    {
        redLight.enabled = false;
        blueLight.enabled = false;
    }
    // Update is called once per frame
    void Update()
    {
        if (activated)
            return;
        if (distanceTravelled >= stopDistance)
        {
            activated = true;

            StartCoroutine(FlashLights());
        }



        float movement = PoliceSpeed * Time.deltaTime;

        transform.position -= new Vector3(-movement, 0, 0);

        distanceTravelled += movement;

    }
    System.Collections.IEnumerator FlashLights()
    {
        while (true)
        {
            redLight.enabled = true;
            blueLight.enabled = false;

            yield return new WaitForSeconds(0.2f);

            redLight.enabled = false;
            blueLight.enabled = true;

            yield return new WaitForSeconds(0.2f);
        }

    }
}