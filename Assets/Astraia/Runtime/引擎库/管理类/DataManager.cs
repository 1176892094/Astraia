// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-02 18:09:57
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Astraia
{
    public static class DataManager
    {
        private static readonly Dictionary<Type, IDataTable> dataTable = new Dictionary<Type, IDataTable>();

        public static void LoadDataTable()
        {
            var assembly = GlobalSetting.DEFINE.GetAssembly();
            if (assembly != null)
            {
                dataTable.Clear();
                foreach (var assetType in assembly.GetTypes())
                {
                    if (typeof(IDataTable).IsAssignableFrom(assetType))
                    {
                        var assetPath = GlobalSetting.SHEETS.Format(assetType.Name);
                        var assetData = (IDataTable)AssetManager.Load<ScriptableObject>(assetPath);
                        dataTable.Add(assetData.Type, assetData);
                    }
                }
            }
        }

        public static T Get<T>(int key) where T : struct, IData
        {
            if (dataTable.TryGetValue(typeof(T), out var items))
            {
                return ((DataTable<T>)items).Get(key);
            }

            return default;
        }

        public static T Get<T>(Enum key) where T : struct, IData
        {
            if (dataTable.TryGetValue(typeof(T), out var items))
            {
                return ((DataTable<T>)items).Get(key);
            }

            return default;
        }

        public static T Get<T>(string key) where T : struct, IData
        {
            if (dataTable.TryGetValue(typeof(T), out var items))
            {
                return ((DataTable<T>)items).Get(key);
            }

            return default;
        }

        public static ICollection<T> GetTable<T>() where T : struct, IData
        {
            if (dataTable.TryGetValue(typeof(T), out var items))
            {
                return ((DataTable<T>)items).GetTable();
            }

            return null;
        }
    }

    [Serializable]
    internal abstract class DataTable<TData> : ScriptableObject, IDataTable where TData : struct, IData
    {
        [SerializeField] private Dictionary<int, TData> items = new Dictionary<int, TData>();

        public TData Get(int key)
        {
            return items.GetValueOrDefault(key);
        }

        public TData Get(Enum key)
        {
            return items.GetValueOrDefault(Convert.ToInt32(key));
        }

        public TData Get(string key)
        {
            return items.GetValueOrDefault(key.GetHash());
        }

        public ICollection<TData> GetTable()
        {
            return items.Values;
        }

        Type IDataTable.Type => typeof(TData);

        void IDataTable.Load(string name, Type key, string[] nodes)
        {
            var bytes = new Bytes[nodes.Length];
            for (var i = 0; i < nodes.Length; i++)
            {
                bytes[i] = new Bytes(Text.GetBytes(nodes[i]));
            }

            var item = (TData)Activator.CreateInstance(typeof(TData), bytes);
            if (key.IsValueType)
            {
                items.Add(item.GetValue<int>(name), item);
            }
            else if (key.IsClass)
            {
                items.Add(item.GetValue<string>(name).GetHash(), item);
            }
        }
    }

    internal interface IDataTable
    {
        Type Type { get; }
        void Load(string name, Type key, string[] nodes);
    }

    public interface IData { }
}