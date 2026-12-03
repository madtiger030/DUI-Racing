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

    public CarHorn carHorn;


    [Header("Ending Scenes")]
    [SerializeField] private string goodEndingScene = "Ending one scene";
    [SerializeField] private string neutralEndingScene = "Ending two scene";
    [SerializeField] private string badEndingScene = "Ending three scene";

    private float timer;
    void Start()
    {
     
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            EndingTracker.ResetEndings();
            Debug.Log("Ending progress reset to 0/3!");
        }
    }

    private void Awake()
    {
        engine.enabled = true;
        carHorn.canHonk = true;
        
        RoadController.TotalDistance = 0f;
        RoadController.finishSpawned = false;
        GameManager.GameOver = false;
        scoreText.text = "Score: 0";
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
        instance.engine.Stop();
        instance.carHorn.canHonk = false;
        instance.scorePanel.SetActive(false);
        instance.finalScoreText.text = "SCORE: " + instance.score;
        Time.timeScale = 0f;
        Debug.Log("GAME OVER");
    }
    public void PlayAgain()
    {
        Time.timeScale = 1f;
        GameOver = false;
        RoadController.ResetRoadState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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
        Debug.Log("Finish line reached! Final score: " + score);

        if (score == 0)
        {
            EndingTracker.UnlockEnding(EndingTracker.Ending.Good);
            SceneManager.LoadScene(goodEndingScene);
        }
        else if (score <= 2)
        {
            EndingTracker.UnlockEnding(EndingTracker.Ending.Neutral);
            SceneManager.LoadScene(neutralEndingScene);
        }
        else
        {
            EndingTracker.UnlockEnding(EndingTracker.Ending.Bad);
            SceneManager.LoadScene(badEndingScene);
        }
    }
}
