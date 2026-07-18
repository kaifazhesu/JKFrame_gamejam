
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
[CreateAssetMenu(fileName = "GameSetting", menuName = "JKFrame/GameSetting")]
public class GameSetting:ConfigBase {
    [LabelText("对象池设置")]
    [DictionaryDrawerSettings(KeyLabel ="类型",ValueLabel ="皆可缓存")]
    public Dictionary<Type, bool> wantCacheDic=new Dictionary<Type, bool>();
    public Dictionary<Type, bool> WantCacheDic { get { return wantCacheDic; } }


    // [LabelText("UI窗口设置")]
    // [DictionaryDrawerSettings(KeyLabel = "类型", ValueLabel = "UI窗口数据")]
    // public Dictionary<Type, UIElement> UIElementDic = new Dictionary<Type, UIElement>();
    //只有在 Unity 编辑器环境下，才编译和执行其内部的代码。
#if UNITY_EDITOR


    [Button(Name ="初始化游戏配置",ButtonHeight =50)]
    [GUIColor(0,1,0)]

    public  void InitForEditor() {

        PoolAttributeOnEditor();
    }

    private void PoolAttributeOnEditor() {

        wantCacheDic.Clear();

        System.Reflection.Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();

        foreach (System.Reflection.Assembly assembly in asms)
        {
            Type[] types=assembly.GetTypes();
            foreach (Type type in types)
            {   
                PoolAttribute poolAttribute = type.GetCustomAttribute<PoolAttribute>();
                if (poolAttribute != null)
                    wantCacheDic.Add(type, true);
            }
        }
    }

    // private void UIElementAttributeOnEditor()
    // {

    //     UIElementDic.Clear();

    //     System.Reflection.Assembly[] asms = AppDomain.CurrentDomain.GetAssemblies();

    //     Type baseType=typeof(UI_WindowBase);

    //     foreach (System.Reflection.Assembly assembly in asms)
    //     {
    //         Type[] types = assembly.GetTypes();
    //         foreach (Type type in types)
    //         {
    //             if (baseType.IsAssignableFrom(type) && !type.IsAbstract) {

    //                 UIElementAttribute uIElementAttribute= type.GetCustomAttribute<UIElementAttribute>();
    //                 if (uIElementAttribute != null) {

    //                     UIElement tmp = new UIElement(uIElementAttribute.isCache, Resources.Load<GameObject>(uIElementAttribute.prefab), uIElementAttribute.layerNum);
    //                 }
                        
    //             }
    //         }
    //     }
    // }

#endif
}