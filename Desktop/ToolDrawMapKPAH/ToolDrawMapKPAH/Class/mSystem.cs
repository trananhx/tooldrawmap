using System;
using System.Text;
using UnityEngine;

// Token: 0x02000114 RID: 276
public class mSystem
{
    // Token: 0x06000D32 RID: 3378 RVA: 0x000ABCC0 File Offset: 0x000A9EC0
    public static void arraycopy(sbyte[] scr, int scrPos, sbyte[] dest, int destPos, int lenght)
    {
        Array.Copy(scr, scrPos, dest, destPos, lenght);
    }

    // Token: 0x06000D33 RID: 3379 RVA: 0x000ABCD0 File Offset: 0x000A9ED0
    public static long getCurrentTimeMillis()
    {
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (DateTime.UtcNow.Ticks - dateTime.Ticks) / 10000L;
    }

    // Token: 0x06000D34 RID: 3380 RVA: 0x000ABD10 File Offset: 0x000A9F10
    public static long currentTimeMillis()
    {
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        return (DateTime.UtcNow.Ticks - dateTime.Ticks) / 10000L;
    }

    // Token: 0x06000D35 RID: 3381 RVA: 0x000ABD50 File Offset: 0x000A9F50
    public static void arrayReplace(sbyte[] scr, int scrPos, ref sbyte[] dest, int destPos, int lenght)
    {
        if (scr == null || dest == null || scrPos + lenght > scr.Length)
        {
            return;
        }
        sbyte[] array = new sbyte[dest.Length + lenght];
        for (int i = 0; i < destPos; i++)
        {
            array[i] = dest[i];
        }
        for (int j = destPos; j < destPos + lenght; j++)
        {
            array[j] = scr[scrPos + j - destPos];
        }
        for (int k = destPos + lenght; k < array.Length; k++)
        {
            array[k] = dest[destPos + k - lenght];
        }
    }

    // Token: 0x06000D36 RID: 3382 RVA: 0x000ABDE0 File Offset: 0x000A9FE0
    public static sbyte[] convertToSbyte(byte[] scr)
    {
        sbyte[] array = new sbyte[scr.Length];
        for (int i = 0; i < scr.Length; i++)
        {
            array[i] = (sbyte)scr[i];
        }
        return array;
    }

    // Token: 0x06000D37 RID: 3383 RVA: 0x000ABE14 File Offset: 0x000AA014
    public static sbyte[] convertToSbyte(string scr)
    {
        ASCIIEncoding asciiencoding = new ASCIIEncoding();
        byte[] bytes = asciiencoding.GetBytes(scr);
        return mSystem.convertToSbyte(bytes);
    }

    // Token: 0x06000D38 RID: 3384 RVA: 0x000ABE38 File Offset: 0x000AA038
    public static byte[] convetToByte(sbyte[] scr)
    {
        byte[] array = new byte[scr.Length];
        for (int i = 0; i < scr.Length; i++)
        {
            if ((int)scr[i] > 0)
            {
                array[i] = (byte)scr[i];
            }
            else
            {
                array[i] = (byte)((int)scr[i] + 256);
            }
        }
        return array;
    }

    // Token: 0x06000D39 RID: 3385 RVA: 0x000ABE88 File Offset: 0x000AA088
    public static char[] ToCharArray(sbyte[] scr)
    {
        char[] array = new char[scr.Length];
        for (int i = 0; i < scr.Length; i++)
        {
            array[i] = (char)scr[i];
        }
        return array;
    }

    // Token: 0x06000D3A RID: 3386 RVA: 0x000ABEBC File Offset: 0x000AA0BC
    public static int currentHour()
    {
        return DateTime.Now.Hour;
    }

    // Token: 0x06000D3B RID: 3387 RVA: 0x000ABED8 File Offset: 0x000AA0D8
    public static void println(object str)
    {
        Debug.Log(str);
    }

    // Token: 0x06000D3C RID: 3388 RVA: 0x000ABEE0 File Offset: 0x000AA0E0
    public static void gc()
    {
        GC.Collect();
    }

    // Token: 0x06000D3D RID: 3389 RVA: 0x000ABEE8 File Offset: 0x000AA0E8
    public static string substring(string scr, int startIndex, int lenght)
    {
        string result;
        try
        {
            if (scr == null)
            {
                result = string.Empty;
            }
            else
            {
                result = scr.Substring(startIndex, lenght - startIndex);
            }
        }
        catch (Exception ex)
        {
            result = scr.Substring(startIndex, 0);
        }
        return result;
    }
}
