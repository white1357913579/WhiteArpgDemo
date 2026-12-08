using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TaskManager : MonoBehaviour
{
    private static TaskManager _instance;

    public static TaskManager Instance
    {
        get
        {
            return _instance;
        }
    }

    private void Awake()
    {
        _instance = this;
        DontDestroyOnLoad(gameObject);

        //CopyTaskButton(1);
    }

   

    [Header("SO获取")]
    public TaskData_SO taskListData;
    public CurrentTask_SO currentTaskData;
    
    [Header("放弃键")]
    public Button myButton;

    //一些其他的变量
    private string taskInfo;
    private bool isClear;
    private bool missID;

  
    /// <summary>
    /// 获取任务列表ID
    /// </summary>
    /// <param name="ID"></param>
    /// <returns></returns>
    public TaskDetails GetTaskDetails(int ID)
    {
        //返回任务列表中ID为i（传入参数）的东西
        return taskListData.TaskDetailsList.Find(i => i.taskID == ID);
    }

    

    /// <summary>
    /// 从任务总列表中拷贝任务至当前任务（按钮模式）
    /// </summary>
    /// <param name="ID"></param>
    public void CopyTaskButton(int ID)//根据ID进行拷贝，可以改成根据列表里的任务来传入ID
    {
        CopyTaskDataToCurrentTask(taskListData, currentTaskData, ID);
    }

    /// <summary>
    /// 复制任务从任务总表至当前任务SO
    /// </summary>
    /// <param name="source"></param>
    /// <param name="destination"></param>
    /// <param name="ID"></param>
    void CopyTaskDataToCurrentTask(TaskData_SO source, CurrentTask_SO destination, int ID)
    {
        //关闭清除任务状态
        isClear = false;
        missID = false;
        // 寻找TaskData_SO中taskID为传入的ID的项
        TaskDetails taskDetailsToCopy = source.TaskDetailsList.Find(task => task.taskID == ID);

        // 如果找到了符合条件的项，则复制数据到CurrentTask_SO
        if (taskDetailsToCopy != null)
        {
            //开始复制
            destination.taskID = taskDetailsToCopy.taskID.ToString();
            destination.taskName = taskDetailsToCopy.taskName;
            destination.taskTitle = taskDetailsToCopy.taskTitle;
            destination.taskType = taskDetailsToCopy.taskType;
            destination.taskDescription = taskDetailsToCopy.taskDescription;

            
            switch (destination.taskType)
            {
                case TaskType.collect:
                {
                        destination.collectItems = new List<CurrentTask_SO.CollectItem>();
                        foreach (TaskDetails.CollectItem sourceCollect in taskDetailsToCopy.collectItems)
                         {
                            CurrentTask_SO.CollectItem destinationCollect = new CurrentTask_SO.CollectItem
                            {
                                itemType = sourceCollect.itemType,
                                ItemName = sourceCollect.ItemName,
                                ItemCount = sourceCollect.ItemCount,
                                npcId = sourceCollect.npcId,
                                ItemId = sourceCollect.ItemId,
                            };
                          destination.collectItems.Add(destinationCollect);
                          }
                }
                   break;

                case TaskType.exterminate:
                    {
                        destination.enemyGroups = new List<CurrentTask_SO.EnemyGroup>();
                        foreach (TaskDetails.EnemyGroup sourceCollect in taskDetailsToCopy.enemyGroups)
                        {
                            CurrentTask_SO.EnemyGroup destinationCollect = new CurrentTask_SO.EnemyGroup
                            {
                                
                                enemyName = sourceCollect.enemyName,
                                enemyCount = sourceCollect.enemyCount,
                                enemyID = sourceCollect.enemyID,
                            };
                            destination.enemyGroups.Add(destinationCollect);
                        }


                    }
                    break;
               
            }


            // 其他参数的复制...
            destination.rewardList = new List<TaskRewardItem>();
            foreach (var sourceReward in taskDetailsToCopy.rewardList)
            {
                TaskRewardItem copyReward = new TaskRewardItem()
                {
                    rewardType = sourceReward.rewardType,
                    goldCount = sourceReward.goldCount,
                    itemTableId = sourceReward.itemTableId,
                    itemCount = sourceReward.itemCount
                };
                destination.rewardList.Add(copyReward);
            }

           
        }
        else
        {
            missID = true;
            Debug.LogWarning("未找到相应ID的任务");
        }
    }

    
   
}
