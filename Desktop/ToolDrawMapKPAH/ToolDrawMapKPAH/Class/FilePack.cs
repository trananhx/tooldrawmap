using System;
using System.IO;
using UnityEngine;

// Token: 0x02000076 RID: 118
public class FilePack
{
    // Token: 0x0600035B RID: 859 RVA: 0x000253AC File Offset: 0x000235AC
    public FilePack()
    {
    }

    // Token: 0x0600035C RID: 860 RVA: 0x000253C4 File Offset: 0x000235C4
    public FilePack(string name, sbyte[] array)
    {
        int num = 0;
        int num2 = 0;
        this.name = name;
        this.hSize = 0;
        if (array == null)
        {
            this.open();
        }
        else
        {
            this.openbyArray(array);
        }
        if (this.file == null)
        {
            FilePack.instance = null;
            return;
        }
        try
        {
            this.nFile = this.encode(this.file.readUnsignedByte());
            this.hSize++;
            this.fname = new string[this.nFile];
            this.fpos = new int[this.nFile];
            this.flen = new int[this.nFile];
            for (int i = 0; i < this.nFile; i++)
            {
                int num3 = this.encode((int)this.file.readByte());
                sbyte[] array2 = new sbyte[num3];
                this.file.read(ref array2);
                this.encode(array2);
                this.fname[i] = new string(mSystem.ToCharArray(array2));
                this.fpos[i] = num;
                this.flen[i] = this.encode(this.file.readUnsignedShort());
                num += this.flen[i];
                num2 += this.flen[i];
                this.hSize += num3 + 3;
            }
            this.fullData = new sbyte[num2];
            this.file.readFully(ref this.fullData);
            this.encode(this.fullData);
        }
        catch (IOException)
        {
        }
        this.close();
    }

    // Token: 0x0600035D RID: 861 RVA: 0x00025578 File Offset: 0x00023778
    public FilePack(string name)
    {
        int num = 0;
        int num2 = 0;
        this.name = name;
        this.hSize = 0;
        this.open();
        try
        {
            this.nFile = this.encode(this.file.readUnsignedByte());
            this.hSize++;
            this.fname = new string[this.nFile];
            this.fpos = new int[this.nFile];
            this.flen = new int[this.nFile];
            for (int i = 0; i < this.nFile; i++)
            {
                int num3 = this.encode((int)this.file.readByte());
                sbyte[] array = new sbyte[num3];
                this.file.read(ref array);
                this.encode(array);
                this.fname[i] = new string(mSystem.ToCharArray(array));
                this.fpos[i] = num;
                this.flen[i] = this.encode(this.file.readUnsignedShort());
                num += this.flen[i];
                num2 += this.flen[i];
                this.hSize += num3 + 3;
            }
            this.fullData = new sbyte[num2];
            this.file.readFully(ref this.fullData);
            this.encode(this.fullData);
        }
        catch (Exception)
        {
        }
        this.close();
    }

    // Token: 0x0600035F RID: 863 RVA: 0x000258C0 File Offset: 0x00023AC0
    public static void reset()
    {
        if (FilePack.instance != null)
        {
            FilePack.instance.close();
        }
        FilePack.instance = null;
    }

    // Token: 0x06000360 RID: 864 RVA: 0x000258DC File Offset: 0x00023ADC
    public static Images getImg(string path)
    {
        return FilePack.instance.loadImage(path + ".png");
    }

    // Token: 0x06000361 RID: 865 RVA: 0x000258F4 File Offset: 0x00023AF4
    public static void init(string path)
    {
        FilePack.instance = new FilePack(path);
    }

    // Token: 0x06000362 RID: 866 RVA: 0x00025904 File Offset: 0x00023B04
    public static void initByArray(sbyte[] array)
    {
        FilePack.instance = new FilePack(string.Empty, array);
    }

    // Token: 0x06000363 RID: 867 RVA: 0x00025918 File Offset: 0x00023B18
    private int encode(int i)
    {
        return i;
    }

    // Token: 0x06000364 RID: 868 RVA: 0x0002591C File Offset: 0x00023B1C
    private void encode(sbyte[] bytes)
    {
        int num = bytes.Length;
        for (int i = 0; i < num; i++)
        {
            bytes[i] = (sbyte)((int)bytes[i] ^ (int)FilePack.code[i % this.codeLen]);
        }
    }

    // Token: 0x06000365 RID: 869 RVA: 0x00025958 File Offset: 0x00023B58
    private void open()
    {
        this.file = new DataInputStream(this.name);
    }

    // Token: 0x06000366 RID: 870 RVA: 0x0002596C File Offset: 0x00023B6C
    private void openbyArray(sbyte[] array)
    {
        this.file = new DataInputStream(array);
    }

