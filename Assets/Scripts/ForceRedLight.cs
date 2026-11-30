using HealthbarGames;
using UnityEngine;

public class ForceRedLight : MonoBehaviour
{
    private HaloTrafficLight trafficLight;

    void Start()
    {
        trafficLight = GetComponent<HaloTrafficLight>();

        if (trafficLight != null)
        {
            trafficLight.OnLightStateChanged(
                true,   // Red ON
                false,  // Yellow OFF
                false   // Green OFF
            );
        }
    }
}
