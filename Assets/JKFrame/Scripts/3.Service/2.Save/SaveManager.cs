using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
[Serializable]
public class SaveItem {


    public int saveID { get; private set; }
    public DateTime lastSaveTime { get; private set; }

    public SaveItem(int newID,DateTime time) { 
        this.saveID = newID;
        this.lastSaveTime = time;
    }
    public SaveItem() { }

    public void UpdateTime(DateTime time) { 
    
        this.lastSaveTime=time;
    }

}
public static class SaveManager 
{
    private static BinaryFormatter binaryFormatter = new BinaryFormatter();
    //定义文件夹的名称
    private const string saveDirName = "saveData";
    private const string settingDirName = "setting";

    private static readonly string saveDirPath;
    private static readonly string settingDirPath;
    private static readonly string saveManagerDataPath;//存档管理类的存储路径
    private static Dictionary<int, Dictionary<string, object>> cache;

    [Serializable]
    private class SaveManagerData {

        public int currID = 0;
        public List<SaveItem> saveItemList=new List<SaveItem>();
    
    }
    private static SaveManagerData saveManagerData;

    static SaveManager() {

        saveDirPath = Application.persistentDataPath + "/" + saveDirName;
        settingDirPath = Application.persistentDataPath + "/" + settingDirName;
        saveManagerDataPath = saveDirPath + "/" + "saveManagerData";
        if (!Directory.Exists(saveDirPath))
            Directory.CreateDirectory(saveDirPath);
        if (!Directory.Exists(settingDirPath))
            Directory.CreateDirectory(settingDirPath);
        cache = new Dictionary<int, Dictionary<string, object>>();
        saveManagerData=new SaveManagerData();
        InitSaveManagerData();
    }
    #region 缓存机制

    private static void SetCache(int id , string file_name, object cache_obj) {

        if (cache.ContainsKey(id))
        {
            if (cache[id].ContainsKey(file_name))
            {

                cache[id][file_name] = cache_obj;
            }
            else
                cache[id].Add(file_name, cache_obj);
        }
        else {

            cache.Add(id, new Dictionary<string, object>() { {
                file_name, cache_obj
                } });
        
        }

    
    }

    private static T GetCache<T>(int id, string file_name) where T:class{

        if (cache.ContainsKey(id) && cache[id].ContainsKey(file_name))
            return cache[id][file_name] as T;

        return null;

    }

    private static void Remove_saveItem_cache(int id) {

        if (cache.ContainsKey(id))
            cache.Remove(id);
    }


    #endregion

    #region 关于对象

    //重载，对象名就是文件名

    public static void SaveObject(object saveObject, SaveItem item)
    {

        SaveObject(saveObject, item.saveID);
    }
    public static void SaveObject(object saveObject, int saveId = 0) { 
    
        string saveFilename= saveObject.GetType().Name;
        SaveObject(saveObject, saveFilename, saveId);
    }

    /// <summary>
    /// 这里还可以优化，只存缓存
    /// </summary>
    /// <param name="saveObject"></param>
    /// <param name="saveFileName"></param>
    /// <param name="saveId"></param>
    public static void SaveObject(object saveObject, string saveFileName, int saveId = 0)
    {

        string dataDictionary_path = GetSavePath(saveId, true);
        string saveFile_path = dataDictionary_path + "/" + saveFileName;
        SaveFile(saveObject, saveFile_path);
        GetSaveItem(saveId).UpdateTime(DateTime.Now);
        //保存存档管理数据
        UpdateSaveManager();
        SetCache(saveId, saveFileName, saveObject);
    }
    /// <summary>
    /// 通过存档对象来存储
    /// </summary>
    /// <param name="saveObject"></param>
    /// <param name="saveFileName"></param>
    /// <param name="item"></param>
    public static void SaveObject(object saveObject, string saveFileName, SaveItem item)
    {
        SaveObject(saveObject, saveFileName, item.saveID);
    }


    public static T LoadObject<T>(SaveItem item) where T : class
    {
        return LoadObject<T>(item.saveID);
    }

    public static T LoadObject<T>(int saveId = 0) where T : class {
        string saveFilename = typeof(T).Name;

        return LoadObject<T>(saveFilename, saveId);

    }

    public static T LoadObject<T>(string saveFileName, SaveItem item) where T : class
    {
        return LoadObject<T>(saveFileName, item.saveID);
    }


    public static T LoadObject<T>(string saveFileName, int saveId = 0)where T:class {
        T obj = GetCache<T>(saveId, saveFileName);
        if (obj == null) {
            string dataDictionary_path = GetSavePath(saveId);
            if (dataDictionary_path == null)
                return null;
            string dataFile_path = dataDictionary_path + "/" + saveFileName;
            obj=LoadFile<T>(dataFile_path);
            SetCache(saveId, saveFileName, obj);
        }
        return obj;
    }

    #endregion

