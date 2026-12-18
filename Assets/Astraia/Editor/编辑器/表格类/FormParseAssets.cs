// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-07-04 22:07:04
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Astraia
{
    internal static partial class FormManager
    {
        public static async Task WriteAssets(string filePaths)
        {
            try
            {
                var watch = Stopwatch.StartNew();
                var formPath = new List<string>();
                var formData = Directory.GetFiles(filePaths);
                foreach (var data in formData)
                {
                    if (IsSupport(data))
                    {
                        formPath.Add(data);
                    }
                }

                var formItem = new Dictionary<string, List<string[]>>();
                foreach (var excelPath in formPath)
                {
                    var items = LoadAssets(excelPath);
                    foreach (var item in items)
                    {
                        if (!formItem.ContainsKey(item.Key))
                        {
                            formItem.Add(item.Key, item.Value);
                        }
                    }
                }

                var progress = 0F;
                foreach (var data in formItem)
                {
                    await WriteAssets(data.Key, data.Value);
                    EditorUtility.DisplayProgressBar(data.Key, "", ++progress / formItem.Count);
                }

                watch.Stop();
                Debug.Log("自动生成资源完成。耗时: {0}秒".Format((watch.ElapsedMilliseconds / 1000F).ToString("F").Color("G")));
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
            }
            finally
            {
                IsLoading = false;
                DataManager.LoadDataTable();
            }
        }

        private static Dictionary<string, List<string[]>> LoadAssets(string path)
        {
            if (!IsLoading)
            {
                Form.LoadDataTable(path, Sheets);
            }

            var dataTable = new Dictionary<string, List<string[]>>();
            foreach (var (sheetName, sheetData) in Sheets)
            {
                var row = sheetData.GetLength(1);
                var column = sheetData.GetLength(0);
                var columns = new List<int>(column);
                for (var x = 0; x < column; x++)
                {
                    var name = sheetData[x, NAME_LINE];
                    var type = sheetData[x, TYPE_LINE];
                    if (!string.IsNullOrEmpty(name))
                    {
                        if (IsStruct(type))
                        {
                            columns.Add(x);
                        }
                        else if (IsBasic(type))
                        {
                            columns.Add(x);
                        }
                    }
                }

                if (columns.Count == 0)
                {
                    continue;
                }

                var copies = new List<string[]>();
                for (var y = DATA_LINE; y < row; ++y)
                {
                    var rows = new string[columns.Count];
                    for (var x = 0; x < columns.Count; ++x)
                    {
                        var value = sheetData[columns[x], y];
                        if (value != null)
                        {
                            rows[x] = value;
                        }
                        else
                        {
                            rows[x] = string.Empty;
                        }
                    }

                    copies.Add(rows);
                }

                if (copies.Count > 0)
                {
                    dataTable.Add(sheetName, copies);
                }
            }

            return dataTable;
        }

        private static async Task WriteAssets(string sheetName, List<string[]> scripts)
        {
            var filePath = GlobalSetting.PATH_C.Format(sheetName);
            if (!File.Exists(filePath))
            {
                return;
            }

            filePath = Path.GetDirectoryName(GlobalSetting.ASSETS.Format(sheetName));
            if (!string.IsNullOrEmpty(filePath) && !Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }

            filePath = GlobalSetting.ASSETS.Format(sheetName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var instance = (IDataTable)ScriptableObject.CreateInstance(GlobalSetting.SCRIPT.Format(sheetName));
            if (instance != null)
            {
                var property = instance.Type.GetProperties(Find.Instance).FirstOrDefault(t => t.HasAttribute<PrimaryAttribute>());
                if (property != null)
                {
                    await Task.Run(() =>
                    {
                        foreach (var nodes in scripts)
                        {
                            if (!nodes[0].IsNullOrEmpty())
                            {
                                instance.Load(property.Name, property.PropertyType, nodes);
                            }
                        }
                    });
                    AssetDatabase.CreateAsset((ScriptableObject)instance, filePath);
                }
            }
        }
    }
}