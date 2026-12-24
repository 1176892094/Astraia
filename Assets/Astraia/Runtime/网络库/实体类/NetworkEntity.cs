// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-04 17:09:04
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Astraia.Net
{
    [Serializable]
    public sealed class NetworkEntity : Entity
    {
        [SerializeField] internal State state;

        [SerializeField] internal uint assetId;

        [SerializeField] internal uint sceneId;

        [SerializeField] internal uint spawnId;

        internal int current;

        internal NetworkClient client;

        internal NetworkModule[] modules;

        internal MemoryWriter owner = new MemoryWriter();

        internal MemoryWriter other = new MemoryWriter();

        internal List<NetworkClient> observers = new List<NetworkClient>();

        public bool isHost => isServer && isClient;

        public bool isReady => NetworkManager.Client.isReady;

        public bool isOwner => (state & State.权限) != 0;

        public bool isVision => (state & State.观测者) != 0;

        public bool isServer => (state & State.服务器) != 0 && NetworkManager.isServer;

        public bool isClient => (state & State.客户端) != 0 && NetworkManager.isClient;

        public NetworkServer connection => NetworkManager.Client.connection;

        protected override void Awake()
        {
            modules = GetComponents<NetworkModule>();
            for (byte i = 0; i < modules.Length && i < 64; i++)
            {
                modules[i].owner = this;
                modules[i].moduleId = i;
            }

            state &= ~State.重置;
            base.Awake();
        }

        protected override void OnDestroy()
        {
            if (isClient)
            {
                NetworkManager.Client.spawns.Remove(spawnId);
            }

            if (isServer && (state & State.销毁) == 0)
            {
                NetworkManager.Server.Destroy(gameObject);
            }

            owner = null;
            other = null;
            client = null;
            modules = null;
            NetworkSpawner.Clear(this);
            base.OnDestroy();
        }

        public void Reset()
        {
            state &= ~State.重置;
            spawnId = 0;
            client = null;
            owner.position = 0;
            other.position = 0;
            NetworkSpawner.Clear(this);
        }
#if UNITY_EDITOR
        private static readonly Dictionary<uint, GameObject> sceneAssets = new Dictionary<uint, GameObject>();

        private void OnValidate()
        {
            if (PrefabUtility.IsPartOfPrefabAsset(gameObject))
            {
                AssignAssetId(AssetDatabase.GetAssetPath(gameObject));
            }
            else if (PrefabStageUtility.GetCurrentPrefabStage())
            {
                if (PrefabStageUtility.GetPrefabStage(gameObject))
                {
                    AssignAssetId(PrefabStageUtility.GetPrefabStage(gameObject).assetPath);
                }
            }
            else if (PrefabUtility.IsPartOfPrefabInstance(gameObject))
            {
                var prefab = PrefabUtility.GetCorrespondingObjectFromSource(gameObject);
                if (prefab)
                {
                    AssignAssetId(AssetDatabase.GetAssetPath(prefab));
                    return;
                }

                AssignSceneId();
            }
            else
            {
                AssignSceneId();
            }
        }

        private void AssignAssetId(string assetPath)
        {
            sceneId = 0;
            if (assetId == 0 || !string.IsNullOrWhiteSpace(assetPath))
            {
                Undo.RecordObject(this, "Assign AssetId");
                uint.TryParse(name, out assetId);
            }
        }

        private void AssignSceneId()
        {
            assetId = 0;
            if (sceneId == 0 || sceneAssets.TryGetValue(sceneId, out var result) && result && result != gameObject)
            {
                Undo.RecordObject(this, "Assign SceneId");
                sceneId = (uint)Seed.Next();
                sceneAssets[sceneId] = gameObject;
            }
        }

        [CustomEditor(typeof(NetworkEntity))]
        internal class NetworkEntityEditor : Editor
        {
            public override void OnInspectorGUI()
            {
                serializedObject.Update();
                EditorGUILayout.PropertyField(serializedObject.FindProperty("state"));
                GUI.enabled = false;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("assetId"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("sceneId"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("spawnId"));
                GUI.enabled = true;
                serializedObject.ApplyModifiedProperties();
            }
        }

#endif

        internal void InvokeMessage(byte moduleId, ushort function, SyncMode mode, MemoryReader reader, NetworkClient client = null)
        {
            if (moduleId >= modules.Length)
            {
                Log.Warn($"网络对象 {spawnId} 没有找到网络行为组件 {moduleId}");
                return;
            }

            if (!NetworkAttribute.Invoke(function, mode, client, reader, modules[moduleId]))
            {
                Log.Warn($"无法调用{mode} [{function}] 网络对象: {gameObject.name} 网络标识: {spawnId}");
            }
        }

        internal void ClearDirty(bool total)
        {
            foreach (var module in modules)
            {
                if (module.IsDirty() || total)
                {
                    module.ClearDirty();
                }
            }
        }

        internal void OnStartClient()
        {
            if ((state & State.活跃) == 0)
            {
                foreach (var module in modules)
                {
                    if (module is IStartClient result)
                    {
                        result.OnStartClient();
                    }
                }

                state |= State.活跃;
            }
        }

        internal void OnStopClient()
        {
            if ((state & State.活跃) != 0)
            {
                foreach (var module in modules)
                {
                    if (module is IStopClient result)
                    {
                        result.OnStopClient();
                    }
                }

                state &= ~State.活跃;
            }
        }

        internal void OnStartServer()
        {
            foreach (var module in modules)
            {
                if (module is IStartServer result)
                {
                    result.OnStartServer();
                }
            }
        }

        internal void OnStopServer()
        {
            foreach (var module in modules)
            {
                if (module is IStopServer result)
                {
                    result.OnStopServer();
                }
            }
        }

        internal void OnNotifyAuthority()
        {
            if ((state & State.验证) == 0 && isOwner)
            {
                foreach (var module in modules)
                {
                    if (module is IStartAuthority result)
                    {
                        result.OnStartAuthority();
                    }
                }
            }
            else if ((state & State.验证) != 0 && !isOwner)
            {
                foreach (var module in modules)
                {
                    if (module is IStopAuthority result)
                    {
                        result.OnStopAuthority();
                    }
                }
            }

            state = isOwner ? state | State.验证 : state & ~State.验证;
        }

        public static implicit operator uint(NetworkEntity entity)
        {
            return entity.spawnId;
        }

        public static explicit operator NetworkEntity(uint spawnId)
        {
            if (NetworkManager.isServer)
            {
                return NetworkManager.Server.spawns.GetValueOrDefault(spawnId);
            }

            return NetworkManager.Client.spawns.GetValueOrDefault(spawnId);
        }

        [Flags]
        internal enum State
        {
            观测者 = 1 << 0,
            服务器 = 1 << 1,
            客户端 = 1 << 2,
            活跃 = 1 << 3,
            权限 = 1 << 4,
            验证 = 1 << 5,
            销毁 = 1 << 6,
            重置 = 活跃 | 服务器 | 客户端 | 权限 | 验证 | 销毁
        }
    }
}