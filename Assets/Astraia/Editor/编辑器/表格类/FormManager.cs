// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-01-19 13:01:40
// # Recently: 2026-09-06 15:32:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System.Collections.Generic;
using System.IO;

namespace Astraia
{
    internal static partial class FormManager
    {
        private static readonly List<(string, string[,])> Sheets = new List<(string, string[,])>();
        private static readonly List<string> Items = new List<string>();
        private static bool IsLoading;

        private const int NAME_LINE = 1;
        private const int TYPE_LINE = 2;
        private const int DATA_LINE = 3;

        static FormManager()
        {
            Items.Add("bool");
            Items.Add("char");
            Items.Add("byte");
            Items.Add("sbyte");
            Items.Add("short");
            Items.Add("ushort");
            Items.Add("int");
            Items.Add("uint");
            Items.Add("long");
            Items.Add("ulong");
            Items.Add("float");
            Items.Add("double");
            Items.Add("string");
            Items.Add("Color32");
            Items.Add("Vector2");
            Items.Add("Vector3");
            Items.Add("Vector4");
            Items.Add("Vector2Int");
            Items.Add("Vector3Int");
        }

        private static bool IsBasic(string assetType)
        {
            if (string.IsNullOrEmpty(assetType))
            {
                return false;
            }

            assetType = assetType.Trim();
            if (assetType.EndsWith(":enum") || assetType.EndsWith(":enum[]"))
            {
                return true;
            }

            foreach (var basic in Items)
            {
                if (assetType.Equals(basic))
                {
                    return true;
                }
            }

            if (!assetType.EndsWith("[]"))
            {
                return false;
            }

            assetType = assetType.Substring(0, assetType.IndexOf('['));
            foreach (var basic in Items)
            {
                if (assetType.Equals(basic))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsStruct(string assetType)
        {
            if (string.IsNullOrEmpty(assetType))
            {
                return false;
            }

            assetType = assetType.Trim();
            if (assetType.StartsWith("{") && assetType.EndsWith("}"))
            {
                return true;
            }

            if (assetType.StartsWith("{") && assetType.EndsWith("}[]"))
            {
                return true;
            }

            return false;
        }

        private static bool IsSupport(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath))
            {
                return false;
            }

            if (Path.GetFileName(assetPath).Contains("~$"))
            {
                return false;
            }

            return Path.GetExtension(assetPath).ToLower() is ".xlsx" or ".xlsm";
        }
    }
}