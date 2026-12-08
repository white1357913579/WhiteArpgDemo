using BehaviorDesigner.Runtime.Tasks.Unity.UnityRenderer;
using NodeCanvas.DialogueTrees;
using NodeCanvas.DialogueTrees.UI.Examples;
using UnityEngine;

public class NPCTalk : MonoBehaviour
{
    HUD hud;
    DialogueUGUI dialogueUGUI;
    [SerializeField] DialogueTreeController dialogue;
  
    // 存储需要隐藏的UI元素（在Inspector中拖拽赋值）
    [SerializeField] GameObject[] uiElementsToHideDuringDialogue;

    [SerializeField] GameObject[] uiElementsToHideDuringDialogueOnPanel;

    private void Awake()
    {
        hud = FindObjectOfType<HUD>();
        dialogueUGUI = FindObjectOfType<DialogueUGUI>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hud.talkUI.SetActive(true);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) 
            return;

        if (GameManager.Instance.isOpenningPanel == true)
        {
            SetUITalkVisibility(false);
            return;
        }
       
        // 检测交互按键
        if (hud.player.Input.InputActions.Dialogue.DialogueAction.WasPressedThisFrame())
        {
            PlayerStartDialogue();
        }

        // 根据对话状态更新UI
        UpdateUI();

      
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hud.talkUI.SetActive(false);
        }
    }

    public void PlayerStartDialogue()
    {
        dialogue.StartDialogue();

        MouseMamager.MainInstance.EnterPanel();

        //GameManager.Instance.EnterCameraLock();

        GameManager.Instance._cmInputProvider.enabled = false;  

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        hud.player.Input.PlayerActions.Disable();
        hud.player.gameInputManager._inputAction.Disable();

        hud.talkUI.SetActive(false);
        SetUIVisibility(false);
    }

    private void UpdateUI()
    {
        bool isDialogueRunning = dialogueUGUI.isTalkRunning;

        // 更新交互提示
        hud.talkUI.SetActive(!isDialogueRunning);

        // 更新其他UI
        SetUIVisibility(!isDialogueRunning);

        
    }

    private void SetUIVisibility(bool visible)
    {
        foreach (GameObject uiElement in uiElementsToHideDuringDialogue)
        {
            if (uiElement != null)
                uiElement.SetActive(visible);
        }
    }

    private void SetUITalkVisibility(bool visible)
    {
        foreach (GameObject uiElement in uiElementsToHideDuringDialogueOnPanel)
        {
            if (uiElement != null)
                uiElement.SetActive(visible);
        }
    }
}