    #region 工具函数
    /// <summary>
    /// 考虑是否当存档不存时，是否报错
    /// </summary>
    /// <param name="saveId"></param>
    /// <param name="is_create"></param>
    /// <returns></returns>
    private static string GetSavePath(int saveId, bool is_create=false) {
        if (GetSaveItem(saveId) == null)
            throw new Exception("存档saveID不存在！！");
        string datapath = saveDirPath + "/" + saveId;
        if (!Directory.Exists(datapath)) {

            if (is_create)
                Directory.CreateDirectory(datapath);
            else
                return null;
        }

        return datapath;

    }

    private static void SaveFile(object saveobj, string path)
    {

        FileStream f = new FileStream(path, FileMode.OpenOrCreate);
        binaryFormatter.Serialize(f, saveobj);
        f.Dispose();

    }



    private static T LoadFile<T>(string path) where T : class
    {

        if (!File.Exists(path))
            return null;

        FileStream f = new FileStream(path, FileMode.Open);
        T obj = (T)binaryFormatter.Deserialize(f);
        f.Dispose();
        return obj;


    }
    #endregion

    #region 关于存档

    public static SaveItem CreateSaveItem() {

        SaveItem new_saveitme = new SaveItem(saveManagerData.currID, DateTime.Now);
        saveManagerData.saveItemList.Add(new_saveitme);
        saveManagerData.currID += 1;
        //保存saveManagerData
        return new_saveitme;
    }

    public static SaveItem GetSaveItem(int saveid) {

        for (int i = 0; i < saveManagerData.saveItemList.Count; ++i) {
            if (saveManagerData.saveItemList[i].saveID==saveid)
                return saveManagerData.saveItemList[i];
        }
        return null;
    
    }

    public static void DeleteSaveItem(int saveID) {

        string path = GetSavePath(saveID, false);
        if (Directory.Exists(path)) { 
        
            Directory.Delete(path, true);
        }
        SaveItem deleItem=GetSaveItem(saveID);
        saveManagerData.saveItemList.Remove(deleItem);
        Remove_saveItem_cache(saveID);
    }

    public static void DeleteSaveItem(SaveItem item) {
        if (item == null)
            return;
        string path = GetSavePath(item.saveID, false);
        if (Directory.Exists(path))
        {

            Directory.Delete(path, true);
        }
        saveManagerData.saveItemList.Remove(item);
        Remove_saveItem_cache(item.saveID);
    }


    #endregion

    #region 存档设置
    public static void UpdateSaveManager() {

        SaveFile(saveManagerData, saveManagerDataPath);

    }

    private static void InitSaveManagerData() {
        saveManagerData = LoadFile<SaveManagerData>(saveManagerDataPath);
        if (saveManagerData == null) {
            saveManagerData = new SaveManagerData();
            UpdateSaveManager();
        }

    }
    /// <summary>
    /// 返回所有的存档对象，最先创建的在列表最前面
    /// </summary>
    /// <returns></returns>
    public static List<SaveItem> GatAllSaveItem() {

        return saveManagerData.saveItemList;
    
    }

    public static List<SaveItem> GatAllSaveItemByCreateTime() {

        int count = saveManagerData.saveItemList.Count;
        List<SaveItem> saveItems=new List<SaveItem>(count);
        for (int i = 0; i < count; i++) {

            saveItems.Add(saveManagerData.saveItemList[count - i - 1]);
        }
        return saveItems;
    }
    /// <summary>
    /// 根据更新时间进行返回
    /// </summary>
    /// <returns></returns>
    public static List<SaveItem> GetAllSaveItemByUpdateTime() {
        int count = saveManagerData.saveItemList.Count;
        List<SaveItem> saveItems = new List<SaveItem>(count);
        for (int i = 0; i < count; ++i)
            saveItems.Add(saveManagerData.saveItemList[i]);

        OrderVyUpdateTimeComparer tmp_comparer=new OrderVyUpdateTimeComparer();
        saveItems.Sort(tmp_comparer);
        return saveItems;

    }
    private class OrderVyUpdateTimeComparer : IComparer<SaveItem>
    {
        public int Compare(SaveItem x, SaveItem y)
        {
            if(x.lastSaveTime>y.lastSaveTime)
              return -1;
            return 1;
        }
    }


    public static List<SaveItem> GetAllSaveItem<T>(Func<SaveItem, T> orderfunc, bool isDescending = false) {

        if (isDescending) { 
        
            return saveManagerData.saveItemList.OrderBy(orderfunc).ToList();

        }
        return saveManagerData.saveItemList.OrderByDescending(orderfunc).ToList();

    }
    #endregion

    #region 全局数据
    public static T LoadSetting<T>(string filename) where T : class {

        return LoadFile<T>(settingDirPath + '/' + filename);
    
    }
    public static T LoadSetting<T>() where T : class {

        return LoadSetting<T>(typeof(T).Name);
    }

    public static void SaveSetting(object saveObject, string fileName) {

        SaveFile(saveObject, settingDirPath + '/' + fileName);
    }

    public static void SaveSetting(object saveObjec)
    {

        SaveFile(saveObjec, settingDirPath + '/' + saveObjec.GetType().Name);
    }
    #endregion


}
