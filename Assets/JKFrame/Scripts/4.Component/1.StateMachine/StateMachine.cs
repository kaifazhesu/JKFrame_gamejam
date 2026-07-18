using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStateMachineOwner { 
}
[Pool]
public class StateMachine 
{
    public int CurrStateType { get; private set; } = -1;

    private StateBase currStateObj;

    private IStateMachineOwner Owner;

    private Dictionary<int,StateBase> stateDic=new Dictionary<int, StateBase>();

    public void Init(IStateMachineOwner onwer) { 
        
        this.Owner = onwer;
    }
    public bool Change<T>(int newStateType, bool reCurrstate = false) where T : StateBase, new() {
        if (newStateType == CurrStateType && !reCurrstate)
            return false;

        if (CurrStateType != -1) {
            currStateObj.Exit();
        }

        CurrStateType = newStateType;
        currStateObj = GetState<T>(newStateType);
        currStateObj.Enter();

        return true;
    
    }


    private StateBase GetState<T>(int newStateType) where T : StateBase, new() { 
    
        if(stateDic.ContainsKey(newStateType))
            return stateDic[newStateType];
        StateBase state = ResManager.Instace.Load<T>();
        state.Init(Owner, newStateType, this);
        stateDic.Add(newStateType, state);
        return state;
    
    }

    public void Stop() {

        currStateObj.Exit();
        CurrStateType = -1;
        currStateObj=null;
        var enumerator = stateDic.GetEnumerator();
        while (enumerator.MoveNext()) {

            enumerator.Current.Value.UnInit();//释放引用
        }

    }


    public void Destroy() {

        Stop();
        UnInit();
    }

    public void UnInit() { 
    
        stateDic.Clear();
        stateDic = null;
        currStateObj = null;
        CurrStateType = -1;
    
    }

}
