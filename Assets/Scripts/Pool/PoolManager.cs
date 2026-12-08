using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QixiLuo.Tool.Singleton;
public class PoolManager : Singleton <PoolManager>
{
    // 键：特效预制体，值：该预制体的对象池队列
    private Dictionary<GameObject, Queue<GameObject>> _fxPoolDict = new Dictionary<GameObject, Queue<GameObject>>();
    // 所有池化对象的根节点（便于管理）
    private Transform _poolRoot;

    protected override void Awake()
    {
        base.Awake();
        _poolRoot = new GameObject("FX_Pool_Root").transform;
        DontDestroyOnLoad(_poolRoot);
    }

    /// <summary>
    /// 从对象池获取特效对象
    /// </summary>
    public GameObject GetFX(GameObject prefab, Vector3 position, Quaternion rotation, Vector3 scale)
    {
        // 1. 若该预制体无池，创建新池
        if (!_fxPoolDict.ContainsKey(prefab))
        {
            _fxPoolDict[prefab] = new Queue<GameObject>();
        }

        GameObject fxObj;
        // 2. 池为空则新建，否则复用
        if (_fxPoolDict[prefab].Count == 0)
        {
            fxObj = Instantiate(prefab, _poolRoot);
            // 给特效对象挂载回收组件
            fxObj.AddComponent<FXPoolRecycle>();
        }
        else
        {
            fxObj = _fxPoolDict[prefab].Dequeue();

            fxObj.SetActive(true);
        }

        // 3. 设置特效对象的位置/旋转/缩放
        fxObj.transform.position = position;
        fxObj.transform.rotation = rotation;
        fxObj.transform.localScale = scale;

        return fxObj;
    }

    /// <summary>
    /// 回收特效对象到池
    /// </summary>
    public void RecycleFX(GameObject prefab, GameObject fxObj)
    {
        if (!_fxPoolDict.ContainsKey(prefab)) return;

        fxObj.SetActive(false);
        fxObj.transform.SetParent(_poolRoot);
        _fxPoolDict[prefab].Enqueue(fxObj);
    }

    //场景切换时调用
    public void PoolClear()
    {
        _fxPoolDict.Clear();
    }


}
