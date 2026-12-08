using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TipToast : MonoBehaviour
{
    
    public Text tipText;
    public float showTime = 1.5f;
    private Coroutine hideCor;


    /// œ‘ æÃ· æ
    public void ShowTip(string msg)
    {
       
        tipText.text = msg;
        if (hideCor != null) StopCoroutine(hideCor);
        hideCor = StartCoroutine(HideAfterTime());
    }

    IEnumerator HideAfterTime()
    {
        yield return new WaitForSeconds(showTime);
        Destroy(this.gameObject);
    }
}
