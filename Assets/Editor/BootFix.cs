using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Makes the built player load FangzBootFix.dll before any engine code runs.
///
/// Unity 4.5 shows its 320x240 startup window for a moment before resizing it
/// to the configured resolution; until the first Direct3D frame is presented
/// that window is an empty white rectangle. Managed code starts far too late
/// to hide it, and Unity 4.5 does not auto-load native plugins, so the player
/// executable is given a tiny entry-point stub:
///
///     sub  rsp, 0x28
///     lea  rcx, ["FangzBootFix.dll"]
///     call [LoadLibraryA]
///     add  rsp, 0x28
///     jmp  original entry point
///
/// The stub lives in an int3 code cave inside .text and only uses rip-relative
/// operands, so it is safe with ASLR. FangzBootFix.dll then subclasses the
/// window and suppresses the small show until the real size is applied.
/// </summary>
public static class BootFix
{
    const string NativeDll = "Assets/Plugins/x86_64/FangzBootFix.dll";
    static readonly byte[] DllNameBytes = Encoding.ASCII.GetBytes("FangzBootFix.dll\0");

    [MenuItem("Fangz/Apply Boot Fix")]
    public static void ApplyToDefaultBuild()
    {
        Apply("Build/FangzHD.exe");
    }

    public static void Apply(string exePath)
    {
        if (!File.Exists(exePath))
        {
            throw new FileNotFoundException("[BootFix] player not found", exePath);
        }

        byte[] file = File.ReadAllBytes(exePath);
        int peOffset = (int)ReadUInt32(file, 0x3C);
        int sectionCount = ReadUInt16(file, peOffset + 6);
        int optionalHeader = peOffset + 24;
        int optionalHeaderSize = ReadUInt16(file, peOffset + 20);
        bool pe32Plus = ReadUInt16(file, optionalHeader) == 0x20B;
        int dataDir = optionalHeader + (pe32Plus ? 112 : 96);
        int sectionHeader = optionalHeader + optionalHeaderSize;

        int entry = (int)ReadUInt32(file, optionalHeader + 16);

        // Locate .text and the LoadLibraryA import slot.
        int textHeader = -1;
        for (int i = 0; i < sectionCount; i++)
        {
            int h = sectionHeader + i * 40;
            string name = Encoding.ASCII.GetString(file, h, 8).TrimEnd('\0');
            if (name == ".text")
            {
                textHeader = h;
                break;
            }
        }
        if (textHeader < 0)
        {
            throw new InvalidDataException("[BootFix] no .text section");
        }

        uint textRva = ReadUInt32(file, textHeader + 12);
        uint textRaw = ReadUInt32(file, textHeader + 20);
        uint textRawSize = ReadUInt32(file, textHeader + 16);

        // Already patched? The stub is the only place this name appears.
        if (IndexOf(file, DllNameBytes, (int)textRaw, (int)textRawSize) >= 0)
        {
            Debug.Log("[BootFix] player already patched");
            CopyDll(exePath);
            return;
        }

        uint loadLibraryIat = FindImport(file, dataDir, "LoadLibraryA", pe32Plus);
        if (loadLibraryIat == 0)
        {
            throw new InvalidDataException("[BootFix] LoadLibraryA is not imported");
        }

        int need = 0x1A + DllNameBytes.Length;
        int cave = FindCave(file, textRaw, textRawSize, need);
        if (cave < 0)
        {
            throw new InvalidDataException("[BootFix] no " + need + "-byte code cave in .text");
        }
        uint caveRva = textRva + (uint)(cave - (int)textRaw);

        byte[] stub = BuildStub(caveRva, entry, loadLibraryIat);
        Buffer.BlockCopy(stub, 0, file, cave, stub.Length);
        WriteUInt32(file, optionalHeader + 16, caveRva);

        string temp = exePath + ".boot-tmp";
        File.WriteAllBytes(temp, file);
        File.Copy(temp, exePath, true);
        File.Delete(temp);

        CopyDll(exePath);
        Debug.Log("[BootFix] entry stub at RVA 0x" + caveRva.ToString("x")
            + ", player loads FangzBootFix.dll at startup");
    }

    static void CopyDll(string exePath)
    {
        if (!File.Exists(NativeDll))
        {
            throw new FileNotFoundException("[BootFix] native plugin not built", NativeDll);
        }
        string target = Path.Combine(Path.GetDirectoryName(exePath), "FangzBootFix.dll");
        File.Copy(NativeDll, target, true);
        Debug.Log("[BootFix] copied " + Path.GetFullPath(target));
    }

    static byte[] BuildStub(uint caveRva, int entry, uint loadLibraryIat)
    {
        byte[] stub = new byte[0x1A + DllNameBytes.Length];
        int i = 0;
        stub[i++] = 0x48; stub[i++] = 0x83; stub[i++] = 0xEC; stub[i++] = 0x28; // sub rsp,0x28
        stub[i++] = 0x48; stub[i++] = 0x8D; stub[i++] = 0x0D;                  // lea rcx,[rip+..]
        WriteInt32(stub, 7, (int)(0x1A - 0x0B));
        i += 4;
        stub[i++] = 0xFF; stub[i++] = 0x15;                                    // call [rip+..]
        WriteInt32(stub, 0x0B + 2, (int)((long)loadLibraryIat - (caveRva + 0x11)));
        i += 4;
        stub[i++] = 0x48; stub[i++] = 0x83; stub[i++] = 0xC4; stub[i++] = 0x28; // add rsp,0x28
        stub[i++] = 0xE9;                                                      // jmp entry
        WriteInt32(stub, 0x15 + 1, (int)((long)entry - (caveRva + 0x1A)));
        i += 4;
        Buffer.BlockCopy(DllNameBytes, 0, stub, 0x1A, DllNameBytes.Length);
        return stub;
    }

