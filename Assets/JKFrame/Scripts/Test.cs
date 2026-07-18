using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    public Text text;
    void Start()
    {
        UpdateLanguage();
        EventManager.AddEventListene("UpdateLanguage", UpdateLanguage);
 
    }

    private void UpdateLanguage() {

       

        text.JKLocalSet("玩家", "HeroName");
    }


}
