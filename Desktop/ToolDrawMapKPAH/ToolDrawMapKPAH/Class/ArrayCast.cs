using System;

// Token: 0x020000F8 RID: 248
public class ArrayCast
{
    // Token: 0x06000C62 RID: 3170 RVA: 0x000A80DC File Offset: 0x000A62DC
    public static sbyte[] cast(byte[] data)
    {
        sbyte[] array = new sbyte[data.Length];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = (sbyte)data[i];
        }
        return array;
    }

    // Token: 0x06000C63 RID: 3171 RVA: 0x000A8110 File Offset: 0x000A6310
    public static byte[] cast(sbyte[] data)
    {
        byte[] array = new byte[data.Length];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = (byte)data[i];
        }
        return array;
    }

    // Token: 0x06000C64 RID: 3172 RVA: 0x000A8144 File Offset: 0x000A6344
    public static char[] ToCharArray(sbyte[] data)
    {
        char[] array = new char[data.Length];
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = (char)data[i];
        }
        return array;
    }
}
