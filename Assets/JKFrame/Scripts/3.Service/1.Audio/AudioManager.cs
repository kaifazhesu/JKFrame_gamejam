using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Rendering;
using UnityEngine.Events;
using System;
public class AudioManager : ManagerBase<AudioManager>
{
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private GameObject prefab_AudioPlay;

    private Transform audioPlayRoot;

    List<AudioSource> audioPlayList=new List<AudioSource>();
    #region 音量、播放控制
    [SerializeField]
    [Range(0,1)]
    [OnValueChanged("UpdateGlobalVolume")]
    private float globalVolume;
    public float GlobalVolume
    {

        get => globalVolume;
        set {

            if (globalVolume == value)
                return;

            globalVolume = value;
            UpdateGlobalVolume();
        }
    }


    [SerializeField]
    [Range(0, 1)]
    [OnValueChanged("UpdateBGVolume")]
    private float bgVolume;
    public float BGVolume
    {

        get => bgVolume;
        set {

            if (bgVolume == value)
                return;
            bgVolume = value;
            UpdateBGVolume();


        }
    }


    [SerializeField]
    [Range(0, 1)]
    [OnValueChanged("UpdateEffectiveVolume")]
    private float effectiveVolume;
    public float EffectiveVolume
    {

        get => effectiveVolume;
        set {

            if (effectiveVolume == value)
                return;

            effectiveVolume = value;
            UpdateEffectiveVolume();
        }
    }

    [SerializeField]
    [OnValueChanged("UpdateMute")]
    private bool isMute = false;

    public bool IsMute {

        get => isMute;
        set {
            if (isMute == value)
                return;
            isMute = value;
            UpdateMute();
        }
    
    }


    [SerializeField]
    [OnValueChanged("UpdateisLoop")]
    private bool isLoop = false;

    public bool IsLoop
    {

        get => isLoop;
        set {

            if (isLoop == value)
                return;
            isLoop = value;
            UpdateisLoop();
        }

    }


    [SerializeField]
    [OnValueChanged("UpdateisPause")]
    private bool isPause = false;

    public bool IsPause
    {

        get => isPause;
        set
        {

            if (IsPause == value)
                return;
            IsPause = value;
            UpdateisPause();
        }

    }


    private void UpdateGlobalVolume() {
        UpdateBGVolume();
        UpdateEffectiveVolume();
    }

    private void UpdateBGVolume() {
        audioSource.volume = globalVolume * bgVolume;
    }

    private void UpdateEffectiveVolume() {

        //倒序遍历查看是否，有特效播放器已经销毁
        for (int i = audioPlayList.Count - 1; i >= 0; --i) {

            if (audioPlayList[i] == null)
                audioPlayList.RemoveAt(i);
            else { 
            
            }
        
        }
    }

    private void SetEffectAudioPlay(AudioSource audioSource,float spatial=-1) {

        audioSource.mute = isMute;
        audioSource.volume=globalVolume * effectiveVolume;

        if (spatial != -1)
            audioSource.spatialBlend = spatial;
        if (isPause)
            audioSource.Pause();
        else
            audioSource.UnPause();

    
    }


    private void UpdateMute() {
        audioSource.mute = isMute;
    }

    private void UpdateisLoop() {
        audioSource.loop= isLoop;
    }

    private void UpdateisPause() {
        if (isPause)
        {

            audioSource.Pause();
        }
        else {

            audioSource.UnPause();
        }
    }

    #endregion

    #region 背景音乐的控制
    public override void init()
    {
        base.init();
        UpdateGlobalVolume();
    }
    public void PlayBGAudio(AudioClip clip, bool loop = true, float volume = -1) {

        audioSource.clip = clip;
        IsLoop = loop;
        if (volume != -1)
            BGVolume = volume;

        audioSource.Play();

    }

    public void PlayBGAudio(string clip_path, bool loop = true, float volume = -1) { 
    
        AudioClip clip=ResManager.Instace.LoadAsset<AudioClip>(clip_path);
        PlayBGAudio(clip, loop, volume);
    }
    #endregion

    #region 特效音乐控制

    private AudioSource GetAudioPlay(bool is3D = true) {

        if (audioPlayRoot==null)
        {
            audioPlayRoot = new GameObject("AudioPlayRoot").transform;
        }

        AudioSource audioSource = PoolManager.Instace.GetpoolGameobj_Component<AudioSource>(prefab_AudioPlay, audioPlayRoot);
        SetEffectAudioPlay(audioSource, is3D ? 1f : 0f);
        audioPlayList.Add(audioSource);
        return audioSource;


    }


    private void RecycleAudioPlay(AudioSource audioSource, AudioClip clip, UnityAction actin, float callBackTime) {

        StartCoroutine(DoRecycleAudioPlay(audioSource, clip, actin, callBackTime));

    }

    private IEnumerator DoRecycleAudioPlay(AudioSource audioSource, AudioClip clip, UnityAction action, float callBackTime) { 
    
        yield return new WaitForSeconds(clip.length);
        if (audioSource != null) {

            audioSource.JKGameObjectPushPool();
            yield return new WaitForSeconds(callBackTime);
            action?.Invoke();

        }

    }


    public void PlayOneShot(AudioClip clip, Component com, float volumeScale = 1, bool is3d = true, UnityAction action = null, float callBackTime = 0) {

        AudioSource audioSource = GetAudioPlay(is3d);
        audioSource.clip = clip;
        audioSource.transform.SetParent(com.gameObject.transform);
        audioSource.transform.localPosition = Vector3.zero;
        audioSource.volume *= volumeScale;
        RecycleAudioPlay(audioSource, clip, action, callBackTime);
    }


    public void PlayOneShot(AudioClip clip, Vector3 position, float volumeScale = 1, bool is3d = true, UnityAction action = null, float callBackTime = 0)
    {

        AudioSource audioSource = GetAudioPlay(is3d);
        audioSource.clip = clip;
        audioSource.transform.position= position;
        audioSource.volume *= volumeScale;
        RecycleAudioPlay(audioSource, clip, action, callBackTime);
    }

    #endregion
}
