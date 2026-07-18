using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Pool]
public class StateBase
{
    private StateMachine stateMachine;


    public virtual void Init(IStateMachineOwner owner,int stateTypw,StateMachine stateMachine) { 
        this.stateMachine = stateMachine;
    
    }
    public virtual void UnInit() {

        this.JKObjectPushPool();
    }
    public virtual void Enter() {
        this.AddUpdate(Update);
        this.AddLateUpdate(LatedUpdate);
        this.AddFixedUpdate(FixedUpdate);
    }

    public void Exit() {

        this.RemoveUpdate(Update);
        this.RemoveLateUpdate(LatedUpdate);
        this.RemoveFixedUpdate(FixedUpdate);
    }
    public virtual void Update() { }

    public virtual void FixedUpdate() { 
    }

    public virtual void LatedUpdate() { }


}
