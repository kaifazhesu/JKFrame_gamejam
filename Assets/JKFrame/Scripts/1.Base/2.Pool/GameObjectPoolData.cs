using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameObjectPoolData
{
    private GameObject fatherobj;

    private Queue<GameObject> poolQueue;

    public GameObjectPoolData(GameObject obj,GameObject poolRootObj) {

        fatherobj = new GameObject();
        fatherobj.transform.SetParent(poolRootObj.transform);
        fatherobj.name= obj.name;
        PushObj(obj);
    }

    public void PushObj(GameObject obj) { 
        poolQueue.Enqueue(obj);
        obj.transform.SetParent(fatherobj.transform);
        obj.SetActive(false);

    }

    public GameObject GetObj(Transform parent=null) { 
        GameObject obj=poolQueue.Dequeue();
        obj.SetActive(true);

        if(parent == null) 
        SceneManager.MoveGameObjectToScene(obj, SceneManager.GetActiveScene());

        obj.transform.SetParent(parent);


        return obj;

    }

    public int GetObjCount() { 
    
    return poolQueue.Count;
    }
  
}
