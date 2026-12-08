using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "TaskData_SO", menuName = "Data/Test4/Task")]
public class TaskData_SO : ScriptableObject
{
    public List<TaskDetails> TaskDetailsList;
}


[System.Serializable]
public class TaskDetails
{
    [Header("任务数据，ID以1开头")]
    [Header("ID与头像")]
    public int taskID;//任务ID（必要）
    public string taskName;//任务名称
    public string taskTitle;//任务标题
    public TaskType taskType;//任务类型
    [TextArea]
    public string taskDescription;//任务简介

    [Header("任务目标")]
    [Header("敌人数量与类型")]
    public List<EnemyGroup> enemyGroups;
    [Header("收集任务物品")]
    public List<CollectItem> collectItems;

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
   
}


