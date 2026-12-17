// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-02 21:09:03
// # Recently: 2026-09-06 15:32:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Astraia
{
    public abstract class EditorSingleton<T> : ScriptableObject where T : EditorSingleton<T>
    {
        private static T instance;

        public static T Instance
        {
            get
            {
                if (instance)
                {
                    return instance;
                }

                var name = "Assets/Editor/Resources/Settings/{0}.asset".Format(typeof(T).Name);
                instance = AssetDatabase.LoadAssetAtPath<T>(name);
                EditorSetting.windows[typeof(T)] = instance;
                if (instance)
                {
                    return instance;
                }

                var path = Path.GetDirectoryName(name);
                if (!Directory.Exists(path) && !string.IsNullOrEmpty(path))
                {
                    Directory.CreateDirectory(path);
                }

                instance = CreateInstance<T>();
                EditorSetting.windows[typeof(T)] = instance;
                AssetDatabase.CreateAsset(instance, name);
                AssetDatabase.Refresh();
                return instance;
            }
        }

        protected static void Initialized(params Assembly[] assemblies)
        {
            foreach (var assembly in assemblies)
            {
                foreach (var result in assembly.GetTypes())
                {
                    var parent = result.BaseType;
                    if (parent != null)
                    {
                        if (parent.IsGenericType && parent.GetGenericTypeDefinition() == typeof(EditorSingleton<>))
                        {
                            result.GetValue(nameof(Instance));
                        }
                    }
                }
            }
        }
    }
}