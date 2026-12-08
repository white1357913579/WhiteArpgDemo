using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasePanel : MonoBehaviour
{
    protected bool isRemove = false;

    protected new string name;


    protected virtual void Awake()
    {
        
    }

    public virtual void OpenPanel(string name)
    {
        this.name = name;

        gameObject.SetActive(true);

    }

    public virtual void ClosePanel()
    {
        

        GameManager.Instance.ExitPanel = true;

        GameManager.Instance.SetUIVisibility(true);

        GameManager.Instance.isOpenningPanel = false;

        GameManager.Instance._cmInputProvider.enabled = true;

        isRemove = true;

        gameObject.SetActive(false);

        Destroy(gameObject);

        GameManager.Instance.player.Input.PlayerActions.Enable();

        MouseMamager.MainInstance.player.gameInputManager._inputAction.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        MouseMamager.MainInstance.ExitPanel();

        MouseMamager.MainInstance.player.Input.PlayerActions.Enable();

        //GameManager.Instance.ExitCameraLock();
  

        if(UIManager.Instance.panelDict.ContainsKey(name))
        {
            print(name);
            UIManager.Instance.panelDict.Remove(name);
        }

       
    }
}
