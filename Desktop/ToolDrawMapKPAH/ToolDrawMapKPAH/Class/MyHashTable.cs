using System;
using System.Collections;

// Token: 0x02000101 RID: 257
public class MyHashTable
{
    // Token: 0x06000CC8 RID: 3272 RVA: 0x000AA0B4 File Offset: 0x000A82B4
    public object get(object k)
    {
        return this.h[k];
    }

    // Token: 0x06000CC9 RID: 3273 RVA: 0x000AA0C4 File Offset: 0x000A82C4
    public void clear()
    {
        this.h.Clear();
    }

    // Token: 0x06000CCA RID: 3274 RVA: 0x000AA0D4 File Offset: 0x000A82D4
    public IDictionaryEnumerator GetEnumerator()
    {
        return this.h.GetEnumerator();
    }

    // Token: 0x06000CCB RID: 3275 RVA: 0x000AA0E4 File Offset: 0x000A82E4
    public int size()
    {
        return this.h.Count;
    }

    // Token: 0x06000CCC RID: 3276 RVA: 0x000AA0F4 File Offset: 0x000A82F4
    public void put(object k, object v)
    {
        if (this.h.ContainsKey(k))
        {
            this.h.Remove(k);
        }
        this.h.Add(k, v);
    }

    // Token: 0x06000CCD RID: 3277 RVA: 0x000AA12C File Offset: 0x000A832C
    public void remove(object k)
    {
        this.h.Remove(k);
    }

    // Token: 0x06000CCE RID: 3278 RVA: 0x000AA13C File Offset: 0x000A833C
    public void Remove(string key)
    {
        this.h.Remove(key);
    }

    // Token: 0x04001133 RID: 4403
    public Hashtable h = new Hashtable();
}
