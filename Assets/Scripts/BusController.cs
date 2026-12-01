using UnityEngine;

public class BusController : MonoBehaviour
{

    public float BusSpeed;

    public float stopDistance;
    public float distanceTravelled;

    void Update()
    {
        if (distanceTravelled >= stopDistance)
            return;


        float movement = BusSpeed * Time.deltaTime;

        transform.position -= new Vector3(movement, 0,0);

        distanceTravelled += movement;
    }
}
