using UnityEngine;

public class SteeringWheelController : MonoBehaviour
{
    public CarController carController;

    private Quaternion startRotation;

    public float maxWheelRotation = 180f;
    private void Start()
    {
        startRotation = transform.localRotation;
    }
    void Update()
    {
        if (carController == null)
            return;

        float normalizedRotation = carController.RawRotation / carController.RotationLimits;

        transform.localRotation = startRotation * Quaternion.Euler(0f,0f,-normalizedRotation * maxWheelRotation
            );
    }
}
