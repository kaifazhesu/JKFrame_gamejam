using System.Collections.Generic;
using UnityEngine;

public class PoolManager : ManagerBase<PoolManager> {

    public GameObject poolroot;

    private Dictionary<string, GameObjectPoolData> GameObj_pooldic;
    private Dictionary<string, ObjectPoolData> obj_pooldic;

    public override void init()
    {
        base.init();
        GameObj_pooldic = new Dictionary<string, GameObjectPoolData>();
        obj_pooldic=new Dictionary<string, ObjectPoolData>();
    }

    public T GetpoolGameobj_Component<T>(GameObject prefb,Transform parent=null) where T : UnityEngine.Object {
        GameObject obj = GetGamepoolGameobj(prefb, parent);
        return obj.GetComponent<T>();
    }

    public GameObject GetGamepoolGameobj(GameObject prefb,Transform parent=null) {
        GameObject obj = null;
        if (CheckpoolGameobj(prefb.name))
        {
            obj = GameObj_pooldic[prefb.name].GetObj(parent);
        }
        else {
            obj = Instantiate<GameObject>(prefb, parent);
            obj.name = prefb.name;
        }


        return obj;

    }

    public T GetpoolObj<T>() where T : class, new() {
        T obj = null;
        string objname = typeof(T).FullName;
        if (Checkpoolobj(objname))
        {
            obj = (T)obj_pooldic[objname].GetObj();
        }
        else {


            obj = new T();
        }

        return obj;
    }

    public void PushpoolObj<T>(T obj) where T : class, new() { 
        string objname = typeof(T).FullName;
        if (obj_pooldic.ContainsKey(objname))
        {
            obj_pooldic[objname].PushObj(obj);
        }
        else {
            obj_pooldic.Add(objname, new ObjectPoolData(obj));
        }
    }

    public void PushpoolGameObj(GameObject obj) {
        if (GameObj_pooldic.ContainsKey(obj.name))
        {
            GameObj_pooldic[obj.name].PushObj(obj);
        }
        else {
            GameObj_pooldic.Add(obj.name, new GameObjectPoolData(obj, poolroot));
        }
    }


    public bool CheckpoolGameobj(string prefb_name) { 
    
        return GameObj_pooldic.ContainsKey(prefb_name) && GameObj_pooldic[prefb_name].GetObjCount() > 0;
    }

    public bool Checkpoolobj(string objname) { 
    
        return obj_pooldic.ContainsKey(objname)&& obj_pooldic[objname].GetObjCount()>0;
    }

    public void Clear(bool cleargameobj=true,bool clearobj=true) {
        if (clearobj)
            obj_pooldic.Clear();
        if (cleargameobj) {
            for (int i = 0; i < poolroot.transform.childCount; ++i) {
                Destroy(poolroot.transform.GetChild(i));
            }
            GameObj_pooldic.Clear();
        }
    }

    public void ClearObj() {

        Clear(false, true);
    }

    public void ClearGameObj() {

        Clear(true, false);
    }

    public void ClearGameObj_name(string name) {
        Destroy(poolroot.transform.Find(name));
        GameObj_pooldic.Remove(name);
    }
    public void ClearGameObj_obj(GameObject obj) {
        ClearGameObj_name(obj.name);
    }

    public void ClearObj<T>() where T : class, new() {
        string name = typeof(T).FullName;
        obj_pooldic.Remove(name);
    }




}