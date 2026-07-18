using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class LocalizationManager : ManagerBase<LocalizationManager>
{
    public LocalizationSetting localizationSetting;
    [SerializeField]
    [OnValueChanged("UpdateLanguage")]
    private LanguageType currentLanguageType;

    public LanguageType CurrentLanguageType {

        get => currentLanguageType;
        set {
            currentLanguageType=value;
            UpdateLanguage();

        }
    }

    public T GetContent<T>(string bagName, string contentKey) where T : class, ILanguage_Content {

        return localizationSetting.GetContent<T>(bagName, contentKey, currentLanguageType);

    }
    private void UpdateLanguage() {
#if UNITY_EDITOR
        GameRoot.InitForEditor();
        //TODO UI框架
#endif
        EventManager.EventTrigger("UpdateLanguage");
    }
}
