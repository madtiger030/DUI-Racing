using UnityEngine;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    public Slider volumeSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        float savedVolume =
            PlayerPrefs.GetFloat("Volume", 1f);

        volumeSlider.value = savedVolume;

        AudioListener.volume = savedVolume;

        volumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    public void ChangeVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("Volume", volume);
        PlayerPrefs.Save();
    }
}
