using UnityEngine;
using UnityEngine.UI;

public class SleepingEffect : MonoBehaviour
{
    public RectTransform eyeLidTop;
    public RectTransform eyeLidBotom;
    private float sleepamount = 0f;
    public float maxCover = 300f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int score = GameManager.instance.score;

        if (score >= 2)
        {
            sleepamount += Time.deltaTime * (score * 0.03f);
        }
        if (Input.GetKey(KeyCode.Space))
        {
            sleepamount -= Time.deltaTime * 2f;
        }

        sleepamount = Mathf.Clamp01(sleepamount);
        float coverAmount = sleepamount * maxCover;

        eyeLidTop.sizeDelta = new Vector2(eyeLidTop.sizeDelta.x, coverAmount);
        eyeLidBotom.sizeDelta = new Vector2(eyeLidBotom.sizeDelta.x, coverAmount);
        
    }
}
