using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyUniqueId;

    private void OnDestroy()
    {
        GameManager.Instance.AddEnemyKill(enemyUniqueId);
    }
}