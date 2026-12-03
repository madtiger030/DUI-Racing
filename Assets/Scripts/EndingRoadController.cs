
using UnityEngine;

public class EndingRoadController : MonoBehaviour
{
    public float roadSpeed = 5f;
    public float stopDistance = 100f;

    private float distanceTravelled = 0f;
    private bool hasStopped = false;
    private bool crashPlayed = false;

    public CarController carController;
    public CarHorn carhorn;

    public AudioSource engineSound;
    public AudioSource crashSound;
    public AudioSource wheelSound;
    public float crashLeadTime = 0.2f;

    void Start()
    {
        carController.RawRotation = 0f;
        carController.enabled = false;
        carhorn.canHonk = false;

        if (engineSound != null)
            engineSound.Play();
    }

    void Update()
    {
        if (!crashPlayed && distanceTravelled >=
            stopDistance - roadSpeed * crashLeadTime)
        {
            crashPlayed = true;

            if (crashSound != null)
                crashSound.Play();
            if (wheelSound != null)
                wheelSound.Play();
        }

        if (distanceTravelled >= stopDistance)
        {
            if (!hasStopped)
            {
                hasStopped = true;

                if (engineSound != null)
                    engineSound.Stop();
            }

            return;
        }

        float movement = roadSpeed * Time.deltaTime;

        transform.position -= new Vector3(0, 0, movement);

        distanceTravelled += movement;
    }
}
