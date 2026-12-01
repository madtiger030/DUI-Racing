using UnityEngine;

public class ArmFollowSteeringWheel : MonoBehaviour
{
    public Transform steeringWheel;

    public Transform upperarm_l;
    public Transform upperarm_r;

    public Transform lowerarm_l;
    public Transform lowerarm_r;

    private Quaternion upperLeftStart;
    private Quaternion upperRightStart;

    private Quaternion lowerLeftStart;
    private Quaternion lowerRightStart;

    void Start()
    {
        
    }

    void Update()
    {
        float wheelAngle = steeringWheel.localEulerAngles.z;

        if (wheelAngle > 180)
            wheelAngle -= 360;

        upperarm_l.localRotation = upperLeftStart *
            Quaternion.Euler(
                0,
                0,
                wheelAngle * 0.15f
            );

        upperarm_r.localRotation =
            upperRightStart *
            Quaternion.Euler(
                0,
                0,
                wheelAngle * 0.15f
            );

        lowerarm_l.localRotation =
            lowerLeftStart *
            Quaternion.Euler(
                0,
                0,
                wheelAngle * 0.30f
            );

        lowerarm_r.localRotation =
            lowerRightStart *
            Quaternion.Euler(
                0,
                0,
                wheelAngle * 0.30f
            );

    }
}
