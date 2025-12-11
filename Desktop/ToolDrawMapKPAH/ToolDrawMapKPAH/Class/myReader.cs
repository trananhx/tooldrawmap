using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using UnityEngine;

// Token: 0x020000F4 RID: 244
public class myReader
{
    // Token: 0x06000C32 RID: 3122 RVA: 0x000A7754 File Offset: 0x000A5954
    public myReader()
    {
    }

    // Token: 0x06000C33 RID: 3123 RVA: 0x000A775C File Offset: 0x000A595C
    public myReader(sbyte[] data)
    {
        this.buffer = data;
    }

    // Token: 0x06000C34 RID: 3124 RVA: 0x000A776C File Offset: 0x000A596C
    public myReader(string filename)
    {
        TextAsset textAsset = (TextAsset)Resources.Load(filename, typeof(TextAsset));
        this.buffer = mSystem.convertToSbyte(textAsset.bytes);
    }

    // Token: 0x06000C35 RID: 3125 RVA: 0x000A77A8 File Offset: 0x000A59A8
    public sbyte readSByte()
    {
        if (this.posRead < this.buffer.Length)
        {
            return this.buffer[this.posRead++];
        }
        this.posRead = this.buffer.Length;
        return -1;
    }

    // Token: 0x06000C36 RID: 3126 RVA: 0x000A77F0 File Offset: 0x000A59F0
    public sbyte[] readArray(sbyte[] arr, int begin, int lenght)
    {
        try
        {
            for (int i = 0; i < lenght; i++)
            {
                arr[i] = readByte();
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine(ex.StackTrace + " loi readSingBytes");
        }
        return arr;
    }

    // Token: 0x06000C37 RID: 3127 RVA: 0x000A7860 File Offset: 0x000A5A60
    public sbyte readByte()
    {
        return this.readSByte();
    }

    // Token: 0x06000C38 RID: 3128 RVA: 0x000A7868 File Offset: 0x000A5A68
    public byte readUnsignedByte()
    {
        return myReader.convertSbyteToByte(this.readSByte());
    }

    // Token: 0x06000C39 RID: 3129 RVA: 0x000A7878 File Offset: 0x000A5A78
    public short readShort()
    {
        short num = 0;
        for (int i = 0; i < 2; i++)
        {
            num = (short)(num << 8);
            num |= (short)(255 & (int)this.buffer[this.posRead++]);
        }
        return num;
    }

    // Token: 0x06000C3A RID: 3130 RVA: 0x000A78C4 File Offset: 0x000A5AC4
    public ushort readUnsignedShort()
    {
        ushort num = 0;
        for (int i = 0; i < 2; i++)
        {
            num = (ushort)(num << 8);
            num |= (ushort)(255 & (int)this.buffer[this.posRead++]);
        }
        return num;
    }

    // Token: 0x06000C3B RID: 3131 RVA: 0x000A7910 File Offset: 0x000A5B10
    public int readInt()
    {
        int num = 0;
        for (int i = 0; i < 4; i++)
        {
            num <<= 8;
            num |= (255 & (int)this.buffer[this.posRead++]);
        }
        return num;
    }

    // Token: 0x06000C3C RID: 3132 RVA: 0x000A7958 File Offset: 0x000A5B58
    public long readLong()
    {
        long num = 0L;
        for (int i = 0; i < 8; i++)
        {
            num <<= 8;
            num |= (long)(255 & (int)this.buffer[this.posRead++]);
        }
        return num;
    }

    // Token: 0x06000C3D RID: 3133 RVA: 0x000A79A4 File Offset: 0x000A5BA4
    public bool readBool()
    {
        return (int)this.readSByte() > 0;
    }

    // Token: 0x06000C3E RID: 3134 RVA: 0x000A79BC File Offset: 0x000A5BBC
    public bool readBoolean()
    {
        return (int)this.readSByte() > 0;
    }

    // Token: 0x06000C3F RID: 3135 RVA: 0x000A79D4 File Offset: 0x000A5BD4
    public string readString()
    {
        short num = this.readShort();
        byte[] array = new byte[(int)num];
        for (int i = 0; i < (int)num; i++)
        {
            array[i] = myReader.convertSbyteToByte(this.readSByte());
        }
        UTF8Encoding utf8Encoding = new UTF8Encoding();
        return utf8Encoding.GetString(array);
    }

    // Token: 0x06000C40 RID: 3136 RVA: 0x000A7A1C File Offset: 0x000A5C1C
    public string readUTF()
    {
        short num = this.readShort();
        byte[] array = new byte[(int)num];
        for (int i = 0; i < (int)num; i++)
        {
            array[i] = myReader.convertSbyteToByte(this.readSByte());
        }
        UTF8Encoding utf8Encoding = new UTF8Encoding();
        return utf8Encoding.GetString(array);
    }

    // Token: 0x06000C41 RID: 3137 RVA: 0x000A7A64 File Offset: 0x000A5C64
    public int read()
    {
        if (this.posRead < this.buffer.Length)
        {
            return (int)this.readSByte();
        }
        return -1;
    }

    // Token: 0x06000C42 RID: 3138 RVA: 0x000A7A84 File Offset: 0x000A5C84
    public int read(ref sbyte[] data)
    {
        if (data == null)
        {
            return 0;
        }
        int num = 0;
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = this.readSByte();
            if (this.posRead >= this.buffer.Length)
            {
                return -1;
            }
            num++;
        }
        return num;
    }

    // Token: 0x06000C43 RID: 3139 RVA: 0x000A7AD8 File Offset: 0x000A5CD8
    public int available()
    {
        return this.buffer.Length - this.posRead;
    }

    // Token: 0x06000C44 RID: 3140 RVA: 0x000A7AEC File Offset: 0x000A5CEC
    public static byte convertSbyteToByte(sbyte var)
    {
        if ((int)var > 0)
        {
            return (byte)var;
        }
        return (byte)((int)var + 256);
    }

    // Token: 0x06000C45 RID: 3141 RVA: 0x000A7B04 File Offset: 0x000A5D04
    public static byte[] convertSbyteToByte(sbyte[] var)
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

    // Token: 0x06000C46 RID: 3142 RVA: 0x000A7B54 File Offset: 0x000A5D54
    public void Close()
    {
        this.buffer = null;
    }

    // Token: 0x06000C47 RID: 3143 RVA: 0x000A7B60 File Offset: 0x000A5D60
    public void read(ref sbyte[] data, int arg1, int arg2)
    {
        if (data == null)
        {
            return;
        }
        for (int i = 0; i < arg2; i++)
        {
            data[i + arg1] = this.readSByte();
            if (this.posRead > this.buffer.Length)
            {
                return;
            }
        }
    }

    // Token: 0x040010DF RID: 4319
    public sbyte[] buffer;

    // Token: 0x040010E0 RID: 4320
    private int posRead;
}
