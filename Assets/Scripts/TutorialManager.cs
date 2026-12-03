
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Splines.ExtrusionShapes;

public class TutorialManager : MonoBehaviour
{
    public GameObject tutorialScreen;
    public GameObject bottleInstruction;
    public AudioSource engineSound;
    public CarController carController;
    public RoadController roadController;
    public CarHorn carHorn;
    public GameObject scoreText;
    public GameObject sleepInstruction;
    public GameObject tutorialComplete;
    private bool sleepTutorialShown = false;
    private bool sleepTutorialDone = false;
    private bool tutorialStarted = false;
    private bool tutorialFinished = false;
    private bool gameReadyToLoad = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carController.enabled = false;
        roadController.enabled = false;
        carHorn.canHonk = false;
        engineSound.enabled = false;
        bottleInstruction.SetActive(false);
    }
    public void FadeComplete()
    {
        bottleInstruction.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.score >= 2 &&!sleepTutorialShown)
        {
            sleepTutorialShown = true;

            sleepInstruction.SetActive(true);
            foreach (RoadController road in FindObjectsOfType<RoadController>())
            {
                road.enabled = false;
            }
            carController.enabled = false;
           
        }

        if (sleepTutorialShown && !sleepTutorialDone && Input.GetKeyDown(KeyCode.Return))
        {
            sleepTutorialDone = true;
            sleepInstruction.SetActive(false);
            carController.enabled = true;
            foreach (RoadController road in FindObjectsOfType<RoadController>())
            {
                road.enabled = true;
            }
        }

        if (!tutorialStarted && bottleInstruction.activeSelf && Input.GetKeyDown(KeyCode.Return))
        {
            tutorialStarted = true;
            bottleInstruction.SetActive(false);
            engineSound.enabled = true;
            carController.enabled = true;
            roadController.enabled = true;
            carHorn.canHonk = true;
            scoreText.SetActive(true);
        }
        if (GameManager.instance.score >= 3 &&
    !tutorialFinished)
        {
            tutorialFinished = true;

            engineSound.enabled = false;
            tutorialComplete.SetActive(true);

            carController.enabled = false;

            foreach (RoadController road in FindObjectsOfType<RoadController>())
            {
                road.enabled = false;
            }

            gameReadyToLoad = true;
        }

        if (gameReadyToLoad && Input.GetKeyDown(KeyCode.Return))
        {
            engineSound.enabled = true;
            RoadController.TotalDistance = 0f;
            RoadController.finishSpawned = false;
            GameManager.GameOver = false;
            
            SceneManager.LoadScene("MainGame");
           
        }
    }
}
