using System;
using System.Collections;
using System.Threading;
using System.Xml;
using UnityEngine;

// Token: 0x020000FA RID: 250
public class DataInputStream
{
    // Token: 0x06000C6A RID: 3178 RVA: 0x000A8208 File Offset: 0x000A6408
    public DataInputStream(string filename)
    {
        TextAsset textAsset = (TextAsset)Resources.Load(filename, typeof(TextAsset));
        this.r = new myReader(ArrayCast.cast(textAsset.bytes));
    }

    // Token: 0x06000C6B RID: 3179 RVA: 0x000A8248 File Offset: 0x000A6448
    public DataInputStream(sbyte[] data)
    {
        this.r = new myReader(data);
    }

    // Token: 0x06000C6C RID: 3180 RVA: 0x000A825C File Offset: 0x000A645C
    public static void update()
    {
        if (DataInputStream.status == 2)
        {
            DataInputStream.status = 1;
            DataInputStream.istemp = DataInputStream.__getResourceAsStream(DataInputStream.filenametemp);
            DataInputStream.status = 0;
        }
    }

    // Token: 0x06000C6D RID: 3181 RVA: 0x000A8290 File Offset: 0x000A6490
    public static DataInputStream getResourceAsStream(string filename)
    {
        return DataInputStream.__getResourceAsStream(filename);
    }

    // Token: 0x06000C6E RID: 3182 RVA: 0x000A8298 File Offset: 0x000A6498
    private static DataInputStream _getResourceAsStream(string filename)
    {
        if (DataInputStream.status != 0)
        {
            for (int i = 0; i < 500; i++)
            {
                Thread.Sleep(5);
                if (DataInputStream.status == 0)
                {
                    break;
                }
            }
            if (DataInputStream.status != 0)
            {
                Debug.LogError("CANNOT GET INPUTSTREAM " + filename + " WHEN GETTING " + DataInputStream.filenametemp);
                return null;
            }
        }
        DataInputStream.istemp = null;
        DataInputStream.filenametemp = filename;
        DataInputStream.status = 2;
        int j;
        for (j = 0; j < 500; j++)
        {
            Thread.Sleep(5);
            if (DataInputStream.status == 0)
            {
                break;
            }
        }
        if (j == 500)
        {
            Debug.LogError("TOO LONG FOR CREATE INPUTSTREAM " + filename);
            DataInputStream.status = 0;
            return null;
        }
        return DataInputStream.istemp;
    }

    // Token: 0x06000C6F RID: 3183 RVA: 0x000A8368 File Offset: 0x000A6568
    private static DataInputStream __getResourceAsStream(string filename)
    {
        return new DataInputStream(filename);
    }

    // Token: 0x06000C70 RID: 3184 RVA: 0x000A8370 File Offset: 0x000A6570
    public short readShort()
    {
        return this.r.readShort();
    }

    // Token: 0x06000C71 RID: 3185 RVA: 0x000A8380 File Offset: 0x000A6580
    public int readInt()
    {
        return this.r.readInt();
    }

    // Token: 0x06000C72 RID: 3186 RVA: 0x000A8390 File Offset: 0x000A6590
    public void read(ref sbyte[] data)
    {
        this.r.read(ref data);
    }

    // Token: 0x06000C73 RID: 3187 RVA: 0x000A83A0 File Offset: 0x000A65A0
    public void close()
    {
        this.r.Close();
    }

    // Token: 0x06000C74 RID: 3188 RVA: 0x000A83B0 File Offset: 0x000A65B0
    public string readUTF()
    {
        return this.r.readUTF();
    }

    // Token: 0x06000C75 RID: 3189 RVA: 0x000A83C0 File Offset: 0x000A65C0
    public sbyte readByte()
    {
        return this.r.readByte();
    }

    // Token: 0x06000C76 RID: 3190 RVA: 0x000A83D0 File Offset: 0x000A65D0
    public int read()
    {
        return (int)this.r.readUnsignedByte();
    }

    // Token: 0x06000C77 RID: 3191 RVA: 0x000A83E0 File Offset: 0x000A65E0
    public bool readBoolean()
    {
        return this.r.readBoolean();
    }

    // Token: 0x06000C78 RID: 3192 RVA: 0x000A83F0 File Offset: 0x000A65F0
    public int readUnsignedByte()
    {
        return (int)((byte)this.r.readByte());
    }

    // Token: 0x06000C79 RID: 3193 RVA: 0x000A8400 File Offset: 0x000A6600
    public int readUnsignedShort()
    {
        return (int)this.r.readUnsignedShort();
    }

    // Token: 0x06000C7A RID: 3194 RVA: 0x000A8410 File Offset: 0x000A6610
    public void readFully(ref sbyte[] data)
    {
        this.r.read(ref data);
    }

    // Token: 0x06000C7B RID: 3195 RVA: 0x000A8420 File Offset: 0x000A6620
    public int available()
    {
        return this.r.available();
    }

    // Token: 0x040010F1 RID: 4337
    private const int INTERVAL = 5;

    // Token: 0x040010F2 RID: 4338
    private const int MAXTIME = 500;

    // Token: 0x040010F3 RID: 4339
    private myReader r;

    // Token: 0x040010F4 RID: 4340
    public static DataInputStream istemp;

    // Token: 0x040010F5 RID: 4341
    private static int status;

    // Token: 0x040010F6 RID: 4342
    private static string filenametemp;
}
