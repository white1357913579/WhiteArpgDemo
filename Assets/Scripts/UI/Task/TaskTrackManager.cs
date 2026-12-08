using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TaskTrackManager : MonoBehaviour
{
    public static TaskTrackManager Instance;

    public Player player;

    public TaskEnter taskEnterUI;
    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // 当前追踪任务ID，空=无追踪
    public string TrackingTaskID;
    // 场景标记预制体（导航箭头/图标），拖入Inspector
    public GameObject TrackMarkPrefab;

    public GameObject TrackDistance;
    // 所有生成的追踪标记，切换任务时统一销毁
    private List<GameObject> trackMarkList = new List<GameObject>();

    public List<GameObject> TrackDistanceList = new List<GameObject>();


    private void Update()
    {
        // 没有追踪任务直接返回
        if (string.IsNullOrEmpty(TrackingTaskID) || player == null)
            return;

        // 实时刷新每个距离文本
        for (int i = 0; i < TrackDistanceList.Count; i++)
        {
            GameObject distanceObj = TrackDistanceList[i] ;
            if (distanceObj == null) continue;

            // 获取目标父物体（npc/敌人transform）
            Transform target = distanceObj.transform.parent;
            if (target == null) continue;

            // 计算距离并更新文本
            float dist = Vector3.Distance(player.transform.position, target.position);
            distanceObj.GetComponent<TextMesh>().text = ((int)dist).ToString() + "m";

            taskEnterUI.UITaskDistance.GetComponent<Text>().text = ((int)dist).ToString() + "m";
        }

       

    }

    #region 对外入口：开启追踪
    public void StartTrackTask(CurrentTask_SO taskData)
    {
        if (taskData == null || string.IsNullOrEmpty(taskData.taskID))
        {
            Debug.LogWarning("无可追踪任务");
            ClearAllTrackMark();
            TrackingTaskID = "";
            return;
        }

        // 先清除上一轮标记
        ClearAllTrackMark();
        TrackingTaskID = taskData.taskID;

        if (taskEnterUI != null)
        {
            taskEnterUI.currentTaskSO = taskData;
            taskEnterUI.gameObject.SetActive(true);
        }

        // 根据任务类型生成对应追踪标记
        switch (taskData.taskType)
        {
            case TaskType.exterminate:
                TrackEnemyTarget(taskData.enemyGroups);
                break;
            case TaskType.collect:
                TrackCollectItem(taskData.collectItems);
                break;
            case TaskType.survival:
                Debug.Log("存活任务，仅UI倒计时追踪");
                // 这里可发事件给UI显示存活倒计时
                break;
            case TaskType.Default:
            default:
                Debug.Log("无追踪目标");
                TrackingTaskID = "";
                break;
        }
    }
    #endregion

    #region 细分追踪逻辑
    // 追踪敌人：生成敌人点位标记
    private void TrackEnemyTarget(List<CurrentTask_SO.EnemyGroup> enemyGroups)
    {
        foreach (var itemInfo in enemyGroups)
        {

            if (itemInfo.enemyID != null)
            {
                Transform TragetNpc = NpcFinder.GetNpcById(itemInfo.enemyID);

                SpawnTrackMark(TragetNpc.transform);
            }
        }
    }

    // 追踪收集物
    private void TrackCollectItem(List<CurrentTask_SO.CollectItem> collectItems)
    {
        foreach (var itemInfo in collectItems)
        {
         
            if (itemInfo.npcId != null)
            {
                Transform TragetNpc = NpcFinder.GetNpcById(itemInfo.npcId);

                SpawnTrackMark(TragetNpc.transform);
            }

        }
    }

    // 生成追踪悬浮标记（箭头UI）
    private void SpawnTrackMark(Transform targetTrans)
    {
        GameObject mark = Instantiate(TrackMarkPrefab, targetTrans);

        GameObject distance = Instantiate(TrackDistance, targetTrans);

        int disTance = (int)Vector3.Distance(player.transform.position, targetTrans.transform.position);

        TrackDistanceList.Add(distance);

        trackMarkList.Add(mark);
        // 标记跟随目标，悬浮在头顶
        mark.transform.localPosition = new Vector3(0, 2.5f, 0);

        distance.transform.localPosition = new Vector3(0, 2.3f, 0);
    }
    #endregion

    #region 清除追踪
    // 清空所有标记
    public void ClearAllTrackMark()
    {
        foreach (var mark in trackMarkList)
        {
            if (mark != null) Destroy(mark);
        }

        foreach (var distance in TrackDistanceList)
        {
            if (distance != null) Destroy(distance);
        }
        trackMarkList.Clear();
        TrackDistanceList.Clear();

        TrackingTaskID = "";

        if (taskEnterUI != null)
            taskEnterUI.gameObject.SetActive(false);
    }

    // 判断当前是否正在追踪某任务
    public bool IsTrackingTask(string taskId)
    {
        return TrackingTaskID == taskId;
    }
    #endregion
}
