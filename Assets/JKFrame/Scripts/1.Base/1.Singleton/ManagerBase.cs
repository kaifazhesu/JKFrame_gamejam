using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ManagerBase : MonoBehaviour
{
    public virtual void init() { 

    }
    

}
public class ManagerBase<T>:ManagerBase where T : ManagerBase<T>
{
    private static T instace;
    public static T Instace
    {
        get { 
            return instace;
        }
    }

    public override void init()
    {
        base.init();
        instace = this as T;
    }
}
