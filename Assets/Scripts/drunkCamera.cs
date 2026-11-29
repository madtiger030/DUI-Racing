using UnityEngine;

public class drunkCamera : MonoBehaviour
{
    private Vector3 startPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.localPosition;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance == null)
            return;
        float drunkLevel = GameManager.instance.score * 0.02f;
        float swayX = Mathf.Sin(Time.time * 1.5f) * drunkLevel * 0.5f;
        float swayY = Mathf.Cos(Time.time * 1.5f) * drunkLevel * 0.25f;
        transform.localPosition = startPos + new Vector3(swayX, 0, 0);
    }
}
