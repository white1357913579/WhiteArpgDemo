using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "HitFXConfig", menuName = "SO/Combat/HitFXConfig")]
public class HitFXConfig : ScriptableObject
{
    [SerializeField] private GameObject[] hitFxList;

    [SerializeField] private AudioClip[] hitSFxList;

    public GameObject TryGetOneFXObj()
    {
        return hitFxList[Random.Range(0, hitFxList.Length)];
    }

    public AudioClip TryGetOneSFXClip()
    {
        return hitSFxList[Random.Range(0, hitFxList.Length)];
    }
}
