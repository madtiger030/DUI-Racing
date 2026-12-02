using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public static bool GameOver = false;
    public static GameManager instance;
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public GameObject scorePanel;

    public GameObject drunkeyestop;
    public GameObject drunkeyesbot;
    public AudioSource engine;

  
    void Start()
    {
      
    }

    void Update()
    {

    }

    private void Awake()
    {
        RoadController.TotalDistance = 0f;
        RoadController.finishSpawned = false;
        GameManager.GameOver = false;
        scoreText.text = "Score: 0";
        instance = this;
        gameOverPanel.SetActive(false);
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
        Debug.Log("Score: " + score);

    }
    public static void EndGame()
    {
        if (GameOver)
            return;
        GameOver = true;
        if (instance.drunkeyestop != null && instance.drunkeyesbot != null)
        {
            instance.drunkeyestop.SetActive(false);
            instance.drunkeyesbot.SetActive(false);
        }
        instance.gameOverPanel.SetActive(true);
        instance.engine.mute = true;
        instance.scorePanel.SetActive(false);
        instance.finalScoreText.text = "SCORE: " + instance.score;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
    public void PlayAgain()
    {
        Time.timeScale = 1f;
        GameOver = false;
        RoadController.TotalDistance = 0;
        RoadController.finishSpawned = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        instance.engine.mute = false;
        if (drunkeyesbot != null && drunkeyestop != null)
        {
            drunkeyesbot.SetActive(true);
            drunkeyestop.SetActive(true);
        }
    }
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void EndReached()
    {
        int drinks = score;
        if(drinks == 0)
        {
            SceneManager.LoadScene("Ending one scene");
            Debug.Log("Good ENDING");
        }else if(drinks <=2)
        {
            SceneManager.LoadScene("Ending two scene");
            Debug.Log("POLICE ENDING");

        }
        else
        {
            SceneManager.LoadScene("Ending three scene");
            Debug.Log("CRASH ENDING");
        }
    }
}
