using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectBase : MonoBehaviour
{
    public float Duration;

    private void Awake()
    {
        StartCoroutine(IE_DestroySelf());
    }

    IEnumerator IE_DestroySelf()
    {
        while(Duration > 0)
        {
            yield return null;

            Duration -= Time.deltaTime;
        }

        Destroy(gameObject);
    }
}
