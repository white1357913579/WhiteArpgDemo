using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;


public class TaskPanel : BasePanel
{
    [Header("数据SO")]
    public TaskData_SO taskListData;
    public CurrentTask_SO currentTaskSO;

    public Transform UICloseBtn;
    public Transform UICenter;
    public Transform UITaskListScrollView;
    public Transform UITaskDetailName;
    public Transform UITaskDetailScrollView;
    public Transform UIRewardScrollView;
    public Transform UIRewardDescription;

    public Transform UITrackBtn;
    
    public Transform UIClaimRewardBtn;

    public GameObject UITaskListCellPrefab;
    public GameObject UITaskRewardCellPrefab;

    public GameObject floatPrefab;
    public Transform floatPoint;

   

    protected override void Awake()
    {
        InitUI();

        
    }



    private void InitUI()
    {
        InitUIName();
        InitClick();
    }


   
    private void Start()
    {
        RefreshUI();

       
    }
    private void RefreshUI()
    {
        RefreshTaskListScroll();
    }

    private void RefreshTaskListScroll()
    {
        RectTransform scrollContent = UITaskListScrollView.GetComponent<ScrollRect>().content;

        for (int i = 0; i < scrollContent.childCount; i++)
        {
            Destroy(scrollContent.GetChild(i).gameObject);
        }

        if (taskListData == null || taskListData.TaskDetailsList == null || taskListData.TaskDetailsList.Count == 0)
        {
            UITaskListScrollView.gameObject.SetActive(false);

            UITaskDetailName.gameObject.SetActive(false);

            UITaskDetailScrollView.gameObject.SetActive(false);

            UIRewardDescription.gameObject.SetActive(false);

            UIRewardScrollView.gameObject.SetActive(false);

            UITrackBtn.gameObject.SetActive(false);

            UIClaimRewardBtn.gameObject.SetActive(false);

            return;
        }
          
        
        // 遍历所有任务生成Cell
        foreach (TaskDetails task in taskListData.TaskDetailsList)

        {
            Transform cellTrans = Instantiate(UITaskListCellPrefab.transform, scrollContent);
            TaskListCell cell = cellTrans.GetComponent<TaskListCell>();

            cell.Refresh(task);

            // 绑定Cell点击回调
            cell.OnCellClick = RefreshDetail;
        }

        
        TaskDetails defultTask = taskListData.TaskDetailsList[0];
        RefreshDetail(defultTask);
        print($"面板打开默认加载首任务：{defultTask.taskName} ID:{defultTask.taskID}");
    }

    private void InitUIName()
    {
        
        UICloseBtn = transform.Find("RightTop/Close");
        UICenter = transform.Find("Center");
        UITaskListScrollView = transform.Find("Center/Task List Scroll View");
        UITaskDetailName = transform.Find("Center/TaskDetailName");
        UITaskDetailScrollView = transform.Find("Center/Task Detail Scroll View");
        UIRewardScrollView = transform.Find("Center/Reward Scroll View");
        UIRewardDescription = transform.Find("Center/Reward Description");

        UITrackBtn = transform.Find("Bottom/BottomMenus/Track");
        
        UIClaimRewardBtn = transform.Find("Bottom/BottomMenus/ClaimReward");


    }

    private void InitClick()
    {
        UICloseBtn.GetComponent<Button>().onClick.AddListener(OnClickClose);

        UITrackBtn.GetComponent<Button>().onClick.AddListener(OnClickTrack);

        UIClaimRewardBtn.GetComponent<Button>().onClick.AddListener(OnClickClaimReward);
    }

    public void RefreshDetail(TaskDetails selectTask)
    {

        TaskManager.Instance.CopyTaskButton(selectTask.taskID);

        UITaskDetailName.GetComponent<Text>().text = currentTaskSO.taskName;

        UITaskDetailScrollView.GetComponent<ScrollRect>().content.GetChild(0).GetComponent<TaskDetail>().Refresh(currentTaskSO);

        RectTransform rewardContent = UIRewardScrollView.GetComponent<ScrollRect>().content;
        // 清空旧奖励
        for (int i = 0; i < rewardContent.childCount; i++)
        {
            Destroy(rewardContent.GetChild(i).gameObject);
        }
        // 实例化奖励Cell
        foreach (var reward in currentTaskSO.rewardList)
        {
            var cellObj = Instantiate(UITaskRewardCellPrefab, rewardContent);
            var cell = cellObj.GetComponent<TaskRewardCell>();
            cell.Refresh(reward);
        }


        bool taskFinish = false;
        if (currentTaskSO.taskType == TaskType.collect)
        {
            taskFinish = GameManager.Instance.CheckCollectTaskComplete(currentTaskSO);
        }
        else if (currentTaskSO.taskType == TaskType.exterminate)
        {
            taskFinish = GameManager.Instance.CheckExterminateTaskComplete(currentTaskSO);
        }


        if (taskFinish && TaskTrackManager.Instance.IsTrackingTask(currentTaskSO.taskID))
        {
            // 标记任务完成，UI显示可领奖
            UITrackBtn.gameObject.SetActive(false);

            UIClaimRewardBtn.gameObject.SetActive(true);
        }
        else
        {
            UITrackBtn.gameObject.SetActive(true);

            UIClaimRewardBtn.gameObject.SetActive(false);

        }

        RefreshTrackBtnState();

        currentTaskSO.TriggerProgressUpdate();
    }


