using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MySceneManager
{
    public static void LoadScene(string sceneName,Action action=null) {
        SceneManager.LoadScene(sceneName);
        action?.Invoke();
    
    }


    public static void LoadSceneAsysc(string sceneName, Action action = null) { 
    
        MonoManager.Instace.StartCoroutine(DoLoadSceneAsysc(sceneName,action));
    }

    private static IEnumerator DoLoadSceneAsysc(string sceneName, Action action = null) 
    {
      AsyncOperation op=  SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) {
            EventManager.EventTrigger<float>("LoadingScenesProcess", op.progress);
            yield return op.progress;
        }
        EventManager.EventTrigger<float>("LoadingScenesProcess", 1f);
        action?.Invoke();

    }
}
