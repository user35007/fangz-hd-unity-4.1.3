using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Writes Tools/Icon/FangzHD.ico into the built player's icon resources.
///
/// Unity 4.5 has no player-icon setting for standalone builds, and its exe
/// ships a stock Unity icon. The built player has nine RT_ICON entries
/// (16..256 px) plus RT_GROUP_ICON 103; they are plain 32bpp DIBs, so the
/// generated icon is written straight over those slots. Every entry keeps its
/// exact byte length, which means the resource tree never has to be rebuilt.
/// </summary>
public static class PlayerIcon
{
    const string IconPath = "Tools/Icon/FangzHD.ico";
    const string DefaultExe = "Build/FangzHD.exe";

    [MenuItem("Fangz/Apply Player Icon")]
    public static void ApplyToDefaultBuild()
    {
        if (!File.Exists(DefaultExe))
        {
            Debug.LogError("[PlayerIcon] No player at " + Path.GetFullPath(DefaultExe));
            return;
        }
        Apply(IconPath, DefaultExe);
    }

    struct Section
    {
        public uint VirtualAddress;
        public uint VirtualSize;
        public uint RawPointer;
        public uint RawSize;
    }

    public static void Apply(string iconPath, string exePath)
    {
        if (!File.Exists(iconPath))
        {
            throw new FileNotFoundException("[PlayerIcon] icon not found", iconPath);
        }

        List<byte[]> blobs = ReadIco(iconPath);
        byte[] file = File.ReadAllBytes(exePath);

        int peOffset = (int)ReadUInt32(file, 0x3C);
        int sectionCount = ReadUInt16(file, peOffset + 6);
        int optionalHeader = peOffset + 24;
        int optionalHeaderSize = ReadUInt16(file, peOffset + 20);

        bool pe32Plus = ReadUInt16(file, optionalHeader) == 0x20B;
        int dataDir = optionalHeader + (pe32Plus ? 112 : 96);
        int resourceDir = dataDir + 2 * 8;
        uint resourceRva = ReadUInt32(file, resourceDir);
        if (resourceRva == 0)
        {
            throw new InvalidDataException("[PlayerIcon] player has no resource section");
        }

        Section[] sections = new Section[sectionCount];
        int sectionHeader = optionalHeader + optionalHeaderSize;
        for (int i = 0; i < sectionCount; i++)
        {
            Section s = new Section();
            s.VirtualSize = ReadUInt32(file, sectionHeader + i * 40 + 8);
            s.VirtualAddress = ReadUInt32(file, sectionHeader + i * 40 + 12);
            s.RawSize = ReadUInt32(file, sectionHeader + i * 40 + 16);
            s.RawPointer = ReadUInt32(file, sectionHeader + i * 40 + 20);
            sections[i] = s;
        }

        int resourceBase = RvaToOffset(sections, resourceRva);

        // Walk type -> name -> language and remember where each leaf lives.
        List<int[]> leaves = new List<int[]>();   // [typeId, nameId, dataEntryOffset]
        Walk(file, resourceBase, 0, 0, 0, leaves);

        Dictionary<int, int> iconEntries = new Dictionary<int, int>();
        int groupEntry = -1;
        for (int i = 0; i < leaves.Count; i++)
        {
            int type = leaves[i][0];
            int name = leaves[i][1];
            if (type == 3)
            {
                iconEntries[name] = leaves[i][2];
            }
            else if (type == 14 && name == 103)
            {
                groupEntry = leaves[i][2];
            }
        }
        if (groupEntry < 0)
        {
            throw new InvalidDataException("[PlayerIcon] RT_GROUP_ICON 103 not found");
        }

        List<int> ids = new List<int>(iconEntries.Keys);
        ids.Sort();
        if (ids.Count != blobs.Count)
        {
            throw new InvalidDataException(
                "[PlayerIcon] player has " + ids.Count + " icon slots, the .ico has " + blobs.Count);
        }

        for (int i = 0; i < ids.Count; i++)
        {
            int entry = iconEntries[ids[i]];
            uint rva = ReadUInt32(file, entry);
            uint size = ReadUInt32(file, entry + 4);
            byte[] blob = blobs[i];
            if (blob.Length != size)
            {
                throw new InvalidDataException(
                    "[PlayerIcon] slot " + ids[i] + " wants " + size + " bytes, generated " + blob.Length);
            }
            int offset = RvaToOffset(sections, rva);
            Buffer.BlockCopy(blob, 0, file, offset, blob.Length);
        }

        // RT_GROUP_ICON is a GRPICONDIR: header plus 14 bytes per image.
        int groupRva = (int)ReadUInt32(file, groupEntry);
        int groupSize = (int)ReadUInt32(file, groupEntry + 4);
        int groupOffset = RvaToOffset(sections, (uint)groupRva);
        int expected = 6 + 14 * ids.Count;
        if (groupSize != expected)
        {
            throw new InvalidDataException(
                "[PlayerIcon] group record is " + groupSize + " bytes, expected " + expected);
        }
        WriteUInt16(file, groupOffset + 4, (ushort)ids.Count);
        int cursor = groupOffset + 6;
        for (int i = 0; i < ids.Count; i++)
        {
            int size = blobs[i].Length;
            int edge = (int)ReadUInt32(blobs[i], 4);       // biWidth of the DIB
            file[cursor + 0] = (byte)(edge >= 256 ? 0 : edge);
            file[cursor + 1] = (byte)(edge >= 256 ? 0 : edge);
            file[cursor + 2] = 0;                          // colour count
            file[cursor + 3] = 0;
            WriteUInt16(file, cursor + 4, 1);               // planes
            WriteUInt16(file, cursor + 6, 32);              // bit depth
            WriteUInt32(file, cursor + 8, (uint)size);
            WriteUInt16(file, cursor + 12, (ushort)ids[i]);
            cursor += 14;
        }

        string temp = exePath + ".icon-tmp";
        File.WriteAllBytes(temp, file);
        File.Copy(temp, exePath, true);
        File.Delete(temp);

        Debug.Log("[PlayerIcon] Wrote " + blobs.Count + " icon sizes into " + Path.GetFullPath(exePath));
    }

