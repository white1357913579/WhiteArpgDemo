using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TaskListCell : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
   
    public Transform taskListName;

    private TaskDetails currentTask; // 当前Cell绑定的任务数据
    // 向外抛出点击事件，携带当前任务数据
    public Action<TaskDetails> OnCellClick;
    private void Awake()
    {
        InitUIName();
    }

    private void InitUIName()
    {
        taskListName = transform.Find("TaskListName");

    }   

    public void Refresh(TaskDetails taskDetails)
    {
       
        currentTask = taskDetails; // 缓存当前任务

        taskListName.GetComponent<Text>().text = taskDetails.taskName;
        
    }



    public void OnPointerClick(PointerEventData eventData)
    {
        OnCellClick?.Invoke(currentTask);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
       
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        
    }
}
