using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConfigManager : ManagerBase<ConfigManager>
{
    [SerializeField]
    private ConfigSetting configSetting;

    /// <summary>
    /// 获得配置
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="configTypeName"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    public T GetConfig<T>(string configTypeName, int id) where T : ConfigBase { 
    
        return configSetting.GetConfig<T>(configTypeName, id);
    }
}
