using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject[] panels;

    // Sound manager ypaýlcak

    public void LoadScreen(int index)
    {
        SceneManager.LoadScene(index);
    }

    public void SelectButton(int index)
    {
        foreach (var panel in panels)
        {
            panel.SetActive(false);
        }
        panels[index].SetActive(true);
    }

    public void ExitButton()
    {
        Application.Quit();
    }
}
