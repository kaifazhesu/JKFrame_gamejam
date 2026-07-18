
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Z事件系统管理器
/// </summary>
public static class EventManager 
{

    #region 内部接口、内部类

    private interface IEventinfo {

        void Destroy();
    };


    private class EventInfo : IEventinfo
    {

        public Action action;

        public void Init(Action action)
        {

            this.action = action;
        }

        public void Destroy() {

            action = null;
            this.JKObjectPushPool();
        }

    }

    private class EventInfo<T> : IEventinfo
    {

        public Action<T> action;

        public void Init(Action<T> action)
        {

            this.action = action;
        }

        public void Destroy()
        {

            action = null;
            this.JKObjectPushPool();
        }

    }

    private class EventInfo<T, K> : IEventinfo
    {

        public Action<T, K> action;

        public void Init(Action<T, K> action)
        {

            this.action = action;
        }

        public void Destroy()
        {

            action = null;
            this.JKObjectPushPool();
        }

    }

    private class EventInfo<T, K, L> : IEventinfo
    {

        public Action<T, K, L> action;

        public void Init(Action<T, K, L> action)
        {

            this.action = action;
        }

        public void Destroy()
        {

            action = null;
            this.JKObjectPushPool();
        }

    }
    #endregion

    private static Dictionary<string, IEventinfo> eventInfoDic=new Dictionary<string, IEventinfo>();


    #region 订阅事件的接口

    public static void AddEventListene(string event_name, Action action)
    {
        if (eventInfoDic.ContainsKey(event_name))
        {
            (eventInfoDic[event_name] as EventInfo).action += action;
        }
        else
        {
            EventInfo tmp = PoolManager.Instace.GetpoolObj<EventInfo>();
            tmp.Init(action);
            eventInfoDic.Add(event_name, tmp);
        }
    }

    public static void AddEventListener<T>(string event_name, Action<T> action) {
        if (eventInfoDic.ContainsKey(event_name))
        {
            (eventInfoDic[event_name] as EventInfo<T>).action += action;
        }
        else {
            EventInfo<T> tmp = PoolManager.Instace.GetpoolObj<EventInfo<T>>();
            tmp.Init(action);
            eventInfoDic.Add(event_name, tmp);
        }
    }

    public static void AddEventListener<T,K>(string event_name, Action<T,K> action)
    {
        if (eventInfoDic.ContainsKey(event_name))
        {
            (eventInfoDic[event_name] as EventInfo<T, K>).action += action;
        }
        else
        {
            EventInfo<T, K> tmp = PoolManager.Instace.GetpoolObj<EventInfo<T, K>>();
            tmp.Init(action);
            eventInfoDic.Add(event_name, tmp);
        }
    }

    public static void AddEventListener<T, K,L>(string event_name, Action<T, K, L> action)
    {
        if (eventInfoDic.ContainsKey(event_name))
        {
            (eventInfoDic[event_name] as EventInfo<T, K, L>).action += action;
        }
        else
        {
            EventInfo<T, K, L> tmp = PoolManager.Instace.GetpoolObj<EventInfo<T, K, L>>();
            tmp.Init(action);
            eventInfoDic.Add(event_name, tmp);
        }
    }
    #endregion

    #region 触发事件
    public static void EventTrigger(string event_name) {
        if (eventInfoDic.ContainsKey(event_name))
            (eventInfoDic[event_name] as EventInfo).action?.Invoke();
    }

    public static void EventTrigger<T>(string event_name,T arg1)
    {
        if (eventInfoDic.ContainsKey(event_name))
            (eventInfoDic[event_name] as EventInfo<T>).action?.Invoke(arg1);
    }

    public static void EventTrigger<T,K>(string event_name,T arg1,K arg2)
    {
        if (eventInfoDic.ContainsKey(event_name))
            (eventInfoDic[event_name] as EventInfo<T, K>).action?.Invoke(arg1,arg2);
    }
    public static void EventTrigger<T,K,L>(string event_name,T arg1,K arg2,L arg3)
    {
        if (eventInfoDic.ContainsKey(event_name))
            (eventInfoDic[event_name] as EventInfo<T, K, L>).action?.Invoke(arg1,arg2,arg3);
    }
    #endregion

    #region 取消订阅、移除某个事件、清除所有事件
    public static void RemoveEventListener(string event_name,Action action) {
        if (eventInfoDic.ContainsKey(event_name)) {

            (eventInfoDic[event_name] as EventInfo).action -= action;

        }
    }
    public static void RemoveEventListener<T>(string event_name, Action<T> action)
    {
        if (eventInfoDic.ContainsKey(event_name))
        {

            (eventInfoDic[event_name] as EventInfo<T>).action -= action;

        }
    }

    public static void RemoveEventListener<T,J>(string event_name, Action<T, J> action)
    {
        if (eventInfoDic.ContainsKey(event_name))
        {

            (eventInfoDic[event_name] as EventInfo<T, J>).action -= action;

        }
    }

    public static void RemoveEventListener<T, J,L>(string event_name, Action<T, J, L> action)
    {
        if (eventInfoDic.ContainsKey(event_name))
        {

            (eventInfoDic[event_name] as EventInfo<T, J, L>).action -= action;

        }
    }

    public static void RemoveEvent(string event_name) { 
    
        if(eventInfoDic.ContainsKey(event_name))
            eventInfoDic[event_name].Destroy();
        eventInfoDic.Remove(event_name);

    }


    public static void Clear() { 
    
        foreach(var value in eventInfoDic.Values)
            value.Destroy();
        eventInfoDic.Clear();

    }
    #endregion


}



