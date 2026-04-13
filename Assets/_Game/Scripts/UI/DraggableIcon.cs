using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    RectTransform rect;
    Canvas canvas;
    [SerializeField] Transform iconContainer;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        iconContainer = GameObject.FindWithTag("IconContainer").transform;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        transform.SetParent(canvas.transform); // diðer UI'larýn üstüne çýksýn
        GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData e)
    {
        rect.anchoredPosition += e.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData e)
    {
        GetComponent<CanvasGroup>().blocksRaycasts = true;
        // Map panel sýnýrlarý içindeyse býrak, deðilse sil/geri al
        transform.SetParent(iconContainer);
    }
}