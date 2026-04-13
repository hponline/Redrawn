using UnityEngine;

public class HospitalTrigger : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("HastaneTrigger");
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            UIManager.Instance.MapPanelOpen();
        }
    }
}