    // Token: 0x06000367 RID: 871 RVA: 0x0002597C File Offset: 0x00023B7C
    public void close()
    {
        try
        {
            if (this.file != null)
            {
                this.file.close();
            }
        }
        catch (IOException ex)
        {
        }
    }

    // Token: 0x06000368 RID: 872 RVA: 0x000259C8 File Offset: 0x00023BC8
    public sbyte[] loadFile(string fileName)
    {
        try
        {
            for (int i = 0; i < this.nFile; i++)
            {
                if (this.fname[i].CompareTo(fileName) == 0)
                {
                    sbyte[] array = new sbyte[this.flen[i]];
                    Array.Copy(this.fullData, this.fpos[i], array, 0, this.flen[i]);
                    return array;
                }
            }
        }
        catch (Exception)
        {
            Debug.Log("File '" + fileName + "' not found!");
        }
        return null;
    }

    // Token: 0x06000369 RID: 873 RVA: 0x00025A70 File Offset: 0x00023C70
    public Images loadImage(string fileName)
    {
        for (int i = 0; i < this.nFile; i++)
        {
            if (this.fname[i].CompareTo(fileName) == 0)
            {
                return Images.createImages(this.fullData, this.fpos[i], this.flen[i]);
            }
        }
        return null;
    }

    // Token: 0x0600036A RID: 874 RVA: 0x00025AC4 File Offset: 0x00023CC4
    public sbyte[] loadData(string name)
    {
        for (int i = 0; i < this.nFile; i++)
        {
            if (this.fname[i].CompareTo(name) == 0)
            {
                sbyte[] array = new sbyte[this.flen[i]];
                Array.Copy(this.fullData, this.fpos[i], array, 0, this.flen[i]);
                return array;
            }
        }
        return null;
    }

    // Token: 0x0600036B RID: 875 RVA: 0x00025B2C File Offset: 0x00023D2C
    public sbyte[] getBinaryFile(string name)
    {
        for (int i = 0; i < this.nFile; i++)
        {
            if (this.fname[i].CompareTo(name) == 0)
            {
                sbyte[] array = new sbyte[this.flen[i]];
                Array.Copy(this.fullData, this.fpos[i], array, 0, this.flen[i]);
                return array;
            }
        }
        Debug.Log("File '" + name + "' not found!");
        return null;
    }

    // Token: 0x040004DD RID: 1245
    public static FilePack instance;

    // Token: 0x040004DE RID: 1246
    public string[] fname;

    // Token: 0x040004DF RID: 1247
    private int[] fpos;

    // Token: 0x040004E0 RID: 1248
    private int[] flen;

    // Token: 0x040004E1 RID: 1249
    private sbyte[] fullData;

    // Token: 0x040004E2 RID: 1250
    private int nFile;

    // Token: 0x040004E3 RID: 1251
    private int hSize;

    // Token: 0x040004E4 RID: 1252
    private string name;

    // Token: 0x040004E5 RID: 1253
    private static sbyte[] code = new sbyte[]
    {
        78,
        103,
        117,
        121,
        101,
        110,
        86,
        97,
        110,
        77,
        105,
        110,
        104
    };

    // Token: 0x040004E6 RID: 1254
    private int codeLen = FilePack.code.Length;

    // Token: 0x040004E7 RID: 1255
    public static string[] charAvatar = new string[]
    {
        "res/c/leg/",
        "res/c/body/",
        "res/c/head/",
        "res/c/hat/",
        "res/c/coat/"
    };

    // Token: 0x040004E8 RID: 1256
    public static string cBody = "res/body";

    // Token: 0x040004E9 RID: 1257
    public static string cHat = "res/hat";

    // Token: 0x040004EA RID: 1258
    public static string cLeg = "res/leg";

    // Token: 0x040004EB RID: 1259
    public static string cHead = "res/head";

    // Token: 0x040004EC RID: 1260
    public static string main = "res/main";

    // Token: 0x040004ED RID: 1261
    public static string font = "res/font";

    // Token: 0x040004EE RID: 1262
    public static string npc = "res/npc";

    // Token: 0x040004EF RID: 1263
    public static string eff = "res/eff";

    // Token: 0x040004F0 RID: 1264
    public static string tree = "/tree/";

    // Token: 0x040004F1 RID: 1265
    public static string type = "/type.sh";

    // Token: 0x040004F2 RID: 1266
    public static string wps = "res/wpsplash/";

    // Token: 0x040004F3 RID: 1267
    public static string arrow = "res/arrow";

    // Token: 0x040004F4 RID: 1268
    public static string effPublic = "res/skillpublic";

    // Token: 0x040004F5 RID: 1269
    public static string ground = "res/g";

    // Token: 0x040004F6 RID: 1270
    public static string nation = "res/nation";

    // Token: 0x040004F7 RID: 1271
    public static string box = "res/box";

    // Token: 0x040004F8 RID: 1272
    private DataInputStream file;
}
