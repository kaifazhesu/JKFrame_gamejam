using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public interface IMouseEvent : IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IEndDragHandler, IDragHandler { 
}

public enum JKEventType
{
    OnMouseEnter,
    OnMouseExit,
    OnClick,
    OnClickDown,
    OnClickUp,
    OnDrag,
    OnBeginDrag,
    OnEndDrag,
    OnCollisionEnter,
    OnCollisionStay,
    OnCollisionExit,
    OnCollisionEnter2D,
    OnCollisionStay2D,
    OnCollisionExit2D,
    OnTriggerEnter,
    OnTriggerStay,
    OnTriggerExit,
    OnTriggerEnter2D,
    OnTriggerStay2D,
    OnTriggerExit2D,
}


public class JKEventListener : MonoBehaviour, IMouseEvent
{

    #region 内部类封装事件

    private class JKEventListenerEventInfo<T> {

        public Action<T, object[]> action;
        public object[] args;
        public void init(Action<T, object[]> new_action, object[] newobjs) { 
        
            action = new_action;
            args = newobjs;
        }
        public void Destroy() {

            action = null;
            args = null;
            this.JKObjectPushPool();
        }

        public void TriggerEvent(T eventData) {

            action?.Invoke(eventData, args);
        }
    
    }

    private interface IJKEventListenerEventInfos
    { 
     void RemoveAll();
    }


    private class JKEventListenerEventInfos<T> : IJKEventListenerEventInfos
    {
        private List<JKEventListenerEventInfo<T>> eventList=new List<JKEventListenerEventInfo<T>>();

        public void AddListener(Action<T, object[]> action, params object[] objs) {
            JKEventListenerEventInfo<T> info = PoolManager.Instace.GetpoolObj<JKEventListenerEventInfo<T>>();
            info.init(action, objs);
            eventList.Add(info);
        }

        public void RemoveListener(Action<T, object[]> action, bool checkArgs = false, params object[] objs) {

            for (int i = 0; i < eventList.Count; ++i) {

                if (eventList[i].action.Equals(action)) {

                    if (checkArgs && objs.Length > 0)
                    {
                        if (eventList[i].args.ArrayEquals(objs)) {
                            eventList[i].Destroy();
                            eventList.RemoveAt(i);
                        }
                    }
                    else {
                       eventList[i].Destroy();
                        eventList.RemoveAt(i);
                    }
                }
            
            }
        }

        public void RemoveAll() {

            for (int i = 0; i < eventList.Count; ++i)
                eventList[i].Destroy();

            eventList.Clear();
        }

        public void TriggerEvent(T eventData) {

            for (int i = 0; i < eventList.Count; ++i)
                eventList[i].TriggerEvent(eventData);
        }
    }

    private class JKEventTypeEnumComparer : Singleton<JKEventTypeEnumComparer>, IEqualityComparer<JKEventType>
    {
        public bool Equals(JKEventType x, JKEventType y)
        {
            return x == y;
        }

        public int GetHashCode(JKEventType obj)
        {
            return (int)obj;
        }
    }

    #endregion


    #region 外部访问
    private Dictionary<JKEventType, IJKEventListenerEventInfos> eventInfoDic = new Dictionary<JKEventType, IJKEventListenerEventInfos>(JKEventTypeEnumComparer.Instance);

    public void AddListener<T>(JKEventType eventType, Action<T, object[]> action,params object[] objs) {

        if (eventInfoDic.ContainsKey(eventType))
        {
            (eventInfoDic[eventType] as JKEventListenerEventInfos<T>).AddListener(action, objs);
        }
        else {
            JKEventListenerEventInfos<T> jKEventListenerEventInfos = PoolManager.Instace.GetpoolObj<JKEventListenerEventInfos<T>>();
            jKEventListenerEventInfos.AddListener(action, objs);
            eventInfoDic.Add(eventType, jKEventListenerEventInfos);
        }
    }

    public void RemoveListener<T>(JKEventType eventType, Action<T, object[]> action, bool checkArgs = false, params object[] objs) {

        if (!eventInfoDic.ContainsKey(eventType))
            return;
        (eventInfoDic[eventType] as JKEventListenerEventInfos<T>).RemoveListener(action, checkArgs, objs);
    }
    public void RemoveAllListener(JKEventType eventType) {

        if (eventInfoDic.ContainsKey(eventType))
            eventInfoDic[eventType].RemoveAll();
        eventInfoDic[eventType].JKObjectPushPool();
        eventInfoDic.Remove(eventType);
    }

    public void RemoveAllListener() { 
    
        foreach(IJKEventListenerEventInfos info in eventInfoDic.Values){
            info.RemoveAll();
            info.JKObjectPushPool();
        }
        eventInfoDic.Clear();
    }

    #endregion

    private void TriggerAction<T>(JKEventType eventType, T eventData) {

        if (eventInfoDic.ContainsKey(eventType))
            (eventInfoDic[eventType] as JKEventListenerEventInfos<T>).TriggerEvent(eventData);

    }

    #region 鼠标事件
    public void OnPointerEnter(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnMouseEnter, eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnMouseExit, eventData);
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnBeginDrag, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnDrag, eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnEndDrag, eventData);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnClick, eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnClickDown, eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        TriggerAction(JKEventType.OnClickUp, eventData);
    }
    #endregion

    #region 碰撞事件
    private void OnCollisionEnter(Collision collision)
    {
        TriggerAction(JKEventType.OnCollisionEnter, collision);
    }
    private void OnCollisionStay(Collision collision)
    {
        TriggerAction(JKEventType.OnCollisionStay, collision);
    }
    private void OnCollisionExit(Collision collision)
    {
        TriggerAction(JKEventType.OnCollisionExit, collision);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TriggerAction(JKEventType.OnCollisionEnter2D, collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TriggerAction(JKEventType.OnCollisionStay2D, collision);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        TriggerAction(JKEventType.OnCollisionExit2D, collision);
    }
    #endregion

    #region 触发事件
    private void OnTriggerEnter(Collider other)
    {
        TriggerAction(JKEventType.OnTriggerEnter, other);
    }
    private void OnTriggerStay(Collider other)
    {
        TriggerAction(JKEventType.OnTriggerStay, other);
    }
    private void OnTriggerExit(Collider other)
    {
        TriggerAction(JKEventType.OnTriggerExit, other);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        TriggerAction(JKEventType.OnTriggerEnter2D, collision);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        TriggerAction(JKEventType.OnTriggerStay2D, collision);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        TriggerAction(JKEventType.OnTriggerExit2D, collision);
    }


    #endregion



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
