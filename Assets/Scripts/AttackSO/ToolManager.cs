using QixiLuo.Tool.Singleton;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolManager : Singleton<ToolManager>
{
    // 音效对象池（避免频繁创建销毁）
    private List<AudioSource> _sfxPool = new List<AudioSource>();

    private GameObject _sfxPoolRoot;

    protected override void Awake()
    {
        base.Awake();
        // 创建音效池根节点
        _sfxPoolRoot = new GameObject("SFX_Pool");

        DontDestroyOnLoad(_sfxPoolRoot);
    }

    // 获取空闲的AudioSource
    private AudioSource GetFreeSFXSource()
    {
        // 先找池子里未播放的
        foreach (var source in _sfxPool)
        {
            if (!source.isPlaying)
                return source;
        }
        // 没有则创建新的
        GameObject sfxObj = new GameObject("SFX_Player_" + _sfxPool.Count);

        sfxObj.transform.SetParent(_sfxPoolRoot.transform);

        AudioSource newSource = sfxObj.AddComponent<AudioSource>();

        newSource.spatialBlend = 0;

        newSource.playOnAwake = false;

        _sfxPool.Add(newSource);

        return newSource;
    }

    public void PlayOneFX(GameObject FXObj, Vector3 position, Vector3 rotation, Vector3 scale)
    {
        if (FXObj == null) return;
        // 从对象池获取特效
        PoolManager.MainInstance.GetFX(FXObj, position, Quaternion.Euler(rotation), scale);
    }

    // 重构播放音效逻辑
    public void PlayOneSFX(AudioClip clip, float volume, float duration)
    {
        if (clip == null)
            return;

        AudioSource source = GetFreeSFXSource();

        source.volume = volume;

        source.PlayOneShot(clip);

        // 仅当需要主动停止时才加携程（避免误停）
        if (duration > 0 && duration < clip.length)
        {
            StartCoroutine(StopSFXAfterDuration(source, duration));
        }
    }

    private IEnumerator StopSFXAfterDuration(AudioSource source, float duration)
    {
        yield return new WaitForSeconds(duration);
        if (source.isPlaying)
        {
            source.Stop();
        }
    }
}