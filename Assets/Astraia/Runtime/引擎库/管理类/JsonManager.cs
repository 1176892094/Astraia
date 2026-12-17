// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-09-02 17:09:09
// # Recently: 2026-09-06 15:32:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Astraia
{
    public static class JsonManager
    {
        public static void Save<T>(T data, string name)
        {
            var path = LoadPath(name);
            var json = ToJson(data);
            File.WriteAllText(path, json);
        }

        public static void Load<T>(T data, string name)
        {
            var path = LoadPath(name);
            if (!File.Exists(path))
            {
                Save(data, name);
            }

            var json = File.ReadAllText(path);
            FromJson(json, data);
        }

        public static T Load<T>(string name, T data = default)
        {
            var path = LoadPath(name);
            if (!File.Exists(path))
            {
                Save(data, name);
            }

            var json = File.ReadAllText(path);
            return FromJson<T>(json);
        }

        public static void Encrypt<T>(T data, string name)
        {
            var path = LoadPath(name);
            var json = ToJson(data);
            var item = Text.Compress(Text.GetBytes(json));
            File.WriteAllBytes(path, item.Xor());
        }

        public static void Decrypt<T>(T data, string name)
        {
            var path = LoadPath(name);
            if (!File.Exists(path))
            {
                Encrypt(data, name);
            }

            var item = File.ReadAllBytes(path).Xor();
            var json = Text.GetString(Text.Decompress(item));
            FromJson(json, data);
        }

        public static T Decrypt<T>(string name, T data = default)
        {
            var path = LoadPath(name);
            if (!File.Exists(path))
            {
                Encrypt(data, name);
            }

            var item = File.ReadAllBytes(path).Xor();
            var json = Text.GetString(Text.Decompress(item));
            return FromJson<T>(json);
        }

        public static byte[] Xor(this byte[] bytes, uint state = 1176892094)
        {
            for (var i = 0; i < bytes.Length; i++)
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                bytes[i] ^= (byte)(state ^ (state >> 8) ^ (state >> 16) ^ (state >> 24));
            }

            return bytes;
        }

        public static string ComputeHash(string reason)
        {
            using var md5 = MD5.Create();
            using var stream = File.OpenRead(reason);
            var buffer = md5.ComputeHash(stream);
            var result = new StringBuilder(buffer.Length);
            foreach (var hex in buffer)
            {
                result.Append(hex.ToString("X2"));
            }

            return result.ToString();
        }

        private static string LoadPath(string fileName)
        {
            var streamingRoot = Path.Combine(Application.streamingAssetsPath, nameof(JsonManager));
            var streamingName = Path.Combine(streamingRoot, fileName + ".json");
            if (File.Exists(streamingName))
            {
                return streamingName;
            }

            var persistentRoot = Path.Combine(Application.persistentDataPath, nameof(JsonManager));
            var persistentName = Path.GetDirectoryName(fileName);
            var persistentPath = string.IsNullOrEmpty(persistentName) ? persistentRoot : Path.Combine(persistentRoot, persistentName);
            Directory.CreateDirectory(persistentPath);
            return Path.Combine(persistentPath, Path.GetFileName(fileName) + ".json");
        }

        [Serializable]
        private class JsonMapper<T>
        {
            public T value;

            public JsonMapper(T value)
            {
                this.value = value;
            }

            public static bool IsArray
            {
                get
                {
                    if (typeof(T).IsArray)
                    {
                        return true;
                    }

                    if (typeof(T) == typeof(string))
                    {
                        return true;
                    }

                    if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(List<>))
                    {
                        return true;
                    }

                    return typeof(T).IsPrimitive;
                }
            }
        }

        public static string ToJson<T>(T data)
        {
            if (JsonMapper<T>.IsArray)
            {
                return JsonUtility.ToJson(new JsonMapper<T>(data));
            }

            return JsonUtility.ToJson(data);
        }

        public static void FromJson<T>(string json, T data)
        {
            if (JsonMapper<T>.IsArray)
            {
                JsonUtility.FromJsonOverwrite(json, new JsonMapper<T>(data));
            }

            JsonUtility.FromJsonOverwrite(json, data);
        }

        public static T FromJson<T>(string json)
        {
            if (JsonMapper<T>.IsArray)
            {
                return JsonUtility.FromJson<JsonMapper<T>>(json).value;
            }

            return JsonUtility.FromJson<T>(json);
        }
    }
}