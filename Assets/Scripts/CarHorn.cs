using UnityEngine;

public class CarHorn : MonoBehaviour
{
    public AudioClip hornSound;

    public bool canHonk = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (canHonk && Input.GetKeyDown(KeyCode.E))
        {
            AudioSource.PlayClipAtPoint(hornSound, transform.position, 0.3f);
        }
    }
}