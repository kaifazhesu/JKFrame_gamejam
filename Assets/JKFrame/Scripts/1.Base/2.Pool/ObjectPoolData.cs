using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjectPoolData
{


    private Queue<object> poolQueue;


    public  ObjectPoolData(object obj) { 
        poolQueue = new Queue<object>();
        poolQueue.Enqueue(obj);
    }
    public void PushObj(object obj)
    {
        poolQueue.Enqueue(obj);
    }

    public object GetObj()
    {
        return poolQueue.Dequeue();
    }

    public int GetObjCount()
    {

        return poolQueue.Count;
    }

}
