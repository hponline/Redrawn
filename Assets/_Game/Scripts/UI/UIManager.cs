using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    PlayerInput playerInput;

    public GameObject mapPanel;
    public GameObject pausePanel;
    public GameObject[] panels;

    private void Awake()
    {
        playerInput = new PlayerInput();
        Instance = this;
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
    }
    private void OnDisable()
    {
        playerInput.Player.Disable();
    }

    private void Update()
    {
        if (playerInput.Player.Map.triggered)
            MapPanelOpen();
        if (playerInput.Player.Esc.triggered)
        {
            PausePanel();
        }
    }

    public void MapPanelOpen()
    {
        mapPanel.SetActive(!mapPanel.activeSelf);
    }

    public void Resume()
    {
        Time.timeScale = 1.0f;
        foreach (var panel in panels)
        {
            panel.SetActive(false);
        }
    }
    public void PausePanel()
    {
        Time.timeScale = 0f;
        foreach (var panel in panels)
        {
            panel.SetActive(false);
        }
        pausePanel.SetActive(true);
    }
    public void RestartButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Resume();
    }
    public void ExitButton()
    {
        Application.Quit();
    }
}
