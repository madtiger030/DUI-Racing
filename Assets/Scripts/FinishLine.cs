using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Finish line detected: " + other.name);

        if (other.CompareTag("Player"))
        {
            Debug.Log("Player reached the finish line!");

            if (GameManager.instance != null)
            {
                GameManager.instance.EndReached();
            }
            else
            {
                Debug.LogError("GameManager instance not found!");
            }
        }
    }
}