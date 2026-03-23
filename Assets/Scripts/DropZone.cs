using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class NewMonoBehaviourScript : MonoBehaviour, IDropHandler
{
    GameManager gameManager;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    public void OnDrop(PointerEventData eventData)
    {
        GameObject birakilanNesne = eventData.pointerDrag;
        if (birakilanNesne != null)
        {
            DragDrop dragDrop = birakilanNesne.GetComponent<DragDrop>();

            if (dragDrop.name== gameObject.name)
            {
                dragDrop.GetComponent<RectTransform>().DOAnchorPos(GetComponent<RectTransform>().anchoredPosition, .1f);
                dragDrop.dogruYereBirakildimi = true;
                dragDrop.GetComponent<CanvasGroup>().blocksRaycasts = false;
                gameManager.DogruArttir();
            }
            else
            {
                dragDrop.dogruYereBirakildimi = false;
                gameManager.YanlisArttir();

            }
           
            
        }
       
    }
}
