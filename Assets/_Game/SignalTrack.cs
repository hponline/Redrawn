using UnityEngine;

public class SignalTrack : MonoBehaviour
{
    public GameObject fogofwar;
    public GameObject Player;

    public void ShowFogofWar(GameObject obj)
    {
        obj.SetActive(true);
    }
    public void DisableFogofWar(GameObject obj)
    {
        obj.SetActive(false);
    }

    public void ShowScript()
    {
        Player.GetComponent<PlayerMovement>().enabled = true;
    }
    public void DisableScript()
    {
        Player.GetComponent<PlayerMovement>().enabled = false;
    }
}
