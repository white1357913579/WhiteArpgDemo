using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using QixiLuo.Tool.Singleton;
public class GameInputManager : Singleton<GameInputManager>
{
    public GameInputAction _inputAction;
    //public Vector2 MovementVec => _inputAction.InputAction.Movement.ReadValue<Vector2>();
    public Vector2 CameraLookVec => _inputAction.InputAction.CameraLook.ReadValue<Vector2>();
    
    public InputBuffer LAttack => _lAttackBuffer;
    public float BufferTime = 0.2f;
    private InputBuffer _lAttackBuffer;
    private List<InputBuffer> _inputBufferList = new List<InputBuffer>();
    private void OnEnable()
    {
        _inputAction.Enable();
    }
    private void OnDisable()
    {
        _inputAction.Disable();
    }
    protected override void Awake()
    {
        _inputAction = new GameInputAction();
        _lAttackBuffer = new InputBuffer(_inputAction.InputAction.LAttack);
        _inputBufferList.Add(_lAttackBuffer);
    }
    private void Update()
    {
        foreach (var inputBuffer in _inputBufferList)
        {
            
                inputBuffer.Update();
            
        }
    }
}
public class InputBuffer
{
    InputAction _inputAction;
    float time = 0;
    private bool _triggered;
    private bool _run;
    public bool Triggered
    {
        get
        {
            return _triggered;
        }
    }
    public InputBuffer(InputAction inputAction)
    {
        _inputAction = inputAction;
        _triggered = false;
    }
    public void ResetTrigger()
    {
        _run = false;
        _triggered = false;
    }
    public void Update()
    {
        if (_inputAction.triggered)
        {
            _triggered = true;
            time = 0;
            _run = true;
        }
        if (!_run) return;
        if (time < GameInputManager.MainInstance.BufferTime)
        {
            time += Time.deltaTime;
        }
        else
        {
            _triggered = false;
        }
    }
}