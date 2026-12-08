using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TaskEnter : MonoBehaviour
{
    public Transform UITaskUIDescription;
    public Transform UITaskDistance;
    // 绑定全局当前任务SO
    public CurrentTask_SO currentTaskSO;

   

    private void Awake()
    {
        InitUIName();
        // 默认隐藏悬浮面板
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        // 面板激活时订阅进度更新事件
        if (currentTaskSO != null)
            currentTaskSO.OnTaskProgressUpdate += RefreshTaskDesc;
        // 激活立刻刷新一次文本
        RefreshTaskDesc();
    }

    private void OnDisable()
    {
        // 面板关闭取消订阅，防止内存泄漏
        if (currentTaskSO != null)
            currentTaskSO.OnTaskProgressUpdate -= RefreshTaskDesc;
    }

    private void InitUIName()
    {
        UITaskUIDescription = transform.Find("TaskUIDescription");
        UITaskDistance = transform.Find("TaskDistance");
        
    }

    // 和TaskDetail完全相同的进度文本生成逻辑，保证两边文字一致
    public void RefreshTaskDesc()
    {
        if (currentTaskSO == null || UITaskUIDescription == null) return;

        string baseDesc = currentTaskSO.taskDescription;
        string progressStr = "";

        // 收集任务进度
        if (currentTaskSO.taskType == TaskType.collect && currentTaskSO.collectItems.Count > 0)
        {
            foreach (var item in currentTaskSO.collectItems)
            {
                int have;
                if (item.itemType == CollectItemType.Food)
                    have = GameManager.Instance.GetPlayerFoodTotalCount(item.ItemId);
                else if (item.itemType == CollectItemType.Weapon)
                    have = GameManager.Instance.GetPlayerWeaponTotalCount(item.ItemId);
                else
                    have = 0;
                progressStr += $" ({have}/{item.ItemCount}) ";
            }
        }
        // 歼灭任务进度
        else if (currentTaskSO.taskType == TaskType.exterminate && currentTaskSO.enemyGroups.Count > 0)
        {
            foreach (var enemy in currentTaskSO.enemyGroups)
            {
                int killed = GameManager.Instance.GetEnemyKilledCount(enemy.enemyID);
                progressStr += $" [{enemy.enemyName} {killed}/{enemy.enemyCount}] ";
            }
        }

        UITaskUIDescription.GetComponent<Text>().text = baseDesc + progressStr;
    }

  
}
