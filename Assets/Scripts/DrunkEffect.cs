using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DrunkEffect : MonoBehaviour
{
    public Volume volume;
    private DepthOfField depthOfField;
    private int lastScore = -1;
    private ChromaticAberration chromatic;
    private FilmGrain filmGrain;
    private LensDistortion distortion;
    private Vignette vignette;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (volume == null)
        {
            Debug.LogError("Volume non assigné !");
            return;
        }

        volume.profile.TryGet(out depthOfField);
        volume.profile.TryGet(out filmGrain);
        volume.profile.TryGet(out chromatic);
        volume.profile.TryGet(out distortion);
        volume.profile.TryGet(out vignette);
    }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance == null)
            return;

        int score = GameManager.instance.score;
        float drunkLevel = Mathf.Clamp(score / 7f,0f,2f);
       

        if (depthOfField != null)
        {
            depthOfField.active = score > 0;
            depthOfField.gaussianMaxRadius.value = drunkLevel;
        }
        if (vignette != null)
        {
            vignette.active = score > 0;
            vignette.intensity.value = drunkLevel*0.2f;
        }
        if (filmGrain != null)
        {
            filmGrain.active = score > 0;
            filmGrain.intensity.value = drunkLevel * 0.7f;
        }

        if (chromatic != null)
        {
            chromatic.active = score > 0;
            chromatic.intensity.value = drunkLevel;
        }

        if (distortion != null)
        {
            distortion.active = score > 0;
            distortion.intensity.value =
                Mathf.Lerp(0f, -0.35f, drunkLevel);
        }

        if (score != lastScore)
        {
            Debug.Log(
                "Bouteilles : " + score +
                " | Niveau d'ivresse : " + drunkLevel
            );

            lastScore = score;
        }
    }
}