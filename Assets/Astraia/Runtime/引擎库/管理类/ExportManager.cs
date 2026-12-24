// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-02 18:09:41
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace Astraia
{
    public static class ExportManager
    {
        public static T Export<T>(Component owner, string name) where T : Component
        {
            var child = owner.transform.GetChild(name);
            if (child)
            {
                var component = child.GetComponent<T>();
                var method = owner.GetType().GetMethod(name, Find.Instance);
                if (method != null)
                {
                    if (Button(owner, component, method))
                    {
                        return component;
                    }

                    if (Toggle(owner, component, method))
                    {
                        return component;
                    }

                    if (Slider(owner, component, method))
                    {
                        return component;
                    }

                    if (ScrollRect(owner, component, method))
                    {
                        return component;
                    }

                    InputField(owner, component, method);
                }

                return component;
            }

            return owner.GetComponent<T>();
        }

        private static bool Button<T>(Component owner, T component, MethodInfo method) where T : Component
        {
            var key = "UnityEngine.UI.Button,UnityEngine.UI".ToType();
            if (component.TryGetComponent(key, out var source))
            {
                var result = (UnityAction)Delegate.CreateDelegate(typeof(UnityAction), owner, method);
                AddListener(owner, source.GetValue<UnityEvent>("onClick"), result);
                return true;
            }

            return false;
        }

        private static bool Toggle<T>(Component owner, T component, MethodInfo method) where T : Component
        {
            var key = "UnityEngine.UI.Toggle,UnityEngine.UI".ToType();
            if (component.TryGetComponent(key, out var source))
            {
                var result = (UnityAction<bool>)Delegate.CreateDelegate(typeof(UnityAction<bool>), owner, method);
                AddListener(owner, source.GetValue<UnityEvent<bool>>("onValueChanged"), result);
                return true;
            }

            return false;
        }

        private static bool Slider<T>(Component owner, T component, MethodInfo method) where T : Component
        {
            var key = "UnityEngine.UI.Slider,UnityEngine.UI".ToType();
            if (component.TryGetComponent(key, out var source))
            {
                var result = (UnityAction<float>)Delegate.CreateDelegate(typeof(UnityAction<float>), owner, method);
                AddListener(owner, source.GetValue<UnityEvent<float>>("onValueChanged"), result);
                return true;
            }

            return false;
        }

        private static bool ScrollRect<T>(Component owner, T component, MethodInfo method) where T : Component
        {
            var key = "UnityEngine.UI.ScrollRect,UnityEngine.UI".ToType();
            if (component.TryGetComponent(key, out var source))
            {
                var result = (UnityAction<Vector2>)Delegate.CreateDelegate(typeof(UnityAction<Vector2>), owner, method);
                AddListener(owner, source.GetValue<UnityEvent<Vector2>>("onValueChanged"), result);
                return true;
            }

            return false;
        }

        private static void InputField<T>(Component owner, T component, MethodInfo method) where T : Component
        {
            var key = "TMPro.TMP_InputField,Unity.TextMeshPro".ToType();
            if (component.TryGetComponent(key, out var source))
            {
                var result = (UnityAction<string>)Delegate.CreateDelegate(typeof(UnityAction<string>), owner, method);
                AddListener(owner, source.GetValue<UnityEvent<string>>("onSubmit"), result);
            }
        }

        private static void AddListener(Component obj, UnityEvent reason, UnityAction action)
        {
            if (obj is UIPanel panel)
            {
                reason.AddListener(() =>
                {
                    if (panel.enabled)
                    {
                        action.Invoke();
                    }
                });
            }
            else
            {
                reason.AddListener(action);
            }
        }

        private static void AddListener<T>(Component obj, UnityEvent<T> reason, UnityAction<T> action)
        {
            if (obj is UIPanel panel)
            {
                reason.AddListener(value =>
                {
                    if (panel.enabled)
                    {
                        action.Invoke(value);
                    }
                });
            }
            else
            {
                reason.AddListener(action);
            }
        }

        private static Transform GetChild(this Transform parent, string name)
        {
            for (var i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);
                if (child.name == name)
                {
                    return child;
                }

                var result = child.GetChild(name);
                if (result)
                {
                    return result;
                }
            }

            return null;
        }
    }
}