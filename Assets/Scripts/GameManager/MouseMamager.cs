using QixiLuo.Tool.Singleton;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseMamager : Singleton<MouseMamager>
{
    public Player player;

   
    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        player.Input.InputActions.Mouse.DisplayMouse.performed += OnPerformedDisplayMouse;

        player.Input.InputActions.Mouse.DisplayMouse.canceled += OnPerformedDisplayMouseCanceled;
    }

    public void EnterPanel()
    {
        player.Input.InputActions.Mouse.DisplayMouse.performed -= OnPerformedDisplayMouse;

        player.Input.InputActions.Mouse.DisplayMouse.canceled -= OnPerformedDisplayMouseCanceled;
    }

    public void ExitPanel()
    {
        player.Input.InputActions.Mouse.DisplayMouse.performed += OnPerformedDisplayMouse;

        player.Input.InputActions.Mouse.DisplayMouse.canceled += OnPerformedDisplayMouseCanceled;
    }

    private void OnPerformedDisplayMouse(InputAction.CallbackContext context)
    {
      

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        player.gameInputManager._inputAction.Disable();
       
        //GameManager.Instance.EnterCameraLock();

        GameManager.Instance._cmInputProvider.enabled = false;
            

    }

    private void OnPerformedDisplayMouseCanceled(InputAction.CallbackContext context)
    {
   
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        player.gameInputManager._inputAction.Enable();

        //GameManager.Instance.ExitCameraLock();

        GameManager.Instance._cmInputProvider.enabled = true;
    }

   
}
