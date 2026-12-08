using System;
using System.Collections;
using System.Collections.Generic;
//using UnityEditorInternal;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Events;
using UnityEngine.UI;

public class CombatControllerBase : MonoBehaviour
{
    //输入得到数据，执行攻击
    protected Player player;
    [SerializeField] 
    private ComboList _currentComboList;

    private int _currentComboIndex;

    private int _nextComboIndex;

    private Animator _animator;

    protected bool _canExecuteCombo;

    [SerializeField] private LayerMask _targetMask;

    private RunningEventIndex _runningEventIndex;

    protected Transform _currentTarget;

    [SerializeField] private HitFXConfig[] _hitFxList;

    [SerializeField] private Transform[] _hitPoints;

    private Coroutine _executeMoveOffsetCoroutine;

    private Coroutine _stopComboCoroutine;

    private bool _isDead = false;

    public FSMForTree _tree;

    public BaseAttribute enemyAttribute;

    public event Action<int, int> UpdateHealthBarOnAttack;

    public event Action<int> DestroyHealthBarOnAttack;
    protected int MaxHealth
    {
        get
        {
            if (enemyAttribute != null)
                return enemyAttribute.maxHealth;
            else
                return 0;
        }

        set
        {
            enemyAttribute.maxHealth = value;
        }
    }

    protected int CurrentHealth
    {
        get
        {
            if (enemyAttribute != null)
                return enemyAttribute.currentHealth;
            else
                return 0;
        }

        set
        {
            enemyAttribute.currentHealth = value;
        }
    }

    public GameObject floatPoint;

    public Transform floatPos;

    public GameObject helathFloatPoint;

    public Transform healthFloatPos;

    

    protected virtual void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _canExecuteCombo = true;

        player = GetComponent<Player>();

        _runningEventIndex = new RunningEventIndex();

       
    }

    private void OnEnable()
    {
        CurrentHealth = MaxHealth;
    }


    protected virtual void Update()
    {
        
            RunEvent();
        
    }


    private void RunEvent()
    {
        
        if (_currentComboList == null)
            return;

        if (!_animator.GetCurrentAnimatorStateInfo(0).IsName(_currentComboList.TryGetComboName(_currentComboIndex))||_animator.IsInTransition(0))
                     return;

        //攻击检测
         AttackDetectionConfig attackDetectionConfig = _currentComboList.TryGetAttackDetectionConfig(_currentComboIndex, _runningEventIndex.AttackDetectionIndex);
        if(attackDetectionConfig != null)
        {
            if(_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > attackDetectionConfig.StartTime)
            {
                //执行攻击检测
                Vector3 boxPosition = transform.forward * attackDetectionConfig.Position.z + transform.up * attackDetectionConfig.Position.y + transform.right * attackDetectionConfig.Position.x;

                var targetList = Physics.OverlapBox(transform.position + boxPosition,attackDetectionConfig.Scale,Quaternion.identity,_targetMask);
               
                foreach(var target in targetList)
                {
                    //执行受击
                    target.GetComponent<CombatControllerBase>().CharacterBeHit(_currentComboList.TryGetComboInteractionConfig(_currentComboIndex, _runningEventIndex.AttackDetectionIndex),transform);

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

    protected void ExecuteCombo()
    {
       
      
        FindTarget();

        LookTarget();

        _runningEventIndex.Rest();

        _currentComboIndex = _nextComboIndex;

        _animator.CrossFadeInFixedTime(_currentComboList.TryGetComboName(_currentComboIndex), 0.1555f, 0, 0);

        UpdateComboIndex();

        _canExecuteCombo = false;

        StartCoroutine(IE_ExecuteComboCold(_currentComboList.TryGetColdTime(_currentComboIndex)));

        if(_stopComboCoroutine != null)
        {
            StopCoroutine(_stopComboCoroutine);
        }

        _stopComboCoroutine = StartCoroutine(IE_StopCombo(_currentComboList.TryGetColdTime(_currentComboIndex)));
    }

    

    IEnumerator IE_StopCombo(float coldTime)
    {
        float time = coldTime * 2f;
        while (time > 0)
        {
            yield return null;
            time -= Time.deltaTime;
        }

        _nextComboIndex = 0;
    }


    IEnumerator IE_ExecuteComboCold(float coldTime)
    {
        while(coldTime > 0)
        {
            yield return null;
            coldTime -= Time.deltaTime;
        }

        _canExecuteCombo = true;
    }

    private void UpdateComboIndex()
    {
        _nextComboIndex++;

        if(_nextComboIndex >= _currentComboList.TryGetComboListCount())
        {
            _nextComboIndex = 0;
        }
    }


    public void CharacterBeHit(ComboInteractionConfig interactionConfig,Transform attacker)
    {
        if (_isDead) 
            return;

        int weaponDamage = PlayerWeaponHandler.Instance?.GetCurrentWeaponDamage() ?? 0;

        int totalDamage = interactionConfig.Damage + weaponDamage;

        transform.forward = -attacker.forward;
        //播放受击动画
        _animator.Play(interactionConfig.HitName, 0, 0);

        //伤害跳字
        GameObject gb = Instantiate(floatPoint, floatPos.position, Quaternion.identity) as GameObject;
        gb.transform.GetChild(0).GetComponent<TextMesh>().text = totalDamage.ToString();

        //生成受击特效
        var fxObj = _hitFxList[(int)interactionConfig.AttackForce].TryGetOneFXObj();

        ToolManager.MainInstance.PlayOneFX(fxObj, _hitPoints[0].position, Vector3.zero, new Vector3(1, 1, 1));

        //生成受击音效
        AudioClip hitClip = _hitFxList[(int)interactionConfig.AttackForce].TryGetOneSFXClip();

        
        StartCoroutine(PlayHitSFXWithDelay(hitClip, 0.8f, 1f, 0.05f));

        
        IEnumerator PlayHitSFXWithDelay(AudioClip clip, float volume, float duration, float delay)
        {
            yield return new WaitForSeconds(delay);

            ToolManager.MainInstance.PlayOneSFX(clip, volume, duration);
        }

        

        //扣血
        if (CurrentHealth - totalDamage > 0)
        {
            CurrentHealth -= totalDamage;

            UpdateHealthBarOnAttack?.Invoke(CurrentHealth,MaxHealth);
        }
        else
        {
            if (CurrentHealth > 0)
            {

                CurrentHealth = 0;

                UpdateHealthBarOnAttack?.Invoke(CurrentHealth, MaxHealth);

                _isDead = true;
                //触发死亡
                _animator.Play("Die", 0, 0);

                _tree.TransitionState(EnemyState.Dead);

                StartCoroutine(IE_Death());
            }
           
        }

    }

    IEnumerator IE_Death()
    {
        yield return new WaitForSeconds(3);

        Destroy(gameObject);

        DestroyHealthBarOnAttack?.Invoke(CurrentHealth);

       
    }

    private void FindTarget()
    {
        if (_currentTarget != null)
            return;

        

        var targetList = Physics.OverlapBox(transform.position, new Vector3(4, 4, 4), Quaternion.identity, _targetMask);

        float distanceMin = float.MaxValue;

        foreach(var target in targetList)
        {
          

            if (Vector3.Distance(target.transform.position,transform.position) < distanceMin)
            {
                _currentTarget = target.transform;

                distanceMin = Vector3.Distance(target.transform.position,transform.position);
            }
        }
    }


    private void LookTarget()
    {
        if (_currentTarget == null)
            return;

        Vector3 dir = _currentTarget.position - transform.position;

        transform.forward = dir.normalized;

        
    }

    

    



     

}
