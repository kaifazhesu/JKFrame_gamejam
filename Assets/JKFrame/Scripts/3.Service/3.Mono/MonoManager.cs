using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonoManager : ManagerBase<MonoManager>
{
    private Action updateEvent;
    private Action LateupdateEvent;
    private Action FixedupdateEvent;

    public void AddUpdateListener(Action action) {
        updateEvent += action;
    }

    public void RemoveUpdateListener(Action action) {
        updateEvent-=action;
    }

    public void AddLateUpdateListener(Action action)
    {
        LateupdateEvent += action;
    }

    public void RemoveLateUpdateListener(Action action)
    {
        LateupdateEvent -= action;
    }

    public void AddFixedUpdateListener(Action action)
    {
        FixedupdateEvent += action;
    }

    public void RemoveFixedUpdateListener(Action action)
    {
        FixedupdateEvent -= action;
    }

    private void Update() {
        
        updateEvent?.Invoke();
    }

    private void LateUpdate() {

        LateupdateEvent?.Invoke();
    }

    private void FixedUpdate() {

        FixedupdateEvent?.Invoke();


    }



}
