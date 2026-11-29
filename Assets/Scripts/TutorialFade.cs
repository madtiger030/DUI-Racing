using UnityEngine;
using System.Collections;

public class TutorialFade : MonoBehaviour
{
    public CanvasGroup tutorialScreen;
    public float fadeDuration = 2f;

    private bool fading = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!fading && Input.GetKeyDown(KeyCode.Return))
        {
            StartCoroutine(FadeOut());
        }
    }

    IEnumerator FadeOut()
    {
        fading = true;

        float timer = 0;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            tutorialScreen.alpha =
                Mathf.Lerp(1f, 0f, timer / fadeDuration);

            yield return null;
        }

        tutorialScreen.alpha = 0f;

        FindObjectOfType<TutorialManager>().FadeComplete();
        tutorialScreen.gameObject.SetActive(false);
    }
}
