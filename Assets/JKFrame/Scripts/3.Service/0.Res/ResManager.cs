using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor.Experimental.SceneManagement;

public class ResManager : ManagerBase<ResManager> {
    private Dictionary<Type, bool> wantCacheDic;


    public override void init()
    {
        base.init();
        wantCacheDic = GameRoot.Instance.GameSetting.WantCacheDic;
    }


    public T LoadAsset<T>(string path) where T : UnityEngine.Object { 
    
        return Resources.Load<T>(path);
    }

    public bool CheckCache(Type type) { 
    
    return wantCacheDic.ContainsKey(type);
    }

    public GameObject GetPrefab(string path) {

        GameObject prefb = Resources.Load<GameObject>(path);
        if (prefb == null) {
            throw new Exception("预制体路径有错误，没找到预制体");
        }
        return prefb;
    
    }

    public GameObject InstantiateForPrefab(string path, Transform parent) {

        return InstantiateForPrefab(GetPrefab(path), parent);


    }

    public GameObject InstantiateForPrefab(GameObject prefab, Transform parent) {
        GameObject go = GameObject.Instantiate<GameObject>(prefab, parent);
        go.name = prefab.name;
        return go;
    }


    public T Load<T>() where T : class, new() {
        T obj=null;
        if (CheckCache(typeof(T)))
        {
            obj = PoolManager.Instace.GetpoolObj<T>();
        }
        else { 
            obj= new T();
        }


        return obj;
    
    }

    public T Load<T>(string path, Transform parent = null) where T : Component {

        if (CheckCache(typeof(T)))
        {

            return PoolManager.Instace.GetpoolGameobj_Component<T>(GetPrefab(path), parent);
        }
        else {
            return InstantiateForPrefab(path, parent).GetComponent<T>();
        }
    
    }

    //异步方法
    public void LoadAssetAsync<T>(string path, Action<T> callBack) where T : UnityEngine.Object {

        StartCoroutine(DoLoadAssetAsync<T>(path, callBack));
    }

    IEnumerator DoLoadAssetAsync<T>(string path, Action<T> callBack) where T : UnityEngine.Object {
        ResourceRequest request = Resources.LoadAsync<T>(path);
        yield return request;
        callBack?.Invoke(request.asset as T);
    }


    public void LoadGameObjectAsync<T>(string path, Action<T> callBack = null, Transform parent=null)where T : UnityEngine.Object {
        string[] splits = path.Split('/');
        string prefabsname = splits[splits.Length - 1];
        if (CheckCache(typeof(T)))
        {
            if (PoolManager.Instace.CheckpoolGameobj(prefabsname)) {
                T component=PoolManager.Instace.GetpoolGameobj_Component<T>(GetPrefab(path), parent);
                callBack?.Invoke(component);
            }
            else {
                StartCoroutine(DoLoadGameObjectAsync<T>(prefabsname,path, callBack, parent));
            }
        }
        else {
            StartCoroutine(DoLoadGameObjectAsync<T>(prefabsname, path, callBack, parent));
        }
    }

    IEnumerator DoLoadGameObjectAsync<T>(string prefabsname, string path, Action<T> callBack = null, Transform parent = null) where T : UnityEngine.Object { 
    
        ResourceRequest request= Resources.LoadAsync<GameObject>(path);
        yield return request;
        GameObject obj = InstantiateForPrefab(request.asset as GameObject, parent);
        obj.name = prefabsname;
        callBack?.Invoke(obj.GetComponent<T>());
    }
}
