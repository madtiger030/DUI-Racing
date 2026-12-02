using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{

    public GameObject EndPanel;
    public float cutsceneTime;
    void Start()
    {
        Invoke(nameof(ShowEndingUI), cutsceneTime);
    }

    void ShowEndingUI()
    {
        EndPanel.SetActive(true);
    }

    public void PlayAgaian()
    {
        SceneManager.LoadScene("MainGame");
        RoadController.TotalDistance = 0;
    }
    public void LeaveGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
