using UnityEngine;


public class OnTriggerDestroy : MonoBehaviour
{
    public AudioClip pickupSound;
    public int scoreValue = 1;
    public bool pot;
    // Utiliser pour détruire un objet quand vous arriver à un endroit
    //mettre se script sur un objet qui a un collider avec Is Trigger coché
    private void OnTriggerEnter(Collider other)
    {
        pot = true;
        if (other.CompareTag("Player"))
        {
            Debug.Log(GameManager.instance);

            GameManager.instance.AddScore(scoreValue);
            Destroy(gameObject);
            AudioSource.PlayClipAtPoint(pickupSound,Camera.main.transform.position,0.3f);
        }
    }
}
