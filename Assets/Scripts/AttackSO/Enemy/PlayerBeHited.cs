using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBeHited : MonoBehaviour
{
    public EnemyCombatController enemyCombatController;

    public Animator animator;

    public Player player;

    public BaseAttribute playerBaseAttribute;

    public event Action<int, int> UpdateHealthBar;

    public CombatControllerBase combatController;

   
    private int CurrentHealth
    {
        get
        {
            if (playerBaseAttribute != null)
                return playerBaseAttribute.currentHealth;
            else
                return 0;
        }

        set
        {
            playerBaseAttribute.currentHealth = value;
        }
    }

    private int MaxHealth
    {
        get
        {
            if (playerBaseAttribute != null)
                return playerBaseAttribute.maxHealth;
            else
                return 0;
        }

        set
        {
            playerBaseAttribute.maxHealth = value;
        }
    }

    private bool _isDead = false;
    private void OnEnable()
    {
        CurrentHealth = MaxHealth;

        FoodEventManager.OnFoodUsed += OnFoodUsed;
    }

    private void OnDisable()
    {
        // 取消订阅，避免内存泄漏
        FoodEventManager.OnFoodUsed -= OnFoodUsed;
    }
    public void PlayerBeHit(ComboInteractionConfig interactionConfig)
    {
        if (_isDead)
            return;

        //播放受击动画
        animator.Play(interactionConfig.HitName, 0);

        player.Input.enabled = false;

        //生成受击特效
        var fxObj = enemyCombatController._hitFxList[(int)interactionConfig.AttackForce].TryGetOneFXObj();
        ToolManager.MainInstance.PlayOneFX(fxObj, enemyCombatController._hitPoints[0].position, Vector3.zero, new Vector3(1, 1, 1));

        //伤害跳字
        GameObject gb = Instantiate(combatController.floatPoint, combatController.floatPos.position, Quaternion.identity) as GameObject;
        gb.transform.GetChild(0).GetComponent<TextMesh>().text = interactionConfig.Damage.ToString();

        //生成受击音效
        AudioClip hitClip = enemyCombatController._hitFxList[(int)interactionConfig.AttackForce].TryGetOneSFXClip();



        //扣血
        if (CurrentHealth - interactionConfig.Damage > 0)
        {
            CurrentHealth -= interactionConfig.Damage;

            UpdateHealthBar?.Invoke(CurrentHealth, MaxHealth);
        }
        else
        {
            if (CurrentHealth > 0)
            {

                CurrentHealth = 0;

                UpdateHealthBar?.Invoke(CurrentHealth, MaxHealth);

                _isDead = true;
                //触发死亡
                animator.Play("PlayerDie", 0, 0);

                player.Input.InputActions.Disable();

                player.gameInputManager._inputAction.Disable();

                StartCoroutine(IE_Death());
            }


        }


        StartCoroutine(PlayHitSFXWithDelay(hitClip, 0.8f, 1f, 0.05f));

        StartCoroutine(UnlockAfterHitAnimation(interactionConfig.HitName));

        IEnumerator IE_Death()
        {
            yield return new WaitForSeconds(3);

            Destroy(gameObject);

        }
    }
    private IEnumerator UnlockAfterHitAnimation(string hitAnimName)
    {
        // 等待动画播放（通过normalizedTime判断动画进度）
        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).IsName(hitAnimName)
            && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.75f
            && !animator.IsInTransition(0)
            
        );
       
        // 动画结束，解锁玩家操作
        player.Input.enabled = true;
    }

    private void OnFoodUsed(object sender, FoodUsedEventArgs e)
    {
        if (_isDead)
            return;

        // 获取食物恢复的血量
        int healthRestore = e.foodData.healthRestore;

        //回血跳字
        GameObject gb = Instantiate(combatController.helathFloatPoint,combatController.healthFloatPos.position, Quaternion.identity) as GameObject;
        gb.transform.GetChild(0).GetComponent<TextMesh>().text ="+" + e.foodData.healthRestore.ToString();
        

        // 计算新的血量（不能超过最大血量）
        int newHealth = CurrentHealth + healthRestore;
        if (newHealth > MaxHealth)
        {
            newHealth = MaxHealth;
        }

        // 更新血量
        CurrentHealth = newHealth;

        
        // 触发UI更新事件
        UpdateHealthBar?.Invoke(CurrentHealth, MaxHealth);

        

        Debug.Log($"使用了食物 {e.foodData.name}，恢复了 {healthRestore} 点生命值，当前生命值: {CurrentHealth}/{MaxHealth}");
    }

    IEnumerator PlayHitSFXWithDelay(AudioClip clip, float volume, float duration, float delay)
    {
        yield return new WaitForSeconds(delay);

        ToolManager.MainInstance.PlayOneSFX(clip, volume, duration);
    }

}

    

