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
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using State = Astraia.Async.State;

namespace Astraia.Net
{
    public partial class NetworkManager
    {
        [NoAutoStaticsCleanup]
        public static partial class Server
        {
            internal static readonly Dictionary<uint, NetworkEntity> spawns = new Dictionary<uint, NetworkEntity>();
            internal static readonly Dictionary<int, NetworkClient> clients = new Dictionary<int, NetworkClient>();
            internal static readonly List<NetworkClient> copies = new List<NetworkClient>();
            internal static State state = State.Failure;
            internal static bool isLoadScene;
            private static double sendTime;
            private static uint objectId;

            public static bool isReady => connections.All(client => client.isReady);
            public static ICollection<NetworkClient> connections => clients.Values;

            internal static void Start(bool isHost)
            {
                if (isHost)
                {
                    current.StartServer();
                }

                AddMessage(false);
                state = State.Running;
                SpawnObjects();
            }

            internal static void Stop()
            {
                copies.Clear();
                copies.AddRange(clients.Values);
                foreach (var client in copies)
                {
                    Disconnect(client.clientId);
                }

                state = State.Failure;
                current.StopServer();
                sendTime = 0;
                objectId = 0;
                spawns.Clear();
                clients.Clear();
                isLoadScene = false;
            }

            public static void Load(string sceneName)
            {
                if (!isLoadScene)
                {
                    EventManager.Invoke(new ServerLoadScene(sceneName));
                    if (isServer)
                    {
                        isLoadScene = true;
                        foreach (var client in clients.Values)
                        {
                            NetworkSpawner.Clear(client);
                            client.isReady = false;
                            client.Send(new SceneMessage(sceneName));
                        }

                        AssetManager.LoadScene(sceneName);
                    }
                }
            }

            internal static void LoadSceneComplete(string sceneName)
            {
                isLoadScene = false;
                SpawnObjects();
                EventManager.Invoke(new ServerSceneLoaded(sceneName));
            }

            private static void SpawnObjects()
            {
                if (NetworkObserver.Instance)
                {
                    NetworkObserver.Instance.Clear();
                }

#if UNITY_6000_4_OR_NEWER
                var entities = FindObjectsByType<NetworkEntity>();
#else
                var entities = FindObjectsByType<NetworkEntity>(FindObjectsSortMode.None);
#endif
                foreach (var entity in entities)
                {
                    if (entity.sceneId != 0 && entity.objectId == 0)
                    {
                        Spawn(entity.gameObject, entity.client);
                    }
                }
            }
        }

        public static partial class Server
        {
            private static void AddMessage(bool isHost)
            {
                if (!isHost)
                {
                    current.server.onConnect -= Connect;
                    current.server.onDisconnect -= Disconnect;
                    current.server.onReceive -= Receive;
                    current.server.onConnect += Connect;
                    current.server.onDisconnect += Disconnect;
                    current.server.onReceive += Receive;
                }

                NetworkMessage<PongMessage>.Add<NetworkClient>(PongMessage);
                NetworkMessage<ReadyMessage>.Add<NetworkClient>(ReadyMessage);
                NetworkMessage<EntityMessage>.Add<NetworkClient>(EntityMessage);
                NetworkMessage<ServerRpcMessage>.Add<NetworkClient>(ServerRpcMessage);
            }

            private static void PongMessage(NetworkClient client, PongMessage message)
            {
                client.Send(new PingMessage(message.clientTime), Pass.UDP);
            }

            private static void ReadyMessage(NetworkClient client, ReadyMessage message)
            {
                client.isReady = true;
                client.Send(new ReadyMessage());
                EventManager.Invoke(new ServerReady(client));

                foreach (var entity in spawns.Values)
                {
                    if (NetworkObserver.Instance && entity.visible)
                    {
                        NetworkObserver.Instance.Tick(entity, client);
                    }
                    else
                    {
                        NetworkSpawner.Add(entity, client);
                    }
                }
            }

            private static void EntityMessage(NetworkClient client, EntityMessage message)
            {
                if (!spawns.TryGetValue(message.objectId, out var entity))
                {
                    Log.Warn($"无法为客户端 {client.clientId} 同步网络对象: {message.objectId}");
                    return;
                }

                if (!entity)
                {
                    Log.Warn($"无法为客户端 {client.clientId} 同步网络对象: {message.objectId}");
                    return;
                }

                if (entity.client != client)
                {
                    Log.Warn($"无法为客户端 {client.clientId} 同步网络对象: {message.objectId}");
                    return;
                }

                using var reader = MemoryReader.Pop(message.segment);
                if (!entity.modules.ServerReceive(reader))
                {
                    Log.Warn($"无法为客户端 {client.clientId} 反序列化网络对象: {message.objectId}");
                    client.Disconnect();
                }
            }

            private static void ServerRpcMessage(NetworkClient client, ServerRpcMessage message, int pass)
            {
                if (!client.isReady)
                {
                    if (pass != Pass.KCP) return;
                    Log.Warn($"无法为客户端 {client.clientId} 进行远程调用，未准备就绪。");
                    return;
                }

                if (!spawns.TryGetValue(message.objectId, out var entity))
                {
                    Log.Warn($"无法为客户端 {client.clientId} 进行远程调用，未找到对象 {message.objectId}。");
                    return;
                }

                if (NetworkAttribute.HasHook(message.methodId) && entity.client != client)
                {
                    Log.Warn($"无法为客户端 {client.clientId} 进行远程调用，对象无权限 {message.objectId}。");
                    return;
                }

                using var reader = MemoryReader.Pop(message.segment);
                entity.InvokeMessage(message.moduleId, message.methodId, SyncMode.服务器, reader, client);
            }
        }

