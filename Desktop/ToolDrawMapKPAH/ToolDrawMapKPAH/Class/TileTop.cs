using System;
using System.Drawing;

namespace ToolDrawMapKPAH
{
    // Token: 0x020000B1 RID: 177
    public class TileTop
    {
        // Token: 0x060005CE RID: 1486 RVA: 0x00043FC4 File Offset: 0x000421C4
        public void paint(MyGraphics g, Images img)
        {
            g.drawImagaByDrawTexture(img, (float)(this.x << 4), (float)(this.y << 4));
        }

        // Token: 0x060005CF RID: 1487 RVA: 0x00043FE0 File Offset: 0x000421E0
        public void paintSmall(MyGraphics g)
        {
        }

        // Token: 0x040008B3 RID: 2227
        public short x;

        // Token: 0x040008B4 RID: 2228
        public short y;

        // Token: 0x040008B5 RID: 2229
        public short index;
    }

}