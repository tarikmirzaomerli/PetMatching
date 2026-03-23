using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int dogruAdet;
    public int yanlisAdet;

    [SerializeField] GameObject BirinciYildiz, ÝkinciYildiz, UcuncuYildiz;

    [SerializeField] Transform DragObjeler;

    [SerializeField] GameObject dogruPanel, yanlisPanel;

    public void DogruArttir()
    {
        dogruAdet++;

        if(dogruAdet==4)
        {
            dogruPanel.SetActive(true);
        }else
        {
            print("Oyun devam ediyor.");
        }
    }

    public void YanlisArttir()
    {
        yanlisAdet++;

        if(yanlisAdet==1)
        {
            UcuncuYildiz.SetActive(false);
            
        }
        else if (yanlisAdet == 2)
        {
            ÝkinciYildiz.SetActive(false);
        }
        
        else if (yanlisAdet == 3)
        {
            BirinciYildiz.SetActive(false);


            Invoke("DragObjeleriKapat", 1f);

        }
    }

    void DragObjeleriKapat()
    {
        yanlisPanel.SetActive(true);
        foreach (Transform child in DragObjeler)
        {
            child.GetComponent<DragDrop>().enabled = false;
        }
    }

    public void OyunuYenidenBaslatFNC()
    {
        SceneManager.LoadScene(0);
    }
}
