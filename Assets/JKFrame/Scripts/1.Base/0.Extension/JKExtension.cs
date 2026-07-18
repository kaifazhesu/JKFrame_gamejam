using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections;
public static class JKExtension 
{


    #region 通用
    public static T GetAttribute<T>(this object obj) where T : Attribute
    {

        return obj.GetType().GetCustomAttribute<T>();
    }

    public static T GetAttribute<T>(this object obj, Type type) where T : Attribute
    {

        return type.GetCustomAttribute<T>();
    }

    public static bool ArrayEquals(this object[] objs, object[] others) {
        if (objs.GetType() != others.GetType()||objs.Length!=others.Length)
            return false;

        for (int i = 0; i < objs.Length; ++i)
            if (!objs[i].Equals(others[i]))
                return false;

        return true;
    }
    #endregion

    #region 资源管理
    public static void JKGameObjectPushPool(this GameObject go)
    {

        PoolManager.Instace.PushpoolGameObj(go);
    }
    public static void JKGameObjectPushPool(this Component com)
    {

        PoolManager.Instace.PushpoolGameObj(com.gameObject);

    }

    public static void JKObjectPushPool(this object obj)
    {

        PoolManager.Instace.PushpoolObj(obj);
    }
    #endregion

    #region 本地化
    public static void JKLocalSet(this Text text, string packName, string contentKey) {

        text.text = LocalizationManager.Instace.GetContent<L_Text>(packName, contentKey).content;
    }

    public static void JKLocalSet(this Image image, string packName, string contentKey)
    {

        image.sprite = LocalizationManager.Instace.GetContent<L_Image>(packName, contentKey).content;
    }

    public static void JKLocalSet(this AudioSource audioSource, string packName, string contentKey)
    {

        audioSource.clip = LocalizationManager.Instace.GetContent<L_Audio>(packName, contentKey).content;
    }

    public static void JKLocalSet(this VideoPlayer videoPlayer, string packName, string contentKey)
    {

        videoPlayer.clip = LocalizationManager.Instace.GetContent<L_Video>(packName, contentKey).content;
    }
    #endregion

    #region C#类的monobehaviour组件扩展如：update、协程
    public static void AddUpdate(this object obj,Action action)
    {
        MonoManager.Instace.AddUpdateListener(action);
    }

    public static void RemoveUpdate(this object obj,Action action)
    {
        MonoManager.Instace.RemoveUpdateListener(action);
    }

    public static void AddLateUpdate(this object obj, Action action)
    {
        MonoManager.Instace.AddLateUpdateListener(action);
    }

    public static void RemoveLateUpdate(this object obj, Action action)
    {
        MonoManager.Instace.RemoveLateUpdateListener(action);
    }

    public static void AddFixedUpdate(this object obj, Action action)
    {
        MonoManager.Instace.AddFixedUpdateListener(action);
    }

    public static void RemoveFixedUpdate(this object obj, Action action)
    {
        MonoManager.Instace.RemoveFixedUpdateListener(action);
    }


    public static Coroutine StartCoroutine(this object obj,IEnumerator routine)
    {

        return MonoManager.Instace.StartCoroutine(routine);

    }



    public static void StopCoroutine(this object obnj,Coroutine routine)
    {
        MonoManager.Instace.StopCoroutine(routine);

    }

    public static void StopAll_Coroutines(this object obj)
    {
        MonoManager.Instace.StopAllCoroutines();
    }
    #endregion



}
