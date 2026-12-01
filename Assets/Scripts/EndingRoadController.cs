using UnityEngine;

public class EndingRoadController : MonoBehaviour
{

    public float roadSpeed = 5f;

    public float stopDistance = 100f;

    private float distanceTravelled = 0f;
    public CarController carController;
    public CarHorn carhorn;
    void Start()
    {
        carController.RawRotation = 0f;
        carController.enabled = false;
        carhorn.canHonk = false;
    }

    void Update()
    {
        if (distanceTravelled >= stopDistance)
            return;


            float movement = roadSpeed * Time.deltaTime;

        transform.position -= new Vector3(0,0,movement);

        distanceTravelled += movement;

    }
}
