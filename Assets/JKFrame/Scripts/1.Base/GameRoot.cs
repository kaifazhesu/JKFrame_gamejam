using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameRoot : SingletonMono<GameRoot>
{
    [SerializeField]
    private GameSetting gameSetting;
    public GameSetting GameSetting { get { return gameSetting; } }
    protected override void Awake()
    {
        if (Instance != null) { 
        
            Destroy(Instance);
            return;
        }

        base.Awake();
        DontDestroyOnLoad(gameObject);
        InitManager();
    }

    private void InitManager() {
        ManagerBase[] managers= GetComponents<ManagerBase>();
        for (int i = 0; i < managers.Length; i++)
        {
            managers[i].init();
        }
    }

#if UNITY_EDITOR
    [InitializeOnLoadMethod]///Unity 编辑器启动时。脚本重新编译完成后。
    public static void InitForEditor() {

        if (Instance == null&& GameObject.Find("GameRoot")!=null) {

            Instance = GameObject.Find("GameRoot").GetComponent<GameRoot>();
            Instance.InitManager();
            Instance.GameSetting.InitForEditor();
            //清空事件
            EventManager.Clear();
        }


    }
#endif
}
