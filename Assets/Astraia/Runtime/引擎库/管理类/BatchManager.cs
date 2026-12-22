// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-02 17:09:50
// # Recently: 2026-09-06 15:32:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Astraia
{
    public static partial class AssetManager
    {
        private const int CLIENT = 1;
        private const int STREAM = 2;
        private const int SERVER = 3;

        public static event Action<long> OnLoadBatch;
        public static event Action<string, long> OnBatchUpdate;
        public static event Action<string, bool> OnBatchComplete;

        internal static async void Update()
        {
            Directory.CreateDirectory(GlobalSetting.PersistentData);

            var clientResult = await LoadManifestFromClientAsync(CLIENT);
            var streamResult = await LoadManifestFromStreamAsync(STREAM);
            var serverResult = await LoadManifestFromServerAsync(SERVER);

            verified = SelectManifest(streamResult, clientResult, serverResult);
            if (verified.Id <= CLIENT)
            {
                OnBatchComplete?.Invoke("启动本地资源加载。", false);
                return;
            }

            if (clientResult.Version > verified.Version)
            {
                OnBatchComplete?.Invoke("本地资源无需更新。", true);
                return;
            }

            var toDownload = new Dictionary<string, Bundle>();
            var toDelete = new List<string>();

            var clientData = clientResult.Bundles;
            foreach (var (name, bundle) in verified.Bundles)
            {
                if (clientData.TryGetValue(name, out var clientBundle))
                {
                    if (bundle.Hash != clientBundle.Hash)
                    {
                        toDownload.Add(name, bundle);
                    }

                    clientData.Remove(name);
                }
                else
                {
                    toDownload.Add(name, bundle);
                }
            }

            toDelete.AddRange(clientData.Keys);
            OnLoadBatch?.Invoke(toDownload.Values.Sum(download => download.Size));

            foreach (var delete in toDelete)
            {
                var path = BuildPersistentPath(delete);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }

            var success = await DownloadBundlesAsync(verified.Id, toDownload);
            if (success)
            {
                await SaveManifestToPersistentAsync(verified);
                OnBatchComplete?.Invoke(verified.Id == SERVER ? "更新完成！" : "本地资源无需更新。", true);
            }
            else
            {
                OnBatchComplete?.Invoke("更新失败！", true);
            }
        }

        private static async Task<bool> DownloadBundlesAsync(int id, Dictionary<string, Bundle> toDownload)
        {
            try
            {
                if (toDownload.Count == 0)
                {
                    return true;
                }

                var downloadTasks = new List<Task<bool>>();
                var downloadBytes = new Dictionary<string, long>();

                using var semaphore = new SemaphoreSlim(5);
                foreach (var name in toDownload.Keys)
                {
                    downloadTasks.Add(DownloadBundleAsync(id, name, downloadBytes, semaphore));
                }

                var successes = await Task.WhenAll(downloadTasks);
                return successes.All(success => success);
            }
            catch
            {
                return false;
            }
        }

        private static async Task<bool> DownloadBundleAsync(int id, string name, Dictionary<string, long> downloadBytes, SemaphoreSlim semaphore)
        {
            await semaphore.WaitAsync();
            try
            {
                for (var retry = 0; retry < 5; retry++)
                {
                    if (retry > 0)
                    {
                        await Task.Delay(200 * retry);
                    }

                    var path = id == SERVER ? BuildRemotePath(name) : BuildStreamingPath(name);
                    var data = await ReadBundleDataAsync(id, name, path, downloadBytes);
                    if (data != null && data.Length != 0)
                    {
                        await File.WriteAllBytesAsync(BuildPersistentPath(name), data);
                        return true;
                    }
                }

                Log.Warn("请求服务器下载 {0} 失败!\n".Format(name));
                return false;
            }
            finally
            {
                semaphore.Release();
            }
        }

        private static async Task<byte[]> ReadBundleDataAsync(int id, string name, string path, Dictionary<string, long> downloadBytes)
        {
            if (id == SERVER)
            {
                using var request = UnityWebRequest.Get(path);
                var operation = request.SendWebRequest();

                while (!operation.isDone)
                {
                    downloadBytes[name] = (long)request.downloadedBytes;
                    OnBatchUpdate?.Invoke(name, downloadBytes.Values.Sum());

                    await Task.Yield();
                }

                downloadBytes[name] = (long)request.downloadedBytes;
                OnBatchUpdate?.Invoke(name, downloadBytes.Values.Sum());
                return request.result == UnityWebRequest.Result.Success ? request.downloadHandler.data : null;
            }

            return await ReadDataAsync(path);
        }

        private static string BuildRemotePath(string name)
        {
            return GlobalSetting.ServerDataPath.Format(name);
        }

        private static string BuildStreamingPath(string name)
        {
            return GlobalSetting.StreamingAsset.Format(name);
        }

        private static string BuildPersistentPath(string name)
        {
            return GlobalSetting.PersistentPath.Format(name);
        }

        private static async Task SaveManifestToPersistentAsync(Verified verified)
        {
            var json = JsonManager.ToJson(new Package(verified.Version, verified.Bundles.Values.ToList()));
            var path = GlobalSetting.PersistentPath.Format(GlobalSetting.VERIFY);
            await File.WriteAllTextAsync(path, json);
        }

        private static async Task<byte[]> ReadDataAsync(string path)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var request = UnityWebRequest.Get(path);
            await request.SendWebRequest();
            return request.result == UnityWebRequest.Result.Success ? request.downloadHandler.data : null;
#else
            return File.Exists(path) ? await File.ReadAllBytesAsync(path) : null;
#endif
        }

        private static async Task<string> ReadTextAsync(string path)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var request = UnityWebRequest.Get(path);
            await request.SendWebRequest();
            return request.result == UnityWebRequest.Result.Success ? request.downloadHandler.text : null;
#else
            return File.Exists(path) ? await File.ReadAllTextAsync(path) : null;
#endif
        }

        private static async Task<Verified> LoadManifestFromClientAsync(int id)
        {
            var path = GlobalSetting.PersistentPath.Format(GlobalSetting.VERIFY);
            var json = File.Exists(path) ? await File.ReadAllTextAsync(path) : null;
            return LoadManifestFromJson(id, json);
        }

        private static async Task<Verified> LoadManifestFromStreamAsync(int id)
        {
            var path = GlobalSetting.StreamingAsset.Format(GlobalSetting.VERIFY);
            var json = await ReadTextAsync(path);
            return LoadManifestFromJson(id, json);
        }

        private static async Task<Verified> LoadManifestFromServerAsync(int id)
        {
            if (GlobalSetting.Instance.AssetSetting != AssetSetting.Remote)
            {
                return default;
            }

            var path = GlobalSetting.ServerListData.Format(GlobalSetting.VERIFY);
            var json = string.Empty;
            try
            {
                for (var i = 0; i < 5; i++)
                {
                    using var request = UnityWebRequest.Get(path);
                    request.timeout = 5;
                    await request.SendWebRequest();
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        Log.Warn("请求服务器下载 {0} 失败!\n".Format(GlobalSetting.VERIFY));
                        await Task.Delay(200);
                        continue;
                    }

                    json = request.downloadHandler.text;
                    break;
                }

                return LoadManifestFromJson(id, json);
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("{0}\n{1}\n{2}".Format(path, json, e));
            }
        }

        private static Verified LoadManifestFromJson(int id, string json)
        {
            var bundles = new Dictionary<string, Bundle>();
            if (string.IsNullOrEmpty(json))
            {
                return new Verified(0, 0, bundles);
            }

            var result = JsonManager.FromJson<Package>(json);

            if (result.Bundles != null)
            {
                foreach (var bundle in result.Bundles)
                {
                    bundles[bundle.Name] = bundle;
                }
            }

            return new Verified(id, result.Version, bundles);
        }

        private static Verified SelectManifest(Verified stream, Verified client, Verified server)
        {
            if (server.Id != 0)
            {
                return server.Version > stream.Version ? server : stream;
            }

            if (client.Id != 0)
            {
                return client.Version > stream.Version ? client : stream;
            }

            return stream.Id != 0 ? stream : default;
        }
    }

    internal readonly struct Verified
    {
        public readonly int Id;
        public readonly int Version;
        public readonly Dictionary<string, Bundle> Bundles;

        public Verified(int id, int version, Dictionary<string, Bundle> bundles)
        {
            Id = id;
            Version = version;
            Bundles = bundles;
        }
    }

    [Serializable]
    internal struct Package
    {
        public int Version;
        public List<Bundle> Bundles;

        public Package(int version, List<Bundle> bundles)
        {
            Version = version;
            Bundles = bundles;
        }
    }

    [Serializable]
    internal struct Bundle
    {
        public long Size;
        public string Name;
        public string Hash;

        public Bundle(long size, string name, string hash)
        {
            Size = size;
            Name = name;
            Hash = hash;
        }
    }
}