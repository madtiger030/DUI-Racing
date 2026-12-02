using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Ending Scenes")]
    [SerializeField] private string goodEndingScene = "Ending one scene";
    [SerializeField] private string neutralEndingScene = "Ending two scene";
    [SerializeField] private string badEndingScene = "Ending three scene";
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public static bool GameOver = false;
    public static GameManager instance;
    public int score = 0;
    public TextMeshProUGUI scoreText;
    public GameObject scorePanel;

    public GameObject drunkeyestop;
    public GameObject drunkeyesbot;

  
    private float timer;
    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            score = 0;
            EndReached();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            score = 2;
            EndReached();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            score = 3;
            EndReached();
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            EndingTracker.ResetEndings();

            Debug.Log("Ending progress reset!");
            Debug.Log("Unlocked endings: " +
                EndingTracker.GetUnlockedCount());
        }

    }

    private void Awake()
    {
        instance = this;

        GameOver = false;
        score = 0;

        RoadController.ResetRoadState();

        Time.timeScale = 1f;

        scoreText.text = "Score: 0";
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
        instance.scorePanel.SetActive(false);
        instance.finalScoreText.text = "SCORE: " + instance.score;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
    public void PlayAgain()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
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
        if (GameOver)
            return;

        GameOver = true;

        Time.timeScale = 1f;

        if (score == 0)
        {
            EndingTracker.UnlockEnding(EndingTracker.Ending.Good);

            Debug.Log("GOOD ENDING");
            SceneManager.LoadScene(goodEndingScene);
        }
        else if (score <= 2)
        {
            EndingTracker.UnlockEnding(EndingTracker.Ending.Neutral);

            Debug.Log("NEUTRAL ENDING - POLICE");
            SceneManager.LoadScene(neutralEndingScene);
        }
        else
        {
            EndingTracker.UnlockEnding(EndingTracker.Ending.Bad);

            Debug.Log("BAD ENDING - CRASH");
            SceneManager.LoadScene(badEndingScene);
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
