using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{

    public GameObject EndPanel;
    public float cutsceneTime;
    [Header("Ending Tracker")]
    [SerializeField] private TextMeshProUGUI endingCountText;
    void Start()
    {
        Invoke(nameof(ShowEndingUI), cutsceneTime);
    }

    void ShowEndingUI()
    {
        EndPanel.SetActive(true);
        UpdateEndingTracker();
    }

    public void UpdateEndingTracker()
    {
        int count = EndingTracker.GetUnlockedCount();
        Debug.Log("Displaying ending count: " + count);
        if (endingCountText == null)
        {
            Debug.LogError("Ending Count Text is not assigned!");
            return;
        }
        endingCountText.text = $"Endings discovered: {count}/3";
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        GameManager.GameOver = false;
        RoadController.ResetRoadState();
        SceneManager.LoadScene("MainGame");
    }

    public void LeaveGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
