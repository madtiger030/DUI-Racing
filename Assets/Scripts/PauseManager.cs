using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using UnityEngine.UIElements;


public class PauseManager : MonoBehaviour
    {
    public static PauseManager Instance;
    public GameObject settingPanel;

    public GameObject pauseMenuUI;
    private List<GameObject> hiddenUI = new List<GameObject>();
    private bool isPaused = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        string[] uiNames =
    {
        "ScorePanel",
        "TutorialScreen",
        "GameOverPanel",
        "EyeLidTop",
        "EyeLidBottom",
        "BottleInstructionTxt",
        "SleepInstructionTxt",
        "TutorialOverTxt"

    };

        hiddenUI.Clear();

        foreach (string uiName in uiNames)
        {
            GameObject ui = GameObject.Find(uiName);

            if (ui != null)
            {
                hiddenUI.Add(ui);
                ui.SetActive(false);
            }
        }
        settingPanel.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);

        foreach (GameObject ui in hiddenUI)
        {
            if (ui != null)
                ui.SetActive(true);
        }
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void OpenSetting()
    {
        settingPanel.SetActive(true);
        pauseMenuUI.SetActive(false);
    }
    public void CloseSetting()
    {
        settingPanel.SetActive(false);
        pauseMenuUI.SetActive(true);
    }
}