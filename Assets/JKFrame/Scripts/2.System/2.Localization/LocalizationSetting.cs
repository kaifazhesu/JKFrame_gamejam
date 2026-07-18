using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System;
using UnityEngine.Video;



public interface ILanguage_Content { 


}

public enum LanguageType { 

    Chinese =0,
    English=1
}

[Serializable]
public class L_Text:ILanguage_Content {

    public string content;
}

[Serializable]
public class L_Image : ILanguage_Content
{

    public Sprite content;
}

[Serializable]
public class L_Audio : ILanguage_Content
{

    public AudioClip content;
}

[Serializable]
public class L_Video : ILanguage_Content
{

    public VideoClip content;
}



/// <summary>
/// 某一个语言下对应的特定类型的资源
/// 语言数据，一个图片，不同语言下，不同的Sprite
/// </summary>
[Serializable]
public class LocalizationModel {
    [DictionaryDrawerSettings(DisplayMode = DictionaryDisplayOptions.OneLine, KeyLabel = "语言类型", ValueLabel = "资源值")]
    public Dictionary<LanguageType, ILanguage_Content> contentdic=new Dictionary<LanguageType, ILanguage_Content>() {

        { LanguageType.English,new L_Text()},
        { LanguageType.Chinese,new L_Text()}

    };
}

[CreateAssetMenu(fileName ="本地化",menuName ="JKFrame/本地化配置")]
public class LocalizationSetting : ConfigBase
{
    /// <summary>
    /// 包：UI还是玩家。。。敌人的配置之类
    /// <包名称<内容名称，具体的值>>
    /// </summary>
    [SerializeField]
    [DictionaryDrawerSettings(DisplayMode =DictionaryDisplayOptions.OneLine,KeyLabel ="数据包",ValueLabel ="该包下所有资源的语言数据")]
    private Dictionary<string, Dictionary<string, LocalizationModel>> dataBag;

    /// <summary>
    /// 获取本地化资源
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="bagName"></param>
    /// <param name="contentKey"></param>
    /// <param name="language"></param>
    /// <returns></returns>
    public T GetContent<T>(string bagName, string contentKey, LanguageType language) where T : class,ILanguage_Content {

        return dataBag[bagName][contentKey].contentdic[language] as T;

    }
}
