// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-03 18:09:27
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Astraia
{
    internal class GlobalSetting : ScriptableObject
    {
        private static GlobalSetting instance;

        public static GlobalSetting Instance => instance ??= Resources.Load<GlobalSetting>(nameof(GlobalSetting));

        public const string SCENES = "Scenes/{0}";
        public const string AUDIOS = "Audios/{0}";
        public const string PREFAB = "Prefabs/{0}";
        public const string SHEETS = "DataTable/{0}";
        public const string DEFINE = "HotUpdate.Data";
        public const string VERIFY = "AssetBundle.json";
        public const string BUNDLE = "Assets/AssetBundles";
#if ODIN_INSPECTOR
        [Sirenix.OdinInspector.EnumToggleButtons]
#endif
        public AssetPlatform AssetPlatform = AssetPlatform.StandaloneWindows;
#if ODIN_INSPECTOR
        [Sirenix.OdinInspector.EnumToggleButtons]
#endif
        public AssetSetting AssetSetting = AssetSetting.None;

        public int AssetVersion;
        public string AssetService = "https://cdn.jsdelivr.net/gh/1176892094/AssetBundles@main";
        [HideInInspector] public TextAsset[] TextAssets;

        public static string TargetPlatform => Instance.AssetPlatform.ToString();
        public static string PersistentData => Path.Combine(Application.persistentDataPath, "AssetBundles");
        public static string PersistentPath => Path.Combine(Application.persistentDataPath, "AssetBundles", "{0}");
        public static string StreamingAsset => Path.Combine(Application.streamingAssetsPath, TargetPlatform, "{0}");
        public static string ServerListData => Path.Combine(Instance.AssetService, TargetPlatform, "{0}");
        public static string ServerDataPath => Path.Combine(Instance.AssetService, TargetPlatform, Instance.AssetVersion.ToString(), "{0}");
        public static string GetData(AssetDocument asset) => Instance.TextAssets[(int)asset].text;
#if UNITY_EDITOR
        public const string ASSETS = BUNDLE + "/" + SHEETS + "DataTable.asset";
        public const string ASMDEF = "Assets/Scripts/程序集B/" + DEFINE + ".asmdef";
        public const string SCRIPT = "Astraia.Table.{0}DataTable";
        public const string PATH_A = "Assets/Scripts/程序集B/枚举类/{0}.cs";
        public const string PATH_B = "Assets/Scripts/程序集B/结构体/{0}.cs";
        public const string PATH_C = "Assets/Scripts/程序集B/数据表/{0}DataTable.cs";

        [PropertiesOrder] public UnityEditor.BuildAssetBundleOptions AssetOptions = UnityEditor.BuildAssetBundleOptions.ChunkBasedCompression;
        [PropertiesOrder] public List<Object> IgnoreAssets = new List<Object>();
        [HideInInspector] public Object[] SceneAssets = new Object[5];

        [ShowInInspector] private static string FolderData => Path.Combine(Environment.CurrentDirectory, "AssetBundles");
        [ShowInInspector] private static string FolderPath => Instance.AssetSetting == AssetSetting.Stream ? Application.streamingAssetsPath : FolderData;
        [ShowInInspector] public static string BuildFolder => Path.Combine(FolderPath, TargetPlatform, Instance.AssetSetting == AssetSetting.Stream ? string.Empty : TargetPlatform);
        [ShowInInspector] public static string BuildTarget => Path.Combine(FolderPath, TargetPlatform, VERIFY);
        [ShowInInspector] public static string BuildVersion => Path.Combine(FolderPath, TargetPlatform, Instance.AssetVersion.ToString());
        [ShowInInspector] public static string BuildPackage => Path.Combine(FolderPath, TargetPlatform, Instance.AssetVersion.ToString(), "{0}");
#endif
    }

    internal enum AssetSetting : byte
    {
        None,
        Stream,
        Remote
    }

    internal enum AssetPlatform : byte
    {
        StandaloneOSX = 2,
        StandaloneWindows = 5,
        IOS = 9,
        Android = 13
    }

    internal enum AssetDocument : byte
    {
        敏感词,
        数据表,
        枚举类,
        程序集,
        结构体,
        编辑器
    }

#if ODIN_INSPECTOR
    [AttributeUsage(AttributeTargets.All)]
    public class ButtonAttribute : Sirenix.OdinInspector.ButtonAttribute { }

    [AttributeUsage(AttributeTargets.All)]
    public class ShowInInspectorAttribute : Sirenix.OdinInspector.ShowInInspectorAttribute { }

    [AttributeUsage(AttributeTargets.All)]
    public class PropertiesOrderAttribute : Sirenix.OdinInspector.PropertyOrderAttribute
    {
        public PropertiesOrderAttribute() : base(1) { }
    }
#else
    [AttributeUsage(AttributeTargets.All)]
    public class ButtonAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public class ShowInInspectorAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.All)]
    public class PropertiesOrderAttribute : Attribute { }
#endif
}