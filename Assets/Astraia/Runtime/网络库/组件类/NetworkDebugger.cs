// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-03 04:09:29
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Astraia.Net
{
    internal partial class NetworkDebugger : Debugger
    {
        private readonly Dictionary<Window, IWindow> Windows = new Dictionary<Window, IWindow>();
        private readonly Dictionary<LogType, Log> Logs = new Dictionary<LogType, Log>();
        private readonly List<LogData> Infos = new List<LogData>();
        private Font Font;
        private Rect Rect;
        private Vector2 Size;
        private Vector2 ScreenView;
        private Vector2 SecondView;

        private float fpsText;
        private float fpsTime;
        private Color fpsData = Color.white;
        private Window button = Window.控制台;

        private float Rate => Screen.width / Size.x + Screen.height / Size.y;
        private float ScreenX => Screen.width / Rate;
        private float ScreenY => Screen.height / Rate;
        private Matrix4x4 Matrix => Matrix4x4.Scale(new Vector3(Rate, Rate, 1));

        protected override void Awake()
        {
            base.Awake();
            foreach (var reason in typeof(IWindow).Assembly.GetTypes())
            {
                if (!reason.IsAbstract && typeof(IWindow).IsAssignableFrom(reason))
                {
                    if (Enum.TryParse<Window>(reason.Name, out var result))
                    {
                        Windows[result] = (IWindow)Activator.CreateInstance(reason);
                    }
                }
            }

            Logs[LogType.Log] = new Log(Color.white);
            Logs[LogType.Error] = new Log(Color.red);
            Logs[LogType.Assert] = new Log(Color.green);
            Logs[LogType.Warning] = new Log(Color.yellow);
            Logs[LogType.Exception] = new Log(Color.magenta);
            Rect = new Rect(0, 0, 100, 60);
            Size = new Vector2(2560, 1440);
            Font = Resources.Load<Font>("Sarasa Mono SC");
        }

        protected override void OnEnable()
        {
            Application.logMessageReceived += LogReceive;
        }

        protected override void OnDisable()
        {
            Application.logMessageReceived -= LogReceive;
        }

        protected override void OnDestroy()
        {
            Logs.Clear();
            Infos.Clear();
            base.OnDestroy();
        }

        private void Update()
        {
            if (fpsTime < Time.realtimeSinceStartup)
            {
                fpsTime = Time.realtimeSinceStartup + 1;
                fpsText = (int)(1.0 / Time.deltaTime);
            }
        }

        private void OnGUI()
        {
            var matrix = GUI.matrix;
            var align1 = GUI.skin.label.alignment;
            var align2 = GUI.skin.textField.alignment;
            GUI.matrix = Matrix;
            GUI.skin.label.alignment = TextAnchor.MiddleLeft;
            GUI.skin.textField.alignment = TextAnchor.MiddleLeft;
            Rect = GUI.Window(0, Rect, OnWindowGUI, "调试器");
            GUI.matrix = matrix;
            GUI.skin.font = Font;
            GUI.skin.label.alignment = align1;
            GUI.skin.textField.alignment = align2;
        }

        private void OnWindowGUI(int id)
        {
            GUI.DragWindow(new Rect(0, 0, Rect.width, 20));
            GUI.contentColor = fpsData;
            if (Rect.width > 100)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("FPS: {0}".Format(fpsText), GUILayout.Height(30), GUILayout.Width(80)))
                {
                    Rect.size = Rect.width <= 100 ? new Vector2(ScreenX, ScreenY) : new Vector2(100, 60);
                }
            }
            else
            {
                if (GUILayout.Button("FPS: {0}".Format(fpsText), GUILayout.Height(30), GUILayout.Width(80)))
                {
                    Rect.size = Rect.width <= 100 ? new Vector2(ScreenX, ScreenY) : new Vector2(100, 60);
                }

                return;
            }

            var copied = button;
            for (var i = Window.控制台; i <= Window.网络; i++)
            {
                GUI.contentColor = button == i ? Color.white : Color.gray;
                if (GUILayout.Button(i.ToString(), GUILayout.Height(30)))
                {
                    button = i;
                }
            }

            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            for (var i = Window.场景; i <= Window.程序; i++)
            {
                GUI.contentColor = button == i ? Color.white : Color.gray;
                if (GUILayout.Button(i.ToString(), GUILayout.Height(30)))
                {
                    button = i;
                }
            }

            GUILayout.EndHorizontal();
            GUI.contentColor = Color.white;
            Windows[button].Execute(this, button != copied);
        }

        private void LogReceive(string message, string stackTrace, LogType index)
        {
            if (Infos.Count >= 300)
            {
                Logs[Infos[0]].Count--;
                Infos.RemoveAt(0);
            }

            Logs[index].Count++;
            Infos.Add(new LogData(message, stackTrace, index));
            foreach (var item in Logs.Values.Reverse())
            {
                if (item.Count > 0)
                {
                    fpsData = item.Color;
                    break;
                }
            }
        }

        private static void Repaint(IEnumerable<IPool> poolData, string message)
        {
            foreach (var pools in poolData.GroupBy(x => x.Type.Assembly))
            {
                GUILayout.BeginVertical("Box");
                GUILayout.Label(pools.Key.GetName().Name.Min(50) + message, GUILayout.Height(20));
                foreach (var pool in pools)
                {
                    var result = string.Empty;
                    if (pool.Path.IsNullOrEmpty())
                    {
                        result += pool.Type.Name.Min(50, "...  ");
                    }
                    else
                    {
                        result += "{0} - {1}".Format(pool.Type.Name, pool.Path).Min(50, "...  ");
                    }

                    if (pool is Pool)
                    {
                        result += pool.ToString();
                    }
                    else
                    {
                        result += pool.Release.ToString().Min(10);
                        result += pool.Acquire.ToString().Min(10);
                        result += pool.Dequeue.ToString().Min(10);
                        result += pool.Enqueue.ToString().Min(10);
                    }

                    GUILayout.Label(result, GUILayout.Height(20));
                }

                GUILayout.EndVertical();
            }
        }

        private enum Window
        {
            控制台,
            引用池,
            对象池,
            事件,
            网络,
            场景,
            内存,
            时间,
            系统,
            程序,
        }

        private interface IWindow
        {
            void Execute(NetworkDebugger debugger, bool modified);
        }

        [Serializable]
        private class Log
        {
            public int Count;
            public bool State;
            public Color Color;

            public Log(Color color)
            {
                State = true;
                Color = color;
            }
        }

        private readonly struct LogData
        {
            private readonly string message;
            private readonly string stackTrace;
            private readonly LogType index;
            private readonly DateTime dateTime;

            public LogData(string message, string stackTrace, LogType index)
            {
                dateTime = DateTime.Now;
                this.index = index;
                this.message = message;
                this.stackTrace = stackTrace;
            }

            public string GetString() => "{0}\n\n{1}".Format(message, stackTrace);
            public override string ToString() => "[{0}] [{1}] {2}".Format(dateTime.ToString("HH:mm:ss"), index, message);
            public static implicit operator LogType(LogData data) => data.index;
        }
    }

    internal abstract class Debugger : Singleton<Debugger>
    {
        protected readonly PoolData Send = new PoolData();
        protected readonly PoolData Data = new PoolData();

        private void Start()
        {
            if (NetworkManager.current != null)
            {
                NetworkManager.current.client.onSend -= OnClientSend;
                NetworkManager.current.server.onSend -= OnServerSend;
                NetworkManager.current.client.onReceive -= OnClientReceive;
                NetworkManager.current.server.onReceive -= OnServerReceive;
                NetworkManager.current.client.onSend += OnClientSend;
                NetworkManager.current.server.onSend += OnServerSend;
                NetworkManager.current.client.onReceive += OnClientReceive;
                NetworkManager.current.server.onReceive += OnServerReceive;
            }
        }

        protected override void OnDestroy()
        {
            Send.RebuildInternal();
            Data.RebuildInternal();
        }

        protected void Reload()
        {
            Send.DisposeInternal();
            Data.DisposeInternal();
        }

        private void OnClientSend(ArraySegment<byte> segment)
        {
            Send.client.Add(segment.Count);
        }

        private void OnClientReceive(ArraySegment<byte> segment, int pass)
        {
            Data.client.Add(segment.Count);
        }

        private void OnServerSend(int clientId, ArraySegment<byte> segment)
        {
            Send.server.Add(segment.Count);
        }

        private void OnServerReceive(int clientId, ArraySegment<byte> segment, int pass)
        {
            Data.server.Add(segment.Count);
        }

        private void OnSendInternal<T>(T message, int bytes) where T : struct, IMessage
        {
            if (isActiveAndEnabled)
            {
                Send.Record(message, Compress.Length((uint)bytes) + bytes);
            }
        }

        private void OnDataInternal<T>(T message, int bytes) where T : struct, IMessage
        {
            if (isActiveAndEnabled)
            {
                Data.Record(message, Compress.Length((uint)bytes) + bytes + 2);
            }
        }

        public static void OnSend<T>(T message, int bytes) where T : struct, IMessage
        {
            Instance?.OnSendInternal(message, bytes);
        }

        public static void OnData<T>(T message, int bytes) where T : struct, IMessage
        {
            Instance?.OnDataInternal(message, bytes);
        }

        protected static string PrettyBytes(long bytes)
        {
            if (bytes < 1024)
            {
                return "{0} B".Format(bytes);
            }

            if (bytes < 1024 * 1024)
            {
                return "{0:F2} KB".Format(bytes / 1024F);
            }

            if (bytes < 1024 * 1024 * 1024)
            {
                return "{0:F2} MB".Format(bytes / 1024F / 1024F);
            }

            return "{0:F2} GB".Format(bytes / 1024F / 1024F / 1024F);
        }

        protected sealed class PoolData
        {
            private readonly Dictionary<ulong, Pool> messages = new Dictionary<ulong, Pool>();
            public readonly Pool client = new Pool();
            public readonly Pool server = new Pool();
            public ICollection<Pool> Values => messages.Values;

            public void Record<T>(T message, int bytes) where T : struct, IMessage
            {
                var reason = -1;
                var result = (ulong)NetworkMessage<T>.Id;
                switch (message)
                {
                    case ServerRpcMessage serverRpc:
                        reason = serverRpc.methodId;
                        result *= serverRpc.methodId;
                        break;
                    case ClientRpcMessage clientRpc:
                        reason = clientRpc.methodId;
                        result *= clientRpc.methodId;
                        break;
                }

                if (!messages.TryGetValue(result, out var item))
                {
                    item = new Pool(typeof(T));
                    messages[result] = item;
                    if (reason != -1)
                    {
                        var method = NetworkAttribute.GetHook((ushort)reason);
                        if (method != null)
                        {
                            var name = method.Method.Name.EndsWith("V2") ? method.Method.Name[..^2] : method.Method.Name;
                            item.Path = "{0}.{1}".Format(method.Method.DeclaringType!.Name, name);
                        }
                    }
                }

                item.Add(bytes);
            }

            public void DisposeInternal()
            {
                foreach (var item in messages.Values)
                {
                    item.Dispose();
                }

                client.Dispose();
                server.Dispose();
            }

            public void RebuildInternal()
            {
                foreach (var item in messages.Values)
                {
                    item.Rebuild();
                }

                client.Rebuild();
                server.Rebuild();
                messages.Clear();
            }
        }

        protected class Pool : IPool
        {
            public Type Type { get; set; }
            public string Path { get; set; }
            public int Acquire { get; private set; }
            public int Release { get; private set; }
            public int Dequeue { get; private set; }
            public int Enqueue { get; private set; }

            public Pool(Type type = null)
            {
                Type = type;
            }

            public void Add(int bytes)
            {
                Release++;
                Acquire += bytes;
                Dequeue++;
                Enqueue += bytes;
            }

            public void Dispose()
            {
                Acquire = 0;
                Release = 0;
            }

            public void Rebuild()
            {
                Acquire = 0;
                Release = 0;
                Dequeue = 0;
                Enqueue = 0;
            }

            public override string ToString()
            {
                var result = string.Empty;
                result += Release.ToString().Min(10);
                result += PrettyBytes(Acquire).Min(10);
                result += Dequeue.ToString().Min(10);
                result += PrettyBytes(Enqueue).Min(10);
                return result;
            }
        }
    }
}