// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-04 14:09:07
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using Astraia.Net;
using UnityEngine;

namespace Astraia
{
    internal readonly struct ReadyMessage : IMessage { }

    internal readonly struct SceneMessage : IMessage
    {
        public readonly string sceneName;
        public SceneMessage(string sceneName) => this.sceneName = sceneName;
    }

    internal readonly struct PongMessage : IMessage
    {
        public readonly double clientTime;
        public PongMessage(double clientTime) => this.clientTime = clientTime;
    }

    internal readonly struct PingMessage : IMessage
    {
        public readonly double clientTime;
        public PingMessage(double clientTime) => this.clientTime = clientTime;
    }

    internal readonly struct ServerRpcMessage : IMessage
    {
        public readonly uint spawnId;
        public readonly byte moduleId;
        public readonly ushort methodId;
        public readonly ArraySegment<byte> segment;

        public ServerRpcMessage(uint spawnId, byte moduleId, ushort methodId, ArraySegment<byte> segment)
        {
            this.spawnId = spawnId;
            this.moduleId = moduleId;
            this.methodId = methodId;
            this.segment = segment;
        }
    }

    internal readonly struct ClientRpcMessage : IMessage
    {
        public readonly uint spawnId;
        public readonly byte moduleId;
        public readonly ushort methodId;
        public readonly ArraySegment<byte> segment;

        public ClientRpcMessage(uint spawnId, byte moduleId, ushort methodId, ArraySegment<byte> segment)
        {
            this.spawnId = spawnId;
            this.moduleId = moduleId;
            this.methodId = methodId;
            this.segment = segment;
        }
    }

    internal readonly struct SpawnMessage : IMessage
    {
        public readonly bool isOwner;
        public readonly uint assetId;
        public readonly uint sceneId;
        public readonly uint spawnId;
        public readonly Vector3 mutation;
        public readonly Vector3 position;
        public readonly Vector3 rotation;
        public readonly ArraySegment<byte> segment;

        public SpawnMessage(NetworkEntity entity, NetworkClient client, ArraySegment<byte> message)
        {
            isOwner = entity.client == client;
            assetId = entity.assetId;
            sceneId = entity.sceneId;
            spawnId = entity.spawnId;
            mutation = entity.transform.localScale;
            position = entity.transform.localPosition;
            rotation = entity.transform.localRotation.eulerAngles;
            segment = message;
        }
    }


    internal readonly struct DespawnMessage : IMessage
    {
        public readonly uint spawnId;
        public DespawnMessage(uint spawnId) => this.spawnId = spawnId;
    }

    internal readonly struct DestroyMessage : IMessage
    {
        public readonly uint spawnId;
        public DestroyMessage(uint spawnId) => this.spawnId = spawnId;
    }

    internal readonly struct EntityMessage : IMessage
    {
        public readonly uint spawnId;
        public readonly ArraySegment<byte> segment;

        public EntityMessage(uint spawnId, ArraySegment<byte> segment)
        {
            this.spawnId = spawnId;
            this.segment = segment;
        }
    }

    internal readonly struct RequestMessage : IMessage { }

    internal readonly struct ResponseMessage : IMessage
    {
        public readonly ushort port;
        public ResponseMessage(ushort port) => this.port = port;
    }
}