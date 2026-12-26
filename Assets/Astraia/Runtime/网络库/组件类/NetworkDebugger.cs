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
using UnityEngine.Profiling;

namespace Astraia.Net
{
    [DefaultExecutionOrder(-10)]
    internal sealed class NetworkDebugger : Debugger
    {
        private readonly Dictionary<LogType, LogNode> nodes = new Dictionary<LogType, LogNode>();
        private readonly Dictionary<int, IWindow> windows = new Dictionary<int, IWindow>();
        private readonly List<LogData> items = new List<LogData>();
        private readonly List<Type> copies = new List<Type>();

        private int window;
        private float stepTime;
        private float waitTime;

        private Rect rect = new Rect(0, 0, 100, 60);
        private Color color = new Color(1, 1, 1, 1);
        private Vector2 screen = new Vector2(2560, 1440);

        private Vector2 windowView;
        private Vector2 secondView;

        [SerializeField] private Font font;

        private float scaling => Screen.width / screen.x + Screen.height / screen.y;
        private float screenX => Screen.width / scaling;
        private float screenY => Screen.height / scaling;
        private GUILayoutOption width20 => GUILayout.Width((screenX - 20) / 2);
        private GUILayoutOption width40 => GUILayout.Width((screenX - 40) / 2);
        private GUILayoutOption height20 => GUILayout.Height(20);
        private GUILayoutOption height25 => GUILayout.Height(25);
        private GUILayoutOption height30 => GUILayout.Height(30);
        private GUILayoutOption height40 => GUILayout.Height(screenY * 0.4f);

        protected override void Awake()
        {
            base.Awake();
            foreach (var reason in typeof(IWindow).Assembly.GetTypes())
            {
                if (reason.IsAbstract || !typeof(IWindow).IsAssignableFrom(reason))
                {
                    continue;
                }

                if (Enum.TryParse<Window>(reason.Name, out var result))
                {
                    windows[(int)result] = (IWindow)Activator.CreateInstance(reason);
                }
            }

            foreach (var assembly in UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies())
            {
                foreach (var result in assembly.GetTypes())
                {
                    if (result.IsAbstract || result.IsGenericType || !result.IsSubclassOf(typeof(MonoBehaviour)))
                    {
                        continue;
                    }

                    copies.Add(result);
                }
            }

            nodes[LogType.Log] = new LogNode(new Color(1, 1, 1, 1));
            nodes[LogType.Error] = new LogNode(new Color(1, 0, 0, 1));
            nodes[LogType.Assert] = new LogNode(new Color(0, 1, 0, 1));
            nodes[LogType.Warning] = new LogNode(new Color(1, 1, 0, 1));
            nodes[LogType.Exception] = new LogNode(new Color(1, 0, 1, 1));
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
            nodes.Clear();
            items.Clear();
            copies.Clear();
            windows.Clear();
            base.OnDestroy();
        }

        private void Update()
        {
            if (waitTime < Time.realtimeSinceStartup)
            {
                waitTime = Time.realtimeSinceStartup + 1;
                stepTime = (int)(1.0 / Time.deltaTime);
            }
        }

