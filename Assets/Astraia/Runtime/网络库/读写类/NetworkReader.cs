// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-08-14 22:08:15
// # Recently: 2026-09-06 15:32:39
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

using System;
using System.Collections.Generic;
using System.IO;

namespace Astraia.Net
{
    public static partial class ReaderExtensions
    {
        public static byte ReadByte(this MemoryReader reader)
        {
            return reader.Read<byte>();
        }

        public static byte? ReadByteNullable(this MemoryReader reader)
        {
            return reader.ReadNullable<byte>();
        }

        public static sbyte ReadSByte(this MemoryReader reader)
        {
            return reader.Read<sbyte>();
        }

        public static sbyte? ReadSByteNullable(this MemoryReader reader)
        {
            return reader.ReadNullable<sbyte>();
        }

        public static char ReadChar(this MemoryReader reader)
        {
            return (char)reader.Read<ushort>();
        }

        public static char? ReadCharNullable(this MemoryReader reader)
        {
            return (char?)reader.ReadNullable<ushort>();
        }

        public static bool ReadBool(this MemoryReader reader)
        {
            return reader.Read<byte>() != 0;
        }

        public static bool? ReadBoolNullable(this MemoryReader reader)
        {
            var value = reader.ReadNullable<byte>();
            return value.HasValue ? value.Value != 0 : default(bool?);
        }

        public static short ReadInt16(this MemoryReader reader)
        {
            return reader.Read<short>();
        }

        public static short? ReadInt16Nullable(this MemoryReader reader)
        {
            return reader.ReadNullable<short>();
        }

        public static ushort ReadUInt16(this MemoryReader reader)
        {
            return reader.Read<ushort>();
        }

        public static ushort? ReadUInt16Nullable(this MemoryReader reader)
        {
            return reader.ReadNullable<ushort>();
        }

        public static int ReadInt32(this MemoryReader reader)
        {
            return Compress.ZigZagDecode(reader.ReadUInt32());
        }

        public static int? ReadInt32Nullable(this MemoryReader reader)
        {
            return reader.ReadNullable<int>();
        }

        public static uint ReadUInt32(this MemoryReader reader)
        {
            return Compress.DecodeUInt32(reader);
        }

        public static uint? ReadUInt32Nullable(this MemoryReader reader)
        {
            return reader.ReadNullable<uint>();
        }

        public static long ReadInt64(this MemoryReader reader)
        {
            return Compress.ZigZagDecode(reader.ReadUInt64());
        }

        public static long? ReadInt64Nullable(this MemoryReader reader)
        {
            return reader.ReadNullable<long>();
        }

        public static ulong ReadUInt64(this MemoryReader reader)
        {
            return Compress.DecodeUInt64(reader);
        }

        public static ulong? ReadUInt64Nullable(this MemoryReader reader)
        {
            return reader.ReadNullable<ulong>();
        }

        public static float ReadFloat(this MemoryReader reader)
        {
            return reader.Read<float>();
        }

        public static float? ReadFloatNullable(this MemoryReader reader)
        {
            return reader.ReadNullable<float>();
        }

        public static double ReadDouble(this MemoryReader reader)
        {
            return reader.Read<double>();
        }

        public static double? ReadDoubleNullable(this MemoryReader reader)
        {
            return reader.ReadNullable<double>();
        }

        public static decimal ReadDecimal(this MemoryReader reader)
        {
            return reader.Read<decimal>();
        }

        public static decimal? ReadDecimalNullable(this MemoryReader reader)
        {
            return reader.ReadNullable<decimal>();
        }

        public static string ReadString(this MemoryReader reader)
        {
            var count = reader.ReadUInt16();
            if (count == 0)
            {
                return null;
            }

            count = (ushort)(count - 1);
            if (count > ushort.MaxValue - 1)
            {
                throw new EndOfStreamException("读取字符串过长!");
            }

            var segment = reader.ReadArraySegment(count);
            return Text.GetString(segment.Array, segment.Offset, segment.Count);
        }

        public static byte[] ReadBytes(this MemoryReader reader)
        {
            var count = Compress.DecodeUInt32(reader);
            if (count == 0)
            {
                return null;
            }

            var bytes = new byte[count - 1];
            reader.ReadBytes(bytes, checked((int)(count - 1)));
            return bytes;
        }

        public static ArraySegment<byte> ReadArraySegment(this MemoryReader reader)
        {
            var count = Compress.DecodeUInt32(reader);
            return count == 0 ? default : reader.ReadArraySegment(checked((int)(count - 1)));
        }

        public static Xor32 ReadXor32(this MemoryReader reader)
        {
            return new Xor32(reader.ReadInt32());
        }

        public static Xor64 ReadXor64(this MemoryReader reader)
        {
            return new Xor64(reader.ReadInt64());
        }

        public static Fixation ReadFixation(this MemoryReader reader)
        {
            return new Fixation(reader.ReadInt32());
        }

        public static Position ReadPosition(this MemoryReader reader)
        {
            var x = new Fixation(reader.ReadInt32());
            var y = new Fixation(reader.ReadInt32());
            return new Position(x, y);
        }

        public static NetworkVariable ReadNetworkVariable(this MemoryReader reader)
        {
            return new NetworkVariable(reader.ReadUInt32(), reader.ReadByte());
        }

        public static DateTime ReadDateTime(this MemoryReader reader)
        {
            return new DateTime(reader.ReadInt64());
        }

        public static List<T> ReadList<T>(this MemoryReader reader)
        {
            var count = Compress.DecodeUInt32(reader);
            if (count == 0) return null;

            count--;
            var result = new List<T>(checked((int)count));
            for (var i = 0; i < count; i++)
            {
                result.Add(reader.Invoke<T>());
            }

            return result;
        }

        public static HashSet<T> ReadHashSet<T>(this MemoryReader reader)
        {
            var count = Compress.DecodeUInt32(reader);
            if (count == 0) return null;

            count--;
            var result = new HashSet<T>(checked((int)count));
            for (var i = 0; i < count; i++)
            {
                result.Add(reader.Invoke<T>());
            }

            return result;
        }

        public static T[] ReadArray<T>(this MemoryReader reader)
        {
            var count = Compress.DecodeUInt32(reader);
            if (count == 0) return null;

            count--;
            var result = new T[count];
            for (var i = 0; i < count; i++)
            {
                result[i] = reader.Invoke<T>();
            }

            return result;
        }

        public static Uri ReadUri(this MemoryReader reader)
        {
            var uri = reader.ReadString();
            return string.IsNullOrWhiteSpace(uri) ? null : new Uri(uri);
        }

        public static Type ReadType(this MemoryReader reader)
        {
            var type = reader.ReadString();
            return string.IsNullOrWhiteSpace(type) ? null : type.ToType();
        }
    }
}