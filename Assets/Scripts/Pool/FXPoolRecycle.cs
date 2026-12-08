using System.Collections;
using UnityEngine;

public class FXPoolRecycle : MonoBehaviour
{
    
    private GameObject _prefab; // 记录预制体（用于回收时匹配池）

    public float Duration = 0.5f;

    private void Awake()
    {
        
        // 从实例名称中提取预制体（需保证实例命名规则：预制体名 + (Clone)）
        _prefab = Resources.Load<GameObject>(gameObject.name.Replace("(Clone)", ""));

        if (_prefab == null)
        {
            Debug.LogError($"特效预制体 {gameObject.name} 未找到，请检查Resources路径！");
        }
    }

    private void OnEnable()
    {
        StartCoroutine(RecycleSelf());
    }

    private IEnumerator RecycleSelf()
    {
        float timer = Duration;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            yield return null;
        }
        // 回收至对象池（而非销毁）
        PoolManager.MainInstance.RecycleFX(_prefab, gameObject);
    }
}