    // Returns the raw file offset of an int3 run, or -1.
    static int FindCave(byte[] file, uint rawStart, uint rawSize, int need)
    {
        int start = (int)rawStart;
        int end = start + (int)rawSize;
        int i = start;
        while (i < end)
        {
            if (file[i] != 0xCC)
            {
                i++;
                continue;
            }
            int j = i;
            while (j < end && file[j] == 0xCC)
            {
                j++;
            }
            if (j - i >= need)
            {
                return i;
            }
            i = j;
        }
        return -1;
    }

    static uint FindImport(byte[] file, int dataDir, string name, bool pe32Plus)
    {
        uint importRva = ReadUInt32(file, dataDir + 8);
        if (importRva == 0)
        {
            return 0;
        }
        int thunkSize = pe32Plus ? 8 : 4;
        int descriptor = (int)ImportRvaToOffset(file, importRva);
        while (true)
        {
            uint originalFirstThunk = ReadUInt32(file, descriptor);
            uint firstThunk = ReadUInt32(file, descriptor + 16);
            if (firstThunk == 0)
            {
                return 0;
            }
            int thunk = (int)ImportRvaToOffset(file,
                originalFirstThunk != 0 ? originalFirstThunk : firstThunk);
            for (int index = 0; ; index++)
            {
                ulong value = ReadThunk(file, thunk + index * thunkSize, pe32Plus);
                if (value == 0)
                {
                    break;
                }
                ulong highBit = pe32Plus ? 0x8000000000000000UL : 0x80000000UL;
                if ((value & highBit) != 0)
                {
                    continue;   // imported by ordinal
                }
                int hint = (int)ImportRvaToOffset(file, (uint)(value & 0x7FFFFFFF));
                string imported = ReadAscii(file, hint + 2);
                if (imported == name)
                {
                    return firstThunk + (uint)(index * thunkSize);
                }
            }
            descriptor += 20;
        }
    }

    static ulong ReadThunk(byte[] file, int at, bool pe32Plus)
    {
        if (pe32Plus)
        {
            return ReadUInt32(file, at) | ((ulong)ReadUInt32(file, at + 4) << 32);
        }
        return ReadUInt32(file, at);
    }

    // Minimal RVA -> file offset using the section table.
    static long ImportRvaToOffset(byte[] file, uint rva)
    {
        int peOffset = (int)ReadUInt32(file, 0x3C);
        int sectionCount = ReadUInt16(file, peOffset + 6);
        int optionalHeader = peOffset + 24;
        int optionalHeaderSize = ReadUInt16(file, peOffset + 20);
        int sectionHeader = optionalHeader + optionalHeaderSize;
        for (int i = 0; i < sectionCount; i++)
        {
            int h = sectionHeader + i * 40;
            uint va = ReadUInt32(file, h + 12);
            uint rawSize = ReadUInt32(file, h + 16);
            uint raw = ReadUInt32(file, h + 20);
            uint virtualSize = ReadUInt32(file, h + 8);
            uint span = Math.Max(virtualSize, rawSize);
            if (rva >= va && rva < va + span)
            {
                return raw + (rva - va);
            }
        }
        throw new InvalidDataException("[BootFix] RVA 0x" + rva.ToString("x") + " is not in any section");
    }

    static string ReadAscii(byte[] file, int at)
    {
        int end = at;
        while (end < file.Length && file[end] != 0)
        {
            end++;
        }
        return Encoding.ASCII.GetString(file, at, end - at);
    }

    static int IndexOf(byte[] haystack, byte[] needle, int start, int length)
    {
        int limit = start + length - needle.Length;
        for (int i = start; i <= limit; i++)
        {
            int j = 0;
            while (j < needle.Length && haystack[i + j] == needle[j])
            {
                j++;
            }
            if (j == needle.Length)
            {
                return i;
            }
        }
        return -1;
    }

    static ushort ReadUInt16(byte[] b, int at)
    {
        return (ushort)(b[at] | (b[at + 1] << 8));
    }

    static uint ReadUInt32(byte[] b, int at)
    {
        return (uint)(b[at] | (b[at + 1] << 8) | (b[at + 2] << 16) | (b[at + 3] << 24));
    }

    static void WriteUInt32(byte[] b, int at, uint value)
    {
        b[at] = (byte)value;
        b[at + 1] = (byte)(value >> 8);
        b[at + 2] = (byte)(value >> 16);
        b[at + 3] = (byte)(value >> 24);
    }

    static void WriteInt32(byte[] b, int at, int value)
    {
        WriteUInt32(b, at, (uint)value);
    }
}

