using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AssetBundleFramework
{
    internal class BundleManager
    {
        public readonly static BundleManager instance = new BundleManager();

        /// <summary>
        /// 加载bundle开始的偏移
        /// </summary>
        internal ulong offset { get; private set; }

        /// <summary>
        /// 获取资源真实路径回调
        /// </summary>
        private Func<string, string> m_GetFileCallback;

        /// <summary>
        /// bundle依赖管理信息
        /// </summary>
        private AssetBundleManifest m_AssetBundleManifest;

        //异步创建的bundle加载时候需要先保存到该列表
        private List<ABundleAsync> m_AsyncList = new List<ABundleAsync>();

        /// <summary>
        /// 所有已加载的bundle
        /// </summary>
        private Dictionary<string, ABundle> m_BundleDic = new Dictionary<string, ABundle>();

        /// <summary>
        /// 需要释放的bundle
        /// </summary>
        private LinkedList<ABundle> m_NeedUnloadList = new LinkedList<ABundle>();




        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="platform">平台</param>
        /// <param name="getFileCallback">获取资源真实路径回调</param>
        /// <param name="offset">加载bundle偏移</param>
        /// 在 Windows 平台打包 AssetBundle 时，自动生成的 Windows 文件是主清单文件（Manifest Bundle 的载体），其核心作用是存储当前平台下所有 AssetBundle 的依赖关系、版本哈希、资源元数据等关键信息
        internal void Initialize(string platform, Func<string, string> getFileCallback, ulong offset)//加载了windows这个主清单文件，并且得到AssetBundleManifest
        {
            m_GetFileCallback = getFileCallback;
            this.offset = offset;

            string assetBundleManifestFile = getFileCallback.Invoke(platform);//找到了打包的目录位置，该目录下有Windows.manifest文件

            AssetBundle manifestAssetBundle = AssetBundle.LoadFromFile(assetBundleManifestFile);//加载了之前打包元数据的 manifest.ab
            Object[] objs = manifestAssetBundle.LoadAllAssets();

            if (objs.Length == 0)
            {
                throw new Exception($"{nameof(BundleManager)}.{nameof(Initialize)}() AssetBundleManifest load fail.");
            }

            m_AssetBundleManifest = objs[0] as AssetBundleManifest;
        }

        /// <summary>
        /// 获取bundle的绝对路径
        /// </summary>
        /// <param name="url"></param>
        /// <returns>bundle的绝对路径</returns>
        internal string GetFileUrl(string url)
        {
            if (m_GetFileCallback == null)
            {
                throw new Exception($"{nameof(BundleManager)}.{nameof(GetFileUrl)}() {nameof(m_GetFileCallback)} is null.");
            }

            //交到外部处理
            return m_GetFileCallback.Invoke(url);
        }

        /// <summary>
        /// 同步加载bundle
        /// </summary>
        /// <param name="url">asset路径</param>
        internal ABundle Load(string url)
        {
            return LoadInternal(url, false);
        }



        /// <summary>
        /// 异步加载bundle
        /// </summary>
        /// <param name="url">asset路径</param>
        internal ABundle LoadAsync(string url)
        {
            return LoadInternal(url, true);
        }

        /// <summary>
        /// 内部加载bundle
        /// </summary>
        /// <param name="url">asset路径</param>
        /// <param name="async">是否异步</param>
        /// <returns>bundle对象</returns>
        private ABundle LoadInternal(string url, bool async)//url是bundle的路径字符串，先尝试从字典中是否可以直接得到ABundle类，若是得不到，便创建对应的BundleAsync类、Bundle类等，然后添加到字典中。 从之前得到Manifest文件，将ABundle的依赖的ab包进行赋值，然后将创建的Abundle的引用加1，并且调用ABundle的load函数
        {
            ABundle bundle;
            if (m_BundleDic.TryGetValue(url, out bundle))
            {
                if (bundle.reference == 0)
                {
                    m_NeedUnloadList.Remove(bundle);
                }

                //从缓存中取并引用+1
                bundle.AddReference();

                return bundle;
            }

            //创建ab
            if (async)
            {
                bundle = new BundleAsync();
                bundle.url = url;
                m_AsyncList.Add(bundle as ABundleAsync);
            }
            else
            {
                bundle = new Bundle();
                bundle.url = url;
            }

            m_BundleDic.Add(url, bundle);

            //加载依赖
            string[] dependencies = m_AssetBundleManifest.GetDirectDependencies(url);
            if (dependencies.Length > 0)
            {
                bundle.dependencies = new ABundle[dependencies.Length];
                for (int i = 0; i < dependencies.Length; i++)
                {
                    string dependencyUrl = dependencies[i];
                    ABundle dependencyBundle = LoadInternal(dependencyUrl, async);
                    bundle.dependencies[i] = dependencyBundle;
                }
            }

            bundle.AddReference();

            bundle.Load();

            return bundle;
        }


        /// <summary>
        /// 卸载bundle
        /// </summary>
        /// <param name="bundle">要卸载的bundle</param>
        internal void UnLoad(ABundle bundle)
        {
            if (bundle == null)
                throw new ArgumentException($"{nameof(BundleManager)}.{nameof(UnLoad)}() bundle is null.");

            //引用-1
            bundle.ReduceReference();

            //引用为0,直接释放
            if (bundle.reference == 0)
            {
                WillUnload(bundle);
            }
        }

        /// <summary>
        /// 即将要释放的资源
        /// </summary>
        /// <param name="resource"></param>
        private void WillUnload(ABundle bundle)
        {
            m_NeedUnloadList.AddLast(bundle);
        }

        public void Update()
        {
            for (int i = 0; i < m_AsyncList.Count; i++)
            {
                if (m_AsyncList[i].Update())
                {
                    m_AsyncList.RemoveAt(i);
                    i--;
                }
            }
        }

        public void LateUpdate()
        {
            if (m_NeedUnloadList.Count == 0)
                return;

            while (m_NeedUnloadList.Count > 0)
            {
                ABundle bundle = m_NeedUnloadList.First.Value;
                m_NeedUnloadList.RemoveFirst();
                if (bundle == null)
                    continue;

                m_BundleDic.Remove(bundle.url);

                if (!bundle.done && bundle is BundleAsync)
                {
                    BundleAsync bundleAsync = bundle as BundleAsync;
                    if (m_AsyncList.Contains(bundleAsync))
                        m_AsyncList.Remove(bundleAsync);
                }

                bundle.UnLoad();

                //依赖引用-1
                if (bundle.dependencies != null)
                {
                    for (int i = 0; i < bundle.dependencies.Length; i++)
                    {
                        ABundle temp = bundle.dependencies[i];
                        UnLoad(temp);
                    }
                }
            }
        }







    }
}