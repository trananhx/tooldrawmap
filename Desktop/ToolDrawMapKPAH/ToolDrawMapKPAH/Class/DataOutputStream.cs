using System;
using System.Xml;

// Token: 0x020000FB RID: 251
public class DataOutputStream
{
    // Token: 0x06000C7D RID: 3197 RVA: 0x000A8444 File Offset: 0x000A6644
    public void writeShort(short i)
    {
        this.w.writeShort(i);
    }

    // Token: 0x06000C7E RID: 3198 RVA: 0x000A8454 File Offset: 0x000A6654
    public void writeInt(int i)
    {
        this.w.writeInt(i);
    }

    // Token: 0x06000C7F RID: 3199 RVA: 0x000A8464 File Offset: 0x000A6664
    public void write(sbyte[] data)
    {
        this.w.writeSByte(data);
    }

    // Token: 0x06000C80 RID: 3200 RVA: 0x000A8474 File Offset: 0x000A6674
    public byte[] toByteArray()
    {
        return w.getData();
    }

    // Token: 0x06000C81 RID: 3201 RVA: 0x000A8484 File Offset: 0x000A6684
    public void close()
    {
        this.w.Close();
    }

    // Token: 0x06000C82 RID: 3202 RVA: 0x000A8494 File Offset: 0x000A6694
    public void writeByte(sbyte b)
    {
        this.w.writeByte(b);
    }

    // Token: 0x06000C83 RID: 3203 RVA: 0x000A84A4 File Offset: 0x000A66A4
    public void writeUTF(string name)
    {
        this.w.writeUTF(name);
    }

    // Token: 0x06000C84 RID: 3204 RVA: 0x000A84B4 File Offset: 0x000A66B4
    public void writeBoolean(bool b)
    {
        this.w.writeBoolean(b);
    }

    // Token: 0x040010F7 RID: 4343
    private myWriter w = new myWriter();
}
