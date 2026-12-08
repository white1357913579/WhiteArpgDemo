using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TaskData_SO", menuName = "Data/Test4/CurrentTask")]
public class CurrentTask_SO : ScriptableObject

{
    [Header("任务数据")]
    public string taskID;
    public string taskName;
    public string taskTitle;
    public TaskType taskType;
    [TextArea]
    public string taskDescription;//任务简介

    [Header("任务目标")]
    [Header("敌人数量与类型")]
    public List<EnemyGroup> enemyGroups;
    [Header("收集任务物品")]
    public List<CollectItem> collectItems;


    public Action OnTaskProgressUpdate;

    [System.Serializable]
    public class EnemyGroup  
    {
        public string enemyID;
        public string enemyName;
        [Tooltip("敌人数")] public int enemyCount;//敌人数
       
    }

    [System.Serializable]
    public class CollectItem
    {

        public CollectItemType itemType; 
        public string npcId;
        public string ItemName;
        public int ItemId;
        [Tooltip("收集数")] public int ItemCount;//收集数
    }



    [Header("任务报酬")]
    public List<TaskRewardItem> rewardList;



    public void TriggerProgressUpdate()
    {
        OnTaskProgressUpdate?.Invoke();
    }


}
