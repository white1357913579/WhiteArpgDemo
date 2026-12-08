using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class EnemyCombatController : MonoBehaviour
{

   [SerializeField]
    private ComboList _currentComboList;
   
    private int _currentComboIndex = 0;


    public Animator _animator;

    [SerializeField] private LayerMask _targetMask;

    [SerializeField] public HitFXConfig[] _hitFxList;

    [SerializeField] public Transform[] _hitPoints;

    public RunningEventIndex _runningEventIndex;


    protected virtual void Awake()
    {
        _animator = GetComponentInChildren<Animator>();

        _runningEventIndex = new RunningEventIndex();
    }

    private void Update()
    {

        EnemyRunEvent();

    }

    private void EnemyRunEvent()
    {
        

        if (_currentComboList == null)
            return;

        if (!_animator.GetCurrentAnimatorStateInfo(0).IsName(_currentComboList.TryGetComboName(_currentComboIndex)) || _animator.IsInTransition(0))
            return;

        //攻击检测
        AttackDetectionConfig attackDetectionConfig = _currentComboList.TryGetAttackDetectionConfig(_currentComboIndex, _runningEventIndex.AttackDetectionIndex);
        if (attackDetectionConfig != null)
        {
            if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > attackDetectionConfig.StartTime)
            {
                //执行攻击检测
                Vector3 boxPosition = transform.forward * attackDetectionConfig.Position.z + transform.up * attackDetectionConfig.Position.y + transform.right * attackDetectionConfig.Position.x;

                var targetList = Physics.OverlapBox(transform.position + boxPosition, attackDetectionConfig.Scale, Quaternion.identity, _targetMask);

                foreach (var target in targetList)
                {
                    target.GetComponent<PlayerBeHited>().PlayerBeHit(_currentComboList.TryGetComboInteractionConfig(_currentComboIndex, 0));
                }

                //执行一次事件后
                _runningEventIndex.AttackDetectionIndex++;
                
            }

        }

        //生成特效
        FXConfig fXConfig = _currentComboList.TryGetFXConfig(_currentComboIndex, _runningEventIndex.AttackDetectionIndex);
        if (fXConfig != null)
        {
            if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > fXConfig.StartTime)
            {
                //执行攻击检测
                Vector3 fxPosition = transform.forward * fXConfig.Position.z + transform.up * fXConfig.Position.y + transform.right * fXConfig.Position.x;

                ToolManager.MainInstance.PlayOneFX(fXConfig.FXObj, fxPosition + transform.position, transform.eulerAngles + fXConfig.Rotation, fXConfig.Scale);

                //执行一次事件后
                _runningEventIndex.FXIndex++;
            }

        }


        //生成攻击音效
        SFXConfig sfxConfig = _currentComboList.TryGetSFXConfig(_currentComboIndex, _runningEventIndex.SFXIndex);
        if (sfxConfig != null)
        {
            if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > sfxConfig.StartTime)
            {
                // 调用工具类播放音效
                ToolManager.MainInstance.PlayOneSFX(sfxConfig.AudioClip, sfxConfig.Volume, sfxConfig.Duration);

                // 执行下一个音效事件
                _runningEventIndex.SFXIndex++;
            }
        }

        

    }


    

}