    private void OnClickClose()
    {
        print(">>>>> OnClickClose");

        ClosePanel();
    }

    private void OnClickTrack()
    {
        CurrentTask_SO selectedCurrentTask = currentTaskSO;
        bool isTrackThisTask = TaskTrackManager.Instance.IsTrackingTask(selectedCurrentTask.taskID);

        if (isTrackThisTask)
        {
            // 已在追踪当前任务：取消追踪
            TaskTrackManager.Instance.ClearAllTrackMark();
            RefreshTrackBtnState(); // 立刻刷新按钮文字
        }
        else
        {
            
            TaskTrackManager.Instance.StartTrackTask(selectedCurrentTask);

            bool taskFinish = GameManager.Instance.CheckCollectTaskComplete(currentTaskSO);
            if (taskFinish && TaskTrackManager.Instance.IsTrackingTask(currentTaskSO.taskID))
            {
                // 标记任务完成，UI显示可领奖
                UITrackBtn.gameObject.SetActive(false);

                UIClaimRewardBtn.gameObject.SetActive(true);
            }

            RefreshTrackBtnState(); // 立刻刷新按钮文字

       
        }
    }

   
    private void OnClickClaimReward()
    {

        GameObject toastObj = Instantiate(floatPrefab, floatPoint);
        toastObj.transform.SetParent(floatPoint, false);
        TipToast toast = toastObj.GetComponent<TipToast>();

        toast.ShowTip("领取成功!");

        //先缓存当前选中任务ID、原索引
        int finishTaskId = int.Parse(currentTaskSO.taskID);
        List<TaskDetails> taskList = taskListData.TaskDetailsList;
        int deleteIndex = taskList.FindIndex(t => t.taskID == finishTaskId);

       

        //发放奖励
        foreach (var reward in currentTaskSO.rewardList)
        {
            switch (reward.rewardType)
            {
                case RewardType.Gold:
                    PlayerCurrency.Instance.AddGold(reward.goldCount);
                    
                    break;
                case RewardType.Weapon:
                    // 武器发放逻辑
                    GameManager.Instance.WeaponReward(reward.itemTableId, reward.itemCount);
                    break;
                case RewardType.Food:
                    // 食物发放逻辑
                    GameManager.Instance.FoodReward(reward.itemTableId, reward.itemCount);
                    break;
            }
        }

        //清除追踪标记
        TaskTrackManager.Instance.ClearAllTrackMark();

        if(currentTaskSO.taskType == TaskType.exterminate)
        GameManager.Instance.ClearTaskKillRecord(currentTaskSO.enemyGroups);

        //从任务总列表删除已完成任务
        if (deleteIndex != -1)
        {
            taskList.RemoveAt(deleteIndex);
        }

        //计算删除后要自动选中的任务索引
        int targetIndex = -1;
        if (taskList.Count == 0)
        {
            // 列表空，无任务可选
            targetIndex = -1;
        }
        else if (deleteIndex < taskList.Count)
        {
            // 后面还有任务，选当前删除位置的下一条（原deleteIndex变成新列表同位置）
            targetIndex = deleteIndex;
        }
        else
        {
            // 删除的是最后一条，选列表最后一个（上一条）
            targetIndex = taskList.Count - 1;
        }

        //刷新列表UI并自动选中目标任务
        RefreshTaskListScroll();
        if (targetIndex >= 0)
        {
            TaskDetails nextTask = taskList[targetIndex] ;
            RefreshDetail(nextTask);
        }
        else
        {
            //taskListData.TaskDetailsList.Clear();
            RefreshTaskListScroll();
        }
    }

    

    private void RefreshTrackBtnState()
    {
        if (currentTaskSO == null)
            return;
        bool isTrackThisTask = TaskTrackManager.Instance.IsTrackingTask(currentTaskSO.taskID);
        UITrackBtn.GetChild(0).GetComponent<Text>().text = isTrackThisTask ? "取消任务" : "追踪任务";
    }

}
