// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-02 21:09:25
// # Recently: 2026-09-06 15:32:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using UnityEngine;
using State = Astraia.Async.State;

namespace Astraia.Net
{
    public sealed partial class NetworkManager : Singleton<NetworkManager>, IDontDestroy
    {
        public int version = 100;
        public int sendRate = 30;
        public int maxPlayer = 100;
        public string roomGuid;
        public string roomData;
        public string roomName;
        public KcpRoom.Room roomMode;

        [SerializeReference] private Transport[] transports =
        {
            new NetworkTransport(),
            new NetworkTransport(),
            new NetworkAuthority(),
        };

        private NetworkTransport transport => (NetworkTransport)transports[0];
        private NetworkTransport connected => (NetworkTransport)transports[1];
        private NetworkAuthority authority => (NetworkAuthority)transports[2];
        private Transport selection => authority.isRemote ? authority : transport;
        public static bool isHost => isServer && isClient;
        public static bool isLife => isServer || isClient;
        public static bool isServer => Server.state != State.Failure;
        public static bool isClient => Client.state != State.Failure;
        public static bool isLoadScene => Server.isLoading || Client.isLoading;
        private static bool isSaloon => Instance.authority.isSaloon;
        private static bool isRemote => Instance.authority.isRemote;
        private static NetworkAuthority saloon => Instance?.authority;
        internal static Transport current => Instance?.selection;

        protected override void Awake()
        {
            base.Awake();
            Application.runInBackground = true;
            NetworkSystem.stepTime = 1.0 / sendRate;
            NetworkAuthority.Instance = connected;

            transport.Start(false);
            connected.Start(false);
        }

        private void OnApplicationQuit()
        {
            if (isSaloon)
            {
                StopSaloon();
            }

            if (isClient)
            {
                StopClient();
            }

            if (isServer)
            {
                StopServer();
            }
        }

        protected override void OnEnable()
        {
            AssetManager.OnSceneComplete += OnSceneComplete;
        }

        protected override void OnDisable()
        {
            AssetManager.OnSceneComplete -= OnSceneComplete;
        }

        private static void OnSceneComplete(string sceneName)
        {
            if (isHost)
            {
                Server.LoadSceneComplete(sceneName);
                Client.LoadSceneComplete(sceneName);
            }
            else if (isServer)
            {
                Server.LoadSceneComplete(sceneName);
            }
            else if (isClient)
            {
                Client.LoadSceneComplete(sceneName);
            }
        }

        public static void SetTransport(string address, ushort port)
        {
            current.address = address;
            current.port = port;
        }

        public static void StartServer()
        {
            if (isServer)
            {
                Log.Warn("服务器已经连接!");
                return;
            }

            Server.Start(true);
        }

        public static void StopServer()
        {
            if (!isServer)
            {
                Log.Warn("服务器已经停止!");
                return;
            }

            Server.Stop();
        }

        public static void StartClient()
        {
            if (isClient)
            {
                Log.Warn("客户端已经连接!");
                return;
            }

            Client.Start(false);
        }

        public static void StopClient()
        {
            if (!isClient)
            {
                Log.Warn("客户端已经停止!");
                return;
            }

            if (isServer)
            {
                Server.Disconnect(0);
            }

            Client.Disconnect(0);
        }

        public static void StartHost(bool isHost = true)
        {
            if (isLife)
            {
                Log.Warn("客户端或服务器已经连接!");
                return;
            }

            Server.Start(isHost);
            Client.Start(true);
        }

        public static void StopHost()
        {
            StopClient();
            StopServer();
        }

        public static void StartSaloon()
        {
            if (isRemote)
            {
                return;
            }

            if (isSaloon)
            {
                Log.Warn("大厅服务器已经连接!");
                return;
            }

            ApplySaloon();
            saloon.Start(true);
        }

        public static void StopSaloon()
        {
            if (!isRemote)
            {
                return;
            }

            if (!isSaloon)
            {
                Log.Warn("大厅服务器已经停止!");
                return;
            }

            saloon.Stop(0);
        }

        public static void UpdateRoom()
        {
            if (!isRemote || !saloon.isActive)
            {
                Log.Warn("您必须连接到大厅以请求房间列表!");
                return;
            }

            saloon.Update();
        }

        public static void SubmitRoom()
        {
            if (!isRemote || !saloon.isActive)
            {
                return;
            }

            if (isLife && !saloon.isRunner)
            {
                Log.Warn("您必须连接到大厅以更新房间信息!");
                return;
            }

            ApplySaloon();
            saloon.Submit();
        }

        public static void CreateRoom()
        {
            if (!isRemote || !saloon.isActive)
            {
                Log.Warn("没有连接到大厅!");
            }

            if (isLife || saloon.isRunner)
            {
                Log.Warn("客户端或服务器已经连接!");
                return;
            }

            ApplySaloon();
            Server.Start(true);
            Client.Start(true);
        }

        public static void JoinRoom(string address)
        {
            if (!isRemote || !saloon.isActive)
            {
                Log.Warn("没有连接到大厅!");
            }

            if (isLife || saloon.isRunner)
            {
                Log.Warn("客户端或服务器已经连接!");
                return;
            }

            Instance.connected.address = address;
            Client.Start(false);
        }

        private static void ApplySaloon()
        {
            saloon.version = Instance.version;
            saloon.roomName = Instance.roomName;
            saloon.roomData = Instance.roomData;
            saloon.roomGuid = Instance.roomGuid;
            saloon.roomMode = Instance.roomMode;
            saloon.maxPlayer = Instance.maxPlayer;
        }
    }
}