        public partial class Server
        {
            internal static void Connect(int id)
            {
                if (clients.Count >= Instance.maxPlayer)
                {
                    current.Disconnect(id);
                    return;
                }

                if (clients.ContainsKey(id))
                {
                    current.Disconnect(id);
                    return;
                }

                var connection = new NetworkClient();
                connection.isReady = false;
                connection.clientId = id;
                clients.Add(id, connection);
                EventManager.Invoke(new ServerConnect(id));
            }

            internal static void Disconnect(int id)
            {
                if (clients.TryGetValue(id, out var client))
                {
                    if (id != 0)
                    {
                        client.Disconnect();
                    }

                    var entities = spawns.Values.Where(entity => entity).ToList();
                    foreach (var entity in entities)
                    {
                        if (client.clientId == 0)
                        {
                            Destroy(entity.gameObject);
                        }
                        else if (entity.client == client)
                        {
                            Destroy(entity.gameObject);
                        }
                    }

                    NetworkSpawner.Clear(client);
                    EventManager.Invoke(new ServerDisconnect(id));
                    clients.Remove(id);
                }
            }

            internal static void Receive(int id, ArraySegment<byte> segment, int pass)
            {
                if (!clients.TryGetValue(id, out var client))
                {
                    Log.Warn($"无法为客户端 {id} 进行处理消息。未知客户端。");
                    return;
                }

                if (!client.AddBatch(segment))
                {
                    Log.Warn($"无法为客户端 {id} 进行处理消息。");
                    client.Disconnect();
                    return;
                }

                while (!isLoadScene && client.GetMessage(out var result))
                {
                    using var reader = MemoryReader.Pop(result);
                    if (reader.buffer.Count - reader.position < sizeof(ushort))
                    {
                        Log.Warn($"无法为客户端 {id} 进行处理消息。没有头部。");
                        client.Disconnect();
                        return;
                    }

                    var message = reader.ReadUInt16();
                    if (!NetworkMessage.GetValueByServer(message, out var onMessage))
                    {
                        Log.Warn($"无法为客户端 {id} 进行处理消息。未知的消息 {message}。");
                        client.Disconnect();
                        return;
                    }

                    onMessage(client, reader, pass);
                }

                if (!isLoadScene && client.Count > 0)
                {
                    Log.Warn($"无法为客户端 {id} 进行处理消息。残留消息: {client.Count}。");
                }
            }
        }

        public partial class Server
        {
            public static void Spawn(GameObject obj, NetworkClient client = null)
            {
                if (!isServer)
                {
                    Log.Warn("服务器不是活跃的。");
                    return;
                }

                if (!obj.TryGetComponent(out NetworkEntity entity))
                {
                    Log.Error($"网络对象 {entity} 没有 NetworkEntity 组件");
                    return;
                }

                if (spawns.ContainsKey(entity.objectId))
                {
                    Log.Warn($"网络对象 {entity} 已经生成。");
                    return;
                }

                var isHosted = client != null && client.clientId == 0;
                entity.client = client;
                entity.state = isHosted ? entity.state | NetworkEntity.State.Owner : entity.state & ~NetworkEntity.State.Owner;
                entity.state = isServer ? entity.state | NetworkEntity.State.Server : entity.state & ~NetworkEntity.State.Server;
                entity.state = isClient ? entity.state | NetworkEntity.State.Client : entity.state & ~NetworkEntity.State.Client;
                if (entity.objectId == 0)
                {
                    entity.objectId = ++objectId;
                    spawns[entity.objectId] = entity;
                    entity.OnStartServer();
                }

                if (NetworkObserver.Instance && entity.visible)
                {
                    NetworkObserver.Instance.Tick(entity);
                }
                else
                {
                    foreach (var result in clients.Values)
                    {
                        if (result.isReady)
                        {
                            NetworkSpawner.Add(entity, result);
                        }
                    }
                }
            }

            public static void Destroy(GameObject obj)
            {
                if (obj.TryGetComponent(out NetworkEntity entity))
                {
                    spawns.Remove(entity.objectId);
                    foreach (var client in entity.observers)
                    {
                        client.Send(new DestroyMessage(entity.objectId));
                    }

                    entity.OnStopServer();
                    if (entity.sceneId != 0)
                    {
                        entity.gameObject.SetActive(false);
                        entity.Reset();
                    }
                    else
                    {
                        entity.state |= NetworkEntity.State.Remove;
                        UnityEngine.Object.Destroy(entity.gameObject);
                    }
                }
            }

            internal static void EarlyUpdate()
            {
                current?.ServerEarlyUpdate();
            }

            internal static void AfterUpdate()
            {
                if (isServer && NetworkSystem.Tick(ref sendTime))
                {
                    copies.Clear();
                    copies.AddRange(clients.Values);
                    foreach (var client in copies)
                    {
                        if (client.isReady)
                        {
                            foreach (var entity in client.entities)
                            {
                                if (entity)
                                {
                                    if (entity.current != Time.frameCount)
                                    {
                                        entity.current = Time.frameCount;
                                        entity.owner.position = 0;
                                        entity.other.position = 0;
                                        entity.modules.ServerSend(entity.owner, entity.other);
                                        entity.ClearDirty(true);
                                    }

                                    if (entity.client == client)
                                    {
                                        if (entity.owner.position > 0)
                                        {
                                            client.Send(new EntityMessage(entity.objectId, entity.owner));
                                        }
                                    }
                                    else
                                    {
                                        if (entity.other.position > 0)
                                        {
                                            client.Send(new EntityMessage(entity.objectId, entity.other));
                                        }
                                    }
                                }
                            }

                            // TODO: client.Send(new SnapshotMessage(Time.frameCount));
                        }

                        client.Update();
                    }
                }

                current?.ServerAfterUpdate();
            }
        }
    }
}