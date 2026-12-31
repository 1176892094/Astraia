// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-02 21:09:02
// # Recently: 2026-09-06 15:32:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
using Sirenix.Utilities.Editor;
using Sirenix.OdinInspector.Editor;
#endif

namespace Astraia
{
    internal class EditorSetting :
#if ODIN_INSPECTOR
        OdinMenuEditorWindow
#else
        EditorWindow
#endif
    {
        internal static readonly Dictionary<Type, object> windows = new();

        private static bool AssetLoadKey
        {
            get => EditorPrefs.GetBool(nameof(AssetLoadKey), false);
            set => EditorPrefs.SetBool(nameof(AssetLoadKey), value);
        }

        private static string ExcelPathKey
        {
            get => EditorPrefs.GetString(nameof(ExcelPathKey), Environment.CurrentDirectory);
            set => EditorPrefs.SetString(nameof(ExcelPathKey), value);
        }

        [MenuItem("Tools/Astraia/表格数据导入", priority = 5)]
        private static async void ExcelToScripts()
        {
            var folderPath = ExcelPathKey;
            if (string.IsNullOrEmpty(folderPath))
            {
                folderPath = Environment.CurrentDirectory;
            }

            folderPath = EditorUtility.OpenFolderPanel("选择文件夹", folderPath, "");
            if (!string.IsNullOrEmpty(folderPath))
            {
                try
                {
                    AssetLoadKey = false;
                    ExcelPathKey = folderPath;
                    AssetLoadKey = await FormManager.WriteScripts(folderPath);
                }
                finally
                {
                    AssetDatabase.Refresh();
                    EditorUtility.ClearProgressBar();
                }
            }
        }

        [DidReloadScripts]
        private static async void CompileScripts()
        {
            if (AssetLoadKey)
            {
                try
                {
                    AssetLoadKey = false;
                    EditorUtility.DisplayProgressBar("", "", 0);
                    await FormManager.WriteAssets(ExcelPathKey);
                }
                finally
                {
                    AssetDatabase.Refresh();
                    EditorUtility.ClearProgressBar();
                }
            }
            else
            {
                EditorApplication.delayCall += DataManager.LoadDataTable;
            }
        }

        [MenuItem("Tools/Astraia/框架配置窗口 _F1", priority = 1)]
        public static void ShowWindow()
        {
            var window = GetWindow<EditorSetting>();
            window.position = GetEditorWindow(1000, 600);
            window.minSize = new Vector2(600, 400);
            window.Show();
        }

        [MenuItem("Tools/Astraia/游戏窗口截图 %F1", priority = 2)]
        private static void Capture()
        {
            var path = EditorUtility.SaveFilePanel("保存游戏截图", Application.dataPath, $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss}", "png");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            ScreenCapture.CaptureScreenshot(path);
            AssetDatabase.Refresh();
            Debug.Log($"截图已保存：{path}");
        }

        private static Rect GetEditorWindow(float width, float height)
        {
            var screen = EditorGUIUtility.GetMainWindowPosition();
            return new Rect(screen.x + (screen.width - width) / 2, screen.y + (screen.height - height) / 2, width, height);
        }
#if ODIN_INSPECTOR
        protected override OdinMenuTree BuildMenuTree()
        {
            var menuTree = new OdinMenuTree();
            foreach (var window in windows)
            {
                menuTree.Add(window.Key.Name, window.Value, EditorIcons.UnityFolderIcon);
            }

            menuTree.SortMenuItemsByName();
            var menuItem = new OdinMenuItem(menuTree, nameof(GlobalSetting), GlobalSetting.Instance) { Icon = EditorIcons.UnityFolderIcon };
            menuTree.MenuItems.Insert(0, menuItem);
            return menuTree;
        }

        private class BooleanDrawer : OdinValueDrawer<bool>
        {
            protected override void DrawPropertyLayout(GUIContent label)
            {
                GUILayout.BeginHorizontal();
                var value = ValueEntry.SmartValue;

                EditorGUILayout.LabelField(label, GUILayout.Width(EditorGUIUtility.labelWidth));

                var color = GUI.color;
                GUI.color = value ? Color.green : color * 0.8f;
                if (GUILayout.Button("Yes", SirenixGUIStyles.ButtonLeft))
                {
                    ValueEntry.SmartValue = true;
                }

                GUI.color = value ? color * 0.8f : Color.yellow;
                if (GUILayout.Button("No", SirenixGUIStyles.ButtonRight))
                {
                    ValueEntry.SmartValue = false;
                }

                GUI.color = color;
                GUILayout.EndHorizontal();
            }
        }

        private class FixationDrawer : OdinValueDrawer<Fixation>
        {
            protected override void DrawPropertyLayout(GUIContent label)
            {
                GUILayout.BeginHorizontal();
                var value = ValueEntry.SmartValue;
                var field = SirenixEditorFields.FloatField(label, value);
                ValueEntry.SmartValue = field;
                GUILayout.EndHorizontal();
            }
        }

        private class PositionDrawer : OdinValueDrawer<Position>
        {
            protected override void DrawPropertyLayout(GUIContent label)
            {
                GUILayout.BeginHorizontal();
                var value = ValueEntry.SmartValue;
                var field = SirenixEditorFields.Vector4Field(label, new Vector4(value.x, value.y, value.x.value, value.y.value));
                ValueEntry.SmartValue = new Position(field.x, field.y);
                GUILayout.EndHorizontal();
            }
        }

        public class SpatialHashProcessor<T> : OdinAttributeProcessor<SpatialHash<T>>
        {
            public override void ProcessSelfAttributes(InspectorProperty property, List<Attribute> attributes)
            {
                attributes.Add(new HideLabelAttribute());
            }

            public override void ProcessChildMemberAttributes(InspectorProperty parentProperty, MemberInfo member, List<Attribute> attributes)
            {
                if (member is FieldInfo && member.Name is "buckets")
                {
                    attributes.Add(new ShowInInspectorAttribute());
                }
            }
        }

        public class StateMachineProcessor : OdinAttributeProcessor<StateMachine>
        {
            public override void ProcessSelfAttributes(InspectorProperty property, List<Attribute> attributes)
            {
                attributes.Add(new HideLabelAttribute());
            }

            public override void ProcessChildMemberAttributes(InspectorProperty parentProperty, MemberInfo member, List<Attribute> attributes)
            {
                if (member is FieldInfo && member.Name is "state" or "other")
                {
                    attributes.Add(new ShowInInspectorAttribute());
                }
            }
        }

        public class BlackboardProcessor : OdinAttributeProcessor<Blackboard>
        {
            public override void ProcessSelfAttributes(InspectorProperty property, List<Attribute> attributes)
            {
                attributes.Add(new HideLabelAttribute());
            }

            public override void ProcessChildMemberAttributes(InspectorProperty parentProperty, MemberInfo member, List<Attribute> attributes)
            {
                if (member is FieldInfo && member.Name == "storages")
                {
                    attributes.Add(new ShowInInspectorAttribute());
                }
            }
        }

        public class BlackboardProcessor<T> : OdinAttributeProcessor<Blackboard.Storage<T>>
        {
            public override void ProcessChildMemberAttributes(InspectorProperty parentProperty, MemberInfo member, List<Attribute> attributes)
            {
                if (member is FieldInfo && member.Name == "items")
                {
                    attributes.Add(new ShowInInspectorAttribute());
                }
            }
        }
#else
        private Editor editor;

        private void OnEnable()
        {
            var setting = GlobalSetting.Instance;
            if (setting != null)
            {
                editor = Editor.CreateEditor(setting);
            }
        }

        private void OnGUI()
        {
            if (editor != null)
            {
                editor.OnInspectorGUI();
            }
        }

        private void OnDisable()
        {
            if (editor != null)
            {
                DestroyImmediate(editor);
            }

            editor = null;
        }

#endif
    }
}