using System;
using System.IO;
using System.Text;
using UnityEngine;

// Token: 0x020000F5 RID: 245
public class myWriter
{
    // Token: 0x06000C49 RID: 3145 RVA: 0x000A7BCC File Offset: 0x000A5DCC
    public void writeSByte(sbyte value)
    {
        this.checkLenght();
        this.buffer[this.posWrite++] = value;
    }

    // Token: 0x06000C4A RID: 3146 RVA: 0x000A7BF8 File Offset: 0x000A5DF8
    public void writeByte(sbyte value)
    {
        this.writeSByte(value);
    }

    // Token: 0x06000C4B RID: 3147 RVA: 0x000A7C04 File Offset: 0x000A5E04
    public void writeUnsignedByte(byte value)
    {
        this.writeSByte((sbyte)value);
    }

    // Token: 0x06000C4C RID: 3148 RVA: 0x000A7C10 File Offset: 0x000A5E10
    public void writeUnsignedByte(byte[] value)
    {
        for (int i = 0; i < value.Length; i++)
        {
            this.writeSByte((sbyte)value[i]);
        }
    }

    // Token: 0x06000C4D RID: 3149 RVA: 0x000A7C3C File Offset: 0x000A5E3C
    public void writeSByte(sbyte[] value)
    {
        for (int i = 0; i < value.Length; i++)
        {
            this.writeSByte(value[i]);
        }
    }

    // Token: 0x06000C4E RID: 3150 RVA: 0x000A7C68 File Offset: 0x000A5E68
    public void writeShort(short value)
    {
        for (int i = 1; i >= 0; i--)
        {
            this.writeSByte((sbyte)(value >> i * 8));
        }
    }

    // Token: 0x06000C4F RID: 3151 RVA: 0x000A7C98 File Offset: 0x000A5E98
    public void writeUnsignedShort(ushort value)
    {
        for (int i = 1; i >= 0; i--)
        {
            this.writeSByte((sbyte)(value >> i * 8));
        }
    }

    // Token: 0x06000C50 RID: 3152 RVA: 0x000A7CC8 File Offset: 0x000A5EC8
    public void writeInt(int value)
    {
        for (int i = 3; i >= 0; i--)
        {
            this.writeSByte((sbyte)(value >> i * 8));
        }
    }

    // Token: 0x06000C51 RID: 3153 RVA: 0x000A7CF8 File Offset: 0x000A5EF8
    public void writeLong(long value)
    {
        for (int i = 7; i >= 0; i--)
        {
            this.writeSByte((sbyte)(value >> i * 8));
        }
    }

    // Token: 0x06000C52 RID: 3154 RVA: 0x000A7D28 File Offset: 0x000A5F28
    public void writeBoolean(bool value)
    {
        this.writeSByte((sbyte)((!value) ? 0 : 1));
    }

    // Token: 0x06000C53 RID: 3155 RVA: 0x000A7D40 File Offset: 0x000A5F40
    public void writeBool(bool value)
    {
        this.writeSByte((sbyte)((!value) ? 0 : 1));
    }

    // Token: 0x06000C54 RID: 3156 RVA: 0x000A7D58 File Offset: 0x000A5F58
    public void writeString(string value)
    {
        char[] array = value.ToCharArray();
        this.writeShort((short)array.Length);
        for (int i = 0; i < array.Length; i++)
        {
            this.writeSByte((sbyte)array[i]);
        }
    }

    // Token: 0x06000C55 RID: 3157 RVA: 0x000A7D94 File Offset: 0x000A5F94
    public void writeUTF(string value)
    {
        Encoding unicode = Encoding.Unicode;
        Encoding encoding = Encoding.GetEncoding(65001);
        byte[] bytes = unicode.GetBytes(value);
        byte[] array = Encoding.Convert(unicode, encoding, bytes);
        this.writeShort((short)array.Length);
        foreach (sbyte value2 in array)
        {
            this.writeSByte(value2);
        }
    }

    // Token: 0x06000C56 RID: 3158 RVA: 0x000A7DF4 File Offset: 0x000A5FF4
    public byte[] getData()
    {
        byte[] array = new byte[this.posWrite];
        for (int i = 0; i < this.posWrite; i++)
        {
            array[i] = (byte)this.buffer[i];
        }
        return array;
    }

    // Token: 0x06000C57 RID: 3159 RVA: 0x000A7E30 File Offset: 0x000A6030
    public void checkLenght()
    {
        if (this.posWrite > this.lenght - 4)
        {
            sbyte[] array = new sbyte[this.lenght + 4096];
            for (int i = 0; i < this.lenght; i++)
            {
                array[i] = this.buffer[i];
            }
            this.buffer = null;
            this.buffer = array;
            this.lenght += 4096;
        }
    }

    // Token: 0x06000C58 RID: 3160 RVA: 0x000A7EA4 File Offset: 0x000A60A4
    private static void convertString(string[] args)
    {
        string path = args[0];
        string path2 = args[1];
        using (StreamReader streamReader = new StreamReader(path, Encoding.Unicode))
        {
            using (StreamWriter streamWriter = new StreamWriter(path2, false, Encoding.UTF8))
            {
                myWriter.CopyContents(streamReader, streamWriter);
            }
        }
    }

    // Token: 0x06000C59 RID: 3161 RVA: 0x000A7F34 File Offset: 0x000A6134
    private static void CopyContents(TextReader input, TextWriter output)
    {
        char[] array = new char[8192];
        int count;
        while ((count = input.Read(array, 0, array.Length)) != 0)
        {
            output.Write(array, 0, count);
        }
        output.Flush();
        string message = output.ToString();
        Debug.Log(message);
    }

    // Token: 0x06000C5A RID: 3162 RVA: 0x000A7F80 File Offset: 0x000A6180
    public byte convertSbyteToByte(sbyte var)
    {
        if ((int)var > 0)
        {
            return (byte)var;
        }
        return (byte)((int)var + 256);
    }

    // Token: 0x06000C5B RID: 3163 RVA: 0x000A7F98 File Offset: 0x000A6198
    public byte[] convertSbyteToByte(sbyte[] var)
    {
        byte[] array = new byte[var.Length];
        for (int i = 0; i < var.Length; i++)
        {
            if ((int)var[i] > 0)
            {
                array[i] = (byte)var[i];
            }
            else
            {
                array[i] = (byte)((int)var[i] + 256);
            }
        }
        return array;
    }

    // Token: 0x06000C5C RID: 3164 RVA: 0x000A7FE8 File Offset: 0x000A61E8
    public void Close()
    {
        this.buffer = null;
    }

    // Token: 0x040010E1 RID: 4321
    public sbyte[] buffer = new sbyte[2048];

    // Token: 0x040010E2 RID: 4322
    private int posWrite;

    // Token: 0x040010E3 RID: 4323
    private int lenght = 2048;
}