    static List<byte[]> ReadIco(string path)
    {
        byte[] data = File.ReadAllBytes(path);
        int count = ReadUInt16(data, 4);
        if (ReadUInt16(data, 0) != 0 || ReadUInt16(data, 2) != 1)
        {
            throw new InvalidDataException("[PlayerIcon] not an .ico file: " + path);
        }

        List<byte[]> blobs = new List<byte[]>();
        for (int i = 0; i < count; i++)
        {
            int entry = 6 + i * 16;
            uint size = ReadUInt32(data, entry + 8);
            uint offset = ReadUInt32(data, entry + 12);
            byte[] blob = new byte[size];
            Buffer.BlockCopy(data, (int)offset, blob, 0, (int)size);
            blobs.Add(blob);
        }
        return blobs;
    }

    // Resource directory levels: type, name, language. Leaves carry the data
    // entry (RVA, size, codepage, reserved) that points at the image bytes.
    static void Walk(byte[] file, int baseOffset, int dirOffset, int type, int name,
                     List<int[]> leaves)
    {
        int named = ReadUInt16(file, baseOffset + dirOffset + 12);
        int ids = ReadUInt16(file, baseOffset + dirOffset + 14);
        for (int i = 0; i < named + ids; i++)
        {
            int entry = baseOffset + dirOffset + 16 + i * 8;
            uint label = ReadUInt32(file, entry);
            uint target = ReadUInt32(file, entry + 4);
            int labelId = (label & 0x80000000) != 0 ? -1 : (int)label;   // strings unused here
            int next = (int)(target & 0x7FFFFFFF);

            if ((label & 0x80000000) != 0)
            {
                continue;
            }
            if ((target & 0x80000000) != 0)
            {
                if (type == 0)
                {
                    Walk(file, baseOffset, next, labelId, 0, leaves);
                }
                else if (name == 0)
                {
                    Walk(file, baseOffset, next, type, labelId, leaves);
                }
                else
                {
                    Walk(file, baseOffset, next, type, name, leaves);
                }
            }
            else if (type != 0)
            {
                leaves.Add(new int[] { type, name == 0 ? labelId : name, baseOffset + next });
            }
        }
    }

    static int RvaToOffset(Section[] sections, uint rva)
    {
        for (int i = 0; i < sections.Length; i++)
        {
            uint span = Math.Max(sections[i].VirtualSize, sections[i].RawSize);
            if (rva >= sections[i].VirtualAddress && rva < sections[i].VirtualAddress + span)
            {
                return (int)(sections[i].RawPointer + (rva - sections[i].VirtualAddress));
            }
        }
        throw new InvalidDataException("[PlayerIcon] RVA " + rva.ToString("x") + " is not in any section");
    }

    static ushort ReadUInt16(byte[] b, int at)
    {
        return (ushort)(b[at] | (b[at + 1] << 8));
    }

    static uint ReadUInt32(byte[] b, int at)
    {
        return (uint)(b[at] | (b[at + 1] << 8) | (b[at + 2] << 16) | (b[at + 3] << 24));
    }

    static void WriteUInt16(byte[] b, int at, ushort value)
    {
        b[at] = (byte)value;
        b[at + 1] = (byte)(value >> 8);
    }

    static void WriteUInt32(byte[] b, int at, uint value)
    {
        b[at] = (byte)value;
        b[at + 1] = (byte)(value >> 8);
        b[at + 2] = (byte)(value >> 16);
        b[at + 3] = (byte)(value >> 24);
    }
}
