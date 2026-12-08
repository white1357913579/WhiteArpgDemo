using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TaskDetail : MonoBehaviour
{
    public Transform UITaskTitle;
    public Transform UITaskDescription;

    private void Awake()
    {
        InitUIName();
    }

    private void InitUIName()
    {
        UITaskTitle = transform.Find("TaskTitle");
        UITaskDescription = transform.Find("TaskDescription");

    }

    public void Refresh(CurrentTask_SO currentSO)
    {
        UITaskTitle.GetComponent<Text>().text = currentSO.taskTitle;


        // 收集任务显示进度
        if (currentSO.taskType == TaskType.collect && currentSO.collectItems.Count > 0)
        {
            string progressStr = "";
            foreach (var item in currentSO.collectItems)
            {
                int have;
                // 分支判断物品类型
                if (item.itemType == CollectItemType.Food)
                    have = GameManager.Instance.GetPlayerFoodTotalCount(item.ItemId);
                else if (item.itemType == CollectItemType.Weapon)
                    have = GameManager.Instance.GetPlayerWeaponTotalCount(item.ItemId);
                else
                    have = 0;

                progressStr += $" ({have}/{item.ItemCount}) ";
            }
            UITaskDescription.GetComponent<Text>().text = currentSO.taskDescription + progressStr;

           
        }
        else
        {
            UITaskDescription.GetComponent<Text>().text = currentSO.taskDescription;

           
        }


        // 歼灭敌人任务显示进度
        if (currentSO.taskType == TaskType.exterminate && currentSO.enemyGroups.Count > 0)
        {
            string progressStr = "";
            foreach (var enemy in currentSO.enemyGroups)
            {
                int killed = GameManager.Instance.GetEnemyKilledCount(enemy.enemyID);
                progressStr += $" [{enemy.enemyName} {killed}/{enemy.enemyCount}] ";
            }
            UITaskDescription.GetComponent<Text>().text = currentSO.taskDescription + progressStr;

           
        }

    }
}
