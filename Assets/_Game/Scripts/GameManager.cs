using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Timer")]
    [Range(0, 11)] public int startTime;
    public TextMeshProUGUI timerTxt;


    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        TimeManager.Instance.StartTimer(startTime);
    }

    private void OnEnable()
    {
        TimeManager.Instance.OnTick += UpdateTimer;
    }
    private void OnDisable()
    {
        TimeManager.Instance.OnTick -= UpdateTimer;
    }

    public void UpdateTimer(float remaining)
    {
        int minutes = Mathf.FloorToInt(remaining / 60);
        int seconds = Mathf.FloorToInt(remaining % 60);
        timerTxt.SetText("{0:00}:{1:00}", minutes, seconds);
    }
}