        private void OnGUI()
        {
            var matrix = GUI.matrix;
            var reason = GUI.skin.label.alignment;
            var anchor = GUI.skin.textField.alignment;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scaling, scaling, 1));
            GUI.skin.label.alignment = TextAnchor.MiddleLeft;
            GUI.skin.textField.alignment = TextAnchor.MiddleLeft;
            rect = GUI.Window(0, rect, OnWindowGUI, "调试器");
            GUI.matrix = matrix;
            GUI.skin.font = font;
            GUI.skin.label.alignment = reason;
            GUI.skin.textField.alignment = anchor;
        }

        private void OnWindowGUI(int id)
        {
            GUI.DragWindow(new Rect(0, 0, rect.width, 20));
            GUI.contentColor = color;
            var newItem = window;
            if (rect.width > 100)
            {
                GUILayout.BeginHorizontal();
                ShowButton();
                ShowButton(0, 5);
                GUILayout.EndHorizontal();
            }
            else
            {
                ShowButton();
                return;
            }

            GUILayout.BeginHorizontal();
            ShowButton(5, 10);
            GUILayout.EndHorizontal();
            GUI.contentColor = Color.white;
            windows[window].Execute(this, window != newItem);
        }

        private void ShowButton()
        {
            if (GUILayout.Button("FPS: ".Concat(stepTime), height30, GUILayout.Width(80)))
            {
                rect.size = rect.width <= 100 ? new Vector2(screenX, screenY) : new Vector2(100, 60);
            }
        }

        private void ShowButton(int min, int max)
        {
            for (var i = min; i < max; i++)
            {
                GUI.contentColor = window == i ? Color.white : Color.gray;
                if (GUILayout.Button(((Window)i).ToString(), height30))
                {
                    window = i;
                }
            }
        }

        private void LogReceive(string message, string stackTrace, LogType index)
        {
            if (items.Count >= 300)
            {
                nodes[items[0]].Count--;
                items.RemoveAt(0);
            }

            nodes[index].Count++;
            items.Add(new LogData(message, stackTrace, index));
            foreach (var item in nodes.Values.Reverse())
            {
                if (item.Count > 0)
                {
                    color = item.Color;
                    break;
                }
            }
        }

        private void Repaint(IEnumerable<IPool> poolData, string message)
        {
            foreach (var pools in poolData.GroupBy(x => x.Type.Assembly))
            {
                GUILayout.BeginVertical("Box");
                GUILayout.Label(pools.Key.GetName().Name.Min(50) + message, height20);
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

                    GUILayout.Label(result, height20);
                }

                GUILayout.EndVertical();
            }
        }

        [Serializable]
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
            void Execute(NetworkDebugger item, bool modified);
        }

        [Serializable]
        private class LogNode
        {
            public int Count;
            public bool State;
            public Color Color;

            public LogNode(Color color)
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

        [Serializable]
        private class 控制台 : IWindow
        {
            private int index = -1;

            public void Execute(NetworkDebugger item, bool modified)
            {
                GUILayout.BeginHorizontal();
                foreach (var key in item.nodes.Keys)
                {
                    var node = item.nodes[key];
                    GUI.contentColor = node.State ? Color.white : Color.gray;
                    if (GUILayout.Button("{0} [{1}]".Format(key, node.Count), item.height30))
                    {
                        node.State = !node.State;
                    }
                }

                if (GUILayout.Button("Clear", item.height30))
                {
                    foreach (var key in item.nodes.Keys)
                    {
                        item.nodes[key].Count = 0;
                    }

                    index = -1;
                    item.items.Clear();
                }

                GUILayout.EndHorizontal();

                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box", item.height40);
                for (var i = 0; i < item.items.Count; i++)
                {
                    if (item.nodes.TryGetValue(item.items[i], out var node) && node.State)
                    {
                        GUILayout.BeginHorizontal();
                        GUI.contentColor = node.Color;
                        if (GUILayout.Toggle(index == i, item.items[i].ToString(), item.height20))
                        {
                            index = i;
                        }

                        GUI.contentColor = Color.white;
                        GUILayout.EndHorizontal();
                    }
                }

                GUILayout.EndScrollView();

                item.secondView = GUILayout.BeginScrollView(item.secondView, "Box");
                if (index != -1)
                {
                    GUILayout.Label(item.items[index].GetString());
                }

                GUILayout.EndScrollView();
            }
        }

        [Serializable]
        private class 引用池 : IWindow
        {
            public void Execute(NetworkDebugger item, bool modified)
            {
                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                var poolData = typeof(HeapManager).GetValue<Dictionary<Type, IPool>>("poolData");
                item.Repaint(poolData.Values, "未使用\t使用中\t使用次数\t释放次数");
                GUILayout.EndScrollView();
            }
        }

        [Serializable]
        private class 对象池 : IWindow
        {
            public void Execute(NetworkDebugger item, bool modified)
            {
                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                if (PoolManager.Instance)
                {
                    var poolData = PoolManager.Instance.GetValue<Dictionary<string, IPool>>("poolData");
                    item.Repaint(poolData.Values, "未激活\t激活中\t出队次数\t入队次数");
                }
                else
                {
                    item.Repaint(Array.Empty<IPool>(), "未激活\t激活中\t出队次数\t入队次数");
                }

                GUILayout.EndScrollView();
            }
        }

        [Serializable]
        private class 事件 : IWindow
        {
            public void Execute(NetworkDebugger item, bool modified)
            {
                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                var poolData = typeof(EventManager).GetValue<Dictionary<Type, IPool>>("poolData");
                item.Repaint(poolData.Values, "触发数\t事件数\t添加次数\t移除次数");
                GUILayout.EndScrollView();
            }
        }

        [Serializable]
        private class 网络 : IWindow
        {
            private float waitTime;
            private string clientSend;
            private string serverSend;
            private string clientData;
            private string serverData;

            public void Execute(NetworkDebugger item, bool modified)
            {
                GUILayout.BeginHorizontal();
                var ping = (int)Math.Min(NetworkManager.Client.pingTime * 1000, 999);
                var peer = NetworkManager.current != null ? NetworkManager.current.address : "127.0.0.1";
                var port = NetworkManager.current != null ? NetworkManager.current.port : 20974;
                GUILayout.Label("{0} : {1}".Format(peer, port), "Button", item.width20, item.height30);
                GUILayout.Label(NetworkManager.isClient ? "Ping: {0} ms".Format(ping) : "Ping: 0 ms", "Button", item.height30);
                GUILayout.EndHorizontal();

                if (waitTime < Time.realtimeSinceStartup)
                {
                    waitTime = Time.realtimeSinceStartup + 1;
                    clientSend = item.send.client.ToString();
                    serverSend = item.send.server.ToString();
                    clientData = item.data.client.ToString();
                    serverData = item.data.server.ToString();
                    item.Reload();
                }

                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                GUILayout.BeginVertical("Box");
                GUILayout.Label("Astraia.Net".Min(50) + "每秒数量\t每秒大小\t累计数量\t累计大小", item.height20);
                GUILayout.Label("NetworkSend".Min(50) + (NetworkManager.isServer ? serverSend : clientSend), item.height20);
                GUILayout.Label("NetworkData".Min(50) + (NetworkManager.isServer ? serverData : clientData), item.height20);
                GUILayout.EndVertical();
                item.Repaint(item.send.Values, "每秒发送\t每秒发送\t累计发送\t累计发送");
                item.Repaint(item.data.Values, "每秒接收\t每秒接收\t累计接收\t累计接收");
                GUILayout.EndScrollView();

                GUILayout.BeginHorizontal();
                if (!NetworkManager.Client.isActive && !NetworkManager.isServer)
                {
                    if (!NetworkManager.isClient)
                    {
                        if (GUILayout.Button("Host (Server + Client)", item.height30))
                        {
                            NetworkManager.StartHost();
                        }

                        if (GUILayout.Button("Server", item.height30))
                        {
                            NetworkManager.StartServer();
                        }

                        if (GUILayout.Button("Client", item.height30))
                        {
                            NetworkManager.StartClient();
                        }
                    }
                    else
                    {
                        if (GUILayout.Button("Stop Client", item.height30))
                        {
                            NetworkManager.StopClient();
                        }
                    }
                }

                if (NetworkManager.isServer && NetworkManager.Client.isActive)
                {
                    if (GUILayout.Button("Stop Host", item.height30))
                    {
                        NetworkManager.StopHost();
                    }
                }
                else if (NetworkManager.Client.isActive)
                {
                    if (GUILayout.Button("Stop Client", item.height30))
                    {
                        NetworkManager.StopClient();
                    }
                }
                else if (NetworkManager.isServer)
                {
                    if (GUILayout.Button("Stop Server", item.height30))
                    {
                        NetworkManager.StopServer();
                    }
                }

                GUILayout.EndHorizontal();
            }
        }

        [Serializable]
        private class 场景 : IWindow
        {
            private readonly List<Component> items = new List<Component>();
            private int itemIndex = -1;
            private string itemName = string.Empty;

            private readonly List<Transform> nodes = new List<Transform>();
            private int nodeIndex = -1;
            private string nodeName = string.Empty;

            private bool inputField;

            public void Execute(NetworkDebugger item, bool modified)
            {
                if (modified)
                {
                    UpdateTransform();
                    UpdateComponent();
                }

                GUILayout.BeginHorizontal();
                GUILayout.Label("场景对象 [{0}]".Format(nodes.Count), "Button", item.width20, item.height30);
                if (GUILayout.Button("刷新", item.height30))
                {
                    UpdateTransform();
                    UpdateComponent();
                }

                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                GUILayout.BeginVertical("Box", item.width20);
                ShowTransform(item);
                GUILayout.EndVertical();
                GUILayout.BeginVertical("Box");
                ShowComponent(item);
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
            }

            private void UpdateTransform()
            {
                nodes.Clear();
                foreach (var transform in FindObjectsByType<Transform>())
                {
                    nodes.Add(transform);
                }

                nodeIndex = -1;
                nodes.Sort(Comparison);
            }

            private static int Comparison(Transform a, Transform b)
            {
                return string.Compare(a.name, b.name, StringComparison.Ordinal);
            }

            private void UpdateComponent()
            {
                items.Clear();
                if (nodeIndex != -1 && nodeIndex < nodes.Count)
                {
                    foreach (var item in nodes[nodeIndex].GetComponents<Component>())
                    {
                        items.Add(item);
                    }
                }

                itemIndex = -1;
                inputField = false;
            }

            private void ShowTransform(NetworkDebugger item)
            {
                GUILayout.BeginHorizontal();
                nodeName = GUILayout.TextField(nodeName, item.height25);
                GUILayout.EndHorizontal();

                item.windowView = GUILayout.BeginScrollView(item.windowView, item.width40);
                for (var i = 0; i < nodes.Count; i++)
                {
                    var obj = nodes[i].gameObject;
                    if (obj && obj.name.Contains(nodeName, StringComparison.OrdinalIgnoreCase))
                    {
                        GUILayout.BeginHorizontal();
                        GUI.contentColor = obj.activeInHierarchy ? Color.white : Color.gray;
                        var selected = nodeIndex == i;

                        var name = " " + obj.name;
                        if (nodeIndex == i)
                        {
                            name = name.Min(16);
                            name += obj.tag;
                            name += " - ";
                            name += LayerMask.LayerToName(obj.layer);
                        }

                        if (GUILayout.Toggle(selected, name) != selected)
                        {
                            nodeIndex = nodeIndex != i ? i : -1;
                            UpdateComponent();
                        }

                        GUILayout.EndHorizontal();
                    }
                }

                GUILayout.EndScrollView();
            }

            private void ShowComponent(NetworkDebugger item)
            {
                if (nodeIndex != -1)
                {
                    GUILayout.BeginHorizontal();
                    if (inputField)
                    {
                        itemName = GUILayout.TextField(itemName, item.height25);
                    }
                    else
                    {
                        if (itemIndex != -1 && itemIndex < items.Count && items[itemIndex])
                        {
                            if (GUILayout.Button("移除组件", item.height25))
                            {
                                var component = items[itemIndex];
                                if (component == item || component is Transform)
                                {
                                    Log.Warn("无法销毁组件: " + component.GetType().Name);
                                }
                                else
                                {
                                    Destroy(component);
                                    UpdateComponent();
                                    return;
                                }
                            }
                        }
                        else
                        {
                            if (GUILayout.Button("增加组件", item.height25))
                            {
                                inputField = !inputField;
                            }
                        }
                    }

                    GUILayout.EndHorizontal();
                }

                item.secondView = GUILayout.BeginScrollView(item.secondView);

                if (nodeIndex != -1)
                {
                    if (inputField)
                    {
                        foreach (var newItem in item.copies)
                        {
                            if (newItem.FullName == null)
                            {
                                continue;
                            }

                            if (newItem.FullName.Contains(itemName, StringComparison.OrdinalIgnoreCase))
                            {
                                if (GUILayout.Button(newItem.FullName, item.height25))
                                {
                                    nodes[nodeIndex].gameObject.AddComponent(newItem);
                                    inputField = false;
                                    UpdateComponent();
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        for (var i = 0; i < items.Count; ++i)
                        {
                            var newItem = items[i];
                            if (newItem)
                            {
                                GUILayout.BeginHorizontal();
                                var selected = itemIndex == i;
                                if (GUILayout.Toggle(selected, " " + newItem.GetType().Name) != selected)
                                {
                                    itemIndex = itemIndex != i ? i : -1;
                                }

                                GUILayout.EndHorizontal();
                            }
                        }
                    }
                }

                GUILayout.EndScrollView();
            }
        }

        [Serializable]
        private class 内存 : IWindow
        {
            private readonly Dictionary<int, long> minMemory = new Dictionary<int, long>();
            private readonly Dictionary<int, long> maxMemory = new Dictionary<int, long>();

            public void Execute(NetworkDebugger item, bool modified)
            {
                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                GUILayout.BeginVertical();
                Layout(00, "程序分配的内存", Profiler.GetTotalReservedMemoryLong());
                Layout(01, "正在使用的内存", Profiler.GetTotalAllocatedMemoryLong());
                Layout(02, "空闲保留的内存", Profiler.GetTotalUnusedReservedMemoryLong());
                Layout(03, "显卡占用的内存", Profiler.GetAllocatedMemoryForGraphicsDriver());
                Layout(04, "Mono分配的内存", Profiler.GetMonoHeapSizeLong());
                Layout(05, "Mono使用的内存", Profiler.GetMonoUsedSizeLong());

                GUILayout.EndVertical();
                GUILayout.EndScrollView();

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("垃圾回收", item.height30))
                {
                    GC.Collect();
                }

                GUILayout.EndHorizontal();
            }

            private void Layout(int key, string reason, long memory)
            {
                if (!minMemory.TryGetValue(key, out var minValue))
                {
                    minValue = long.MaxValue;
                    minMemory[key] = minValue;
                }

                if (!maxMemory.TryGetValue(key, out var maxValue))
                {
                    maxValue = long.MinValue;
                    maxMemory.Add(key, maxValue);
                }

                if (memory > maxValue)
                {
                    maxMemory[key] = memory;
                }

                if (memory < minValue)
                {
                    minMemory[key] = memory;
                }

                var result = string.Empty;
                result += "{0}: {1}".Format(reason, PrettyBytes(memory)).Min(30);
                result += "Min: {0}".Format(PrettyBytes(minMemory[key])).Min(20);
                result += "Max: {0}".Format(PrettyBytes(maxMemory[key]));
                GUILayout.Label(result);
            }
        }

        [Serializable]
        private class 时间 : IWindow
        {
            public void Execute(NetworkDebugger item, bool modified)
            {
                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                GUILayout.BeginVertical();

                GUILayout.Label("当前日期:".Min(16) + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss"));
                GUILayout.Label("游戏总帧:".Min(16) + Time.frameCount);
                GUILayout.Label("时间总长:".Min(16) + Time.realtimeSinceStartup.ToString("F"));
                GUILayout.Label("时间流速:".Min(16) + Time.timeScale.ToString("F"));
                GUILayout.Label("游戏时间:".Min(16) + Time.time.ToString("F"));
                GUILayout.Label("游戏间隔:".Min(16) + Time.deltaTime.ToString("F"));
                GUILayout.Label("游戏时间(U):".Min(16) + Time.unscaledTime.ToString("F"));
                GUILayout.Label("游戏间隔(U):".Min(16) + Time.unscaledDeltaTime.ToString("F"));
                GUILayout.Label("物理时间:".Min(16) + Time.fixedTime.ToString("F"));
                GUILayout.Label("物理间隔:".Min(16) + Time.fixedDeltaTime.ToString("F"));
                GUILayout.Label("物理时间(U):".Min(16) + Time.fixedUnscaledTime.ToString("F"));
                GUILayout.Label("物理间隔(U):".Min(16) + Time.fixedUnscaledDeltaTime.ToString("F"));

                GUILayout.EndVertical();
                GUILayout.EndScrollView();

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("0.0x", item.height30))
                {
                    Time.timeScale = 0.0f;
                }

                if (GUILayout.Button("0.1x", item.height30))
                {
                    Time.timeScale = 0.1f;
                }

                if (GUILayout.Button("0.2x", item.height30))
                {
                    Time.timeScale = 0.2f;
                }

                if (GUILayout.Button("0.5x", item.height30))
                {
                    Time.timeScale = 0.5f;
                }

                if (GUILayout.Button("1x", item.height30))
                {
                    Time.timeScale = 1f;
                }

                if (GUILayout.Button("2x", item.height30))
                {
                    Time.timeScale = 2f;
                }

                if (GUILayout.Button("5x ", item.height30))
                {
                    Time.timeScale = 5f;
                }

                if (GUILayout.Button("10x", item.height30))
                {
                    Time.timeScale = 10f;
                }

                GUILayout.EndHorizontal();
            }
        }

        [Serializable]
        private class 系统 : IWindow
        {
            public void Execute(NetworkDebugger item, bool modified)
            {
                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                GUILayout.Label("设备标识: ".Min(16) + SystemInfo.deviceUniqueIdentifier);
                GUILayout.Label("操作系统: ".Min(16) + SystemInfo.operatingSystem);
                GUILayout.Label("设备模式: ".Min(16) + SystemInfo.deviceModel);
                GUILayout.Label("设备名称: ".Min(16) + SystemInfo.deviceName);
                GUILayout.Label("设备类型: ".Min(16) + SystemInfo.deviceType);
                GUILayout.Label("设备内存: ".Min(16) + SystemInfo.systemMemorySize + "MB");
                GUILayout.Label("显卡标识: ".Min(16) + SystemInfo.graphicsDeviceID);
                GUILayout.Label("显卡名称: ".Min(16) + SystemInfo.graphicsDeviceName);
                GUILayout.Label("显卡类型: ".Min(16) + SystemInfo.graphicsDeviceType);
                GUILayout.Label("显卡内存: ".Min(16) + SystemInfo.graphicsMemorySize + "MB");
                GUILayout.Label("处理器: ".Min(16) + SystemInfo.processorType);
                GUILayout.Label("处理器数量: ".Min(16) + SystemInfo.processorCount);
                GUILayout.Label("供应商: ".Min(16) + SystemInfo.graphicsDeviceVendor);
                GUILayout.Label("供应商标识: ".Min(16) + SystemInfo.graphicsDeviceVendorID);
                GUILayout.EndScrollView();

                GUILayout.BeginHorizontal();

                if (GUILayout.Button("0.5x", item.height30))
                {
                    item.screen = new Vector2(3200, 1800);
                }

                if (GUILayout.Button("1.0x", item.height30))
                {
                    item.screen = new Vector2(2560, 1440);
                }

                if (GUILayout.Button("1.5x", item.height30))
                {
                    item.screen = new Vector2(1920, 1080);
                }

                if (GUILayout.Button("2.0x", item.height30))
                {
                    item.screen = new Vector2(1280, 720);
                }

                GUILayout.EndHorizontal();
            }
        }

        [Serializable]
        private class 程序 : IWindow
        {
            public void Execute(NetworkDebugger item, bool modified)
            {
                item.windowView = GUILayout.BeginScrollView(item.windowView, "Box");
                GUILayout.Label("设备分辨率: ".Min(16) + Screen.currentResolution);
                GUILayout.Label("程序分辨率: ".Min(16) + "{0} x {1}".Format(Screen.width, Screen.height));
                GUILayout.Label("屏幕模式: ".Min(16) + Screen.fullScreenMode);
                GUILayout.Label("图形质量: ".Min(16) + QualitySettings.names[QualitySettings.GetQualityLevel()]);
                GUILayout.Label("研发版本: ".Min(16) + Application.unityVersion);
                GUILayout.Label("项目名称: ".Min(16) + Application.productName);
                GUILayout.Label("项目版本: ".Min(16) + Application.version);
                GUILayout.Label("运行平台: ".Min(16) + Application.platform);
                GUILayout.Label("公司名称: ".Min(16) + Application.companyName);
                GUILayout.Label("项目标识: ".Min(16) + Application.identifier);
                GUILayout.Label("网络状态: ".Min(16) + (int)Application.internetReachability switch
                {
                    1 => "当前设备通过 蜂窝移动网络 连接到互联网",
                    2 => "当前设备通过 WiFi 或有线网络连接到互联网",
                    _ => "当前设备无法访问互联网",
                });
                GUILayout.Label("项目路径: ".Min(16) + Application.dataPath);
                GUILayout.Label("存储路径: ".Min(16) + Application.persistentDataPath);
                GUILayout.Label("流动资源路径: ".Min(16) + Application.streamingAssetsPath);
                GUILayout.Label("临时缓存路径: ".Min(16) + Application.temporaryCachePath);

                GUILayout.EndScrollView();

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("重置位置", item.height30))
                {
                    item.rect.position = Vector2.zero;
                }

                if (GUILayout.Button("退出游戏", item.height30))
                {
                    Application.Quit();
                }

                GUILayout.EndHorizontal();
            }
        }
    }

    internal abstract class Debugger : Singleton<Debugger>
    {
        protected readonly PoolData send = new PoolData();
        protected readonly PoolData data = new PoolData();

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
            send.RebuildInternal();
            data.RebuildInternal();
        }

        protected void Reload()
        {
            send.DisposeInternal();
            data.DisposeInternal();
        }

        private void OnClientSend(int serverId, ArraySegment<byte> segment)
        {
            send.client.Add(segment.Count);
        }

        private void OnClientReceive(int serverId, ArraySegment<byte> segment, int pass)
        {
            data.client.Add(segment.Count);
        }

        private void OnServerSend(int clientId, ArraySegment<byte> segment)
        {
            send.server.Add(segment.Count);
        }

        private void OnServerReceive(int clientId, ArraySegment<byte> segment, int pass)
        {
            data.server.Add(segment.Count);
        }

        private void OnSendInternal<T>(T message, int bytes) where T : struct, IMessage
        {
            if (isActiveAndEnabled)
            {
                send.Record(message, Compress.Length((uint)bytes) + bytes);
            }
        }

        private void OnDataInternal<T>(T message, int bytes) where T : struct, IMessage
        {
            if (isActiveAndEnabled)
            {
                data.Record(message, Compress.Length((uint)bytes) + bytes + 2);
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