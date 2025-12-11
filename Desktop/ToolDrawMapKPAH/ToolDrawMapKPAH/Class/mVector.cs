using System;
using System.Collections;

// Token: 0x02000105 RID: 261
public class mVector
{
    // Token: 0x06000CDB RID: 3291 RVA: 0x000AA890 File Offset: 0x000A8A90
    public mVector()
    {
        this.a = new ArrayList();
    }

    // Token: 0x06000CDC RID: 3292 RVA: 0x000AA8A4 File Offset: 0x000A8AA4
    public mVector(ArrayList a)
    {
        this.a = a;
    }

    // Token: 0x06000CDD RID: 3293 RVA: 0x000AA8B4 File Offset: 0x000A8AB4
    public void addElement(object o)
    {
        this.a.Add(o);
    }

    // Token: 0x06000CDE RID: 3294 RVA: 0x000AA8C4 File Offset: 0x000A8AC4
    public bool conTains(object o)
    {
        return this.a.Contains(o);
    }

    // Token: 0x06000CDF RID: 3295 RVA: 0x000AA8DC File Offset: 0x000A8ADC
    public int size()
    {
        if (this.a == null)
        {
            return 0;
        }
        return this.a.Count;
    }

    // Token: 0x06000CE0 RID: 3296 RVA: 0x000AA8F8 File Offset: 0x000A8AF8
    public object elementAt(int index)
    {
        if (index > -1 && index < this.a.Count)
        {
            return this.a[index];
        }
        return null;
    }

    // Token: 0x06000CE1 RID: 3297 RVA: 0x000AA92C File Offset: 0x000A8B2C
    public void set(int index, object obj)
    {
        if (index > -1 && index < this.a.Count)
        {
            this.a[index] = obj;
        }
    }

    // Token: 0x06000CE2 RID: 3298 RVA: 0x000AA954 File Offset: 0x000A8B54
    public void setElementAt(object obj, int index)
    {
        if (index > -1 && index < this.a.Count)
        {
            this.a[index] = obj;
        }
    }

    // Token: 0x06000CE3 RID: 3299 RVA: 0x000AA97C File Offset: 0x000A8B7C
    public int indexOf(object o)
    {
        return this.a.IndexOf(o);
    }

    // Token: 0x06000CE4 RID: 3300 RVA: 0x000AA98C File Offset: 0x000A8B8C
    public void removeElementAt(int index)
    {
        if (index > -1 && index < this.a.Count)
        {
            this.a.RemoveAt(index);
        }
    }

    // Token: 0x06000CE5 RID: 3301 RVA: 0x000AA9C0 File Offset: 0x000A8BC0
    public void removeElement(object o)
    {
        this.a.Remove(o);
    }

    // Token: 0x06000CE6 RID: 3302 RVA: 0x000AA9D0 File Offset: 0x000A8BD0
    public void removeAllElements()
    {
        this.a.Clear();
    }

    // Token: 0x06000CE7 RID: 3303 RVA: 0x000AA9E0 File Offset: 0x000A8BE0
    public void insertElementAt(object o, int i)
    {
        this.a.Insert(i, o);
    }

    // Token: 0x04001143 RID: 4419
    private ArrayList a;
}
