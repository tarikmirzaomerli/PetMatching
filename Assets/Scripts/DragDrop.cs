using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class DragDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    RectTransform rectTransform;
    Canvas canvas;
    CanvasGroup canvasGroup;

    Vector2 baslangicPos;


    public bool dogruYereBirakildimi = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();

    }

    private void Start()
    {
        baslangicPos = rectTransform.anchoredPosition;
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        if (dogruYereBirakildimi) return;


        canvasGroup.alpha = 0.8f;
        canvasGroup.blocksRaycasts = false;
      
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dogruYereBirakildimi) return;

        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (dogruYereBirakildimi) return;
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;

        if (!dogruYereBirakildimi)
        {
            rectTransform.DOAnchorPos(baslangicPos, .5f).SetEase(Ease.OutBounce);
        }
    }
}
