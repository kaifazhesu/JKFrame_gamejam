using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingletonMono<T> : MonoBehaviour where T: SingletonMono<T>
{
    private static T instance;
    public static T Instance
    {
        get {
            return instance;
        }
        set { 
        
            instance = value;
        }
    }
    protected virtual void Awake() {
            instance = this as T;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
