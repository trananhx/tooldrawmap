using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000100 RID: 256
public class MyGraphics
{
    public static int Canvasw;

    // Token: 0x04000014 RID: 20
    public static int Canvash;
    // Token: 0x06000CA8 RID: 3240 RVA: 0x000A8D60 File Offset: 0x000A6F60
    private void cache(string key, Texture value)
    {
        if (MyGraphics.cachedTextures.Count > 400)
        {
            MyGraphics.cachedTextures.Clear();
        }
        if (value.width * value.height < Canvasw * Canvash)
        {
            MyGraphics.cachedTextures.Add(key, value);
        }
    }

    // Token: 0x06000CA9 RID: 3241 RVA: 0x000A8DB4 File Offset: 0x000A6FB4
    public void translate(int tx, int ty)
    {
        this.translateX += tx;
        this.translateY += ty;
        this.isTranslate = true;
        if (this.translateX == 0 && this.translateY == 0)
        {
            this.isTranslate = false;
        }
    }

    // Token: 0x06000CAA RID: 3242 RVA: 0x000A8E04 File Offset: 0x000A7004
    public int getTranslateX()
    {
        return this.translateX;
    }

    // Token: 0x06000CAB RID: 3243 RVA: 0x000A8E0C File Offset: 0x000A700C
    public int getTranslateY()
    {
        return this.translateY;
    }

    // Token: 0x06000CAC RID: 3244 RVA: 0x000A8E14 File Offset: 0x000A7014
    public void setClip(int x, int y, int w, int h)
    {
        this.clipTX = this.translateX;
        this.clipTY = this.translateY;
        this.clipX = x;
        this.clipY = y;
        this.clipW = w;
        this.clipH = h;
        this.isClip = true;
    }

    // Token: 0x06000CAD RID: 3245 RVA: 0x000A8E60 File Offset: 0x000A7060
    public void CreateLineMaterial()
    {
        if (!this.lineMaterial)
        {
            this.lineMaterial = new Material("Shader \"Lines/Colored Blended\" {SubShader { Pass {  Blend SrcAlpha OneMinusSrcAlpha  ZWrite Off Cull Off Fog { Mode Off }  BindChannels { Bind \"vertex\", vertex Bind \"color\", color }} } }");
            this.lineMaterial.hideFlags = HideFlags.HideAndDontSave;
            this.lineMaterial.shader.hideFlags = HideFlags.HideAndDontSave;
        }
    }

    // Token: 0x06000CAE RID: 3246 RVA: 0x000A8EAC File Offset: 0x000A70AC
    /*public void drawlineGL()
    {
        this.lineMaterial.SetPass(0);
        GL.PushMatrix();
        GL.Begin(1);
        for (int i = 0; i < this.totalLine.size(); i++)
        {
            mLine mLine = (mLine)this.totalLine.elementAt(i);
            GL.Color(new Color(mLine.r, mLine.g, mLine.b, mLine.a));
            int num = mLine.x1;
            int num2 = mLine.y1;
            int num3 = mLine.x2;
            int num4 = mLine.y2;
            if (this.isTranslate)
            {
                num += this.translateX;
                num2 += this.translateY;
                num3 += this.translateX;
                num4 += this.translateY;
            }
            GL.Vertex(new Vector2((float)num, (float)num2));
            GL.Vertex(new Vector2((float)num3, (float)num4));
        }
        GL.End();
        GL.PopMatrix();
        this.totalLine.removeAllElements();
    }*/

    // Token: 0x06000CAF RID: 3247 RVA: 0x000A8FB0 File Offset: 0x000A71B0
    public void drawLine(int x1, int y1, int x2, int y2)
    {
        if (y1 == y2)
        {
            if (x1 > x2)
            {
                int num = x2;
                x2 = x1;
                x1 = num;
            }
            this.fillRect(x1, y1, x2 - x1, 1);
            return;
        }
        if (x1 == x2)
        {
            if (y1 > y2)
            {
                int num2 = y2;
                y2 = y1;
                y1 = num2;
            }
            this.fillRect(x1, y1, 1, y2 - y1);
            return;
        }
        if (this.isTranslate)
        {
            x1 += this.translateX;
            y1 += this.translateY;
            x2 += this.translateX;
            y2 += this.translateY;
        }
        string key = string.Concat(new object[]
        {
            "dl",
            this.r,
            this.g,
            this.b
        });
        Texture2D texture2D = (Texture2D)MyGraphics.cachedTextures[key];
        if (texture2D == null)
        {
            texture2D = new Texture2D(1, 1);
            Color color = new Color(this.r, this.g, this.b);
            texture2D.SetPixel(0, 0, color);
            texture2D.Apply();
            this.cache(key, texture2D);
        }
        Vector2 pivotPoint = new Vector2((float)x1, (float)y1);
        Vector2 vector = new Vector2((float)x2, (float)y2);
        Vector2 vector2 = vector - pivotPoint;
        float num3 = 57.29578f * Mathf.Atan(vector2.y / vector2.x);
        if (vector2.x < 0f)
        {
            num3 += 180f;
        }
        int num4 = (int)Mathf.Ceil(0f);
        GUIUtility.RotateAroundPivot(num3, pivotPoint);
        int num5 = 0;
        int num6 = 0;
        int num7 = 0;
        int num8 = 0;
        if (this.isClip)
        {
            num5 = this.clipX;
            num6 = this.clipY;
            num7 = this.clipW;
            num8 = this.clipH;
            if (this.isTranslate)
            {
                num5 += this.clipTX;
                num6 += this.clipTY;
            }
        }
        if (this.isClip)
        {
            GUI.BeginGroup(new Rect((float)num5, (float)num6, (float)num7, (float)num8));
        }
        Graphics.DrawTexture(new Rect(pivotPoint.x - (float)num5, pivotPoint.y - (float)num4 - (float)num6, vector2.magnitude, 1f), texture2D);
        if (this.isClip)
        {
            GUI.EndGroup();
        }
        GUIUtility.RotateAroundPivot(-num3, pivotPoint);
    }

    // Token: 0x06000CB0 RID: 3248 RVA: 0x000A9204 File Offset: 0x000A7404
    public void drawImagaByDrawTexture(Images image, float x, float y)
    {
        if (image == null)
        {
            return;
        }
        GUI.DrawTexture(new Rect(x + (float)this.translateX, y + (float)this.translateY, (float)image.getWidth(), (float)image.getHeight()), image.texture);
    }

    // Token: 0x06000CB1 RID: 3249 RVA: 0x000A9248 File Offset: 0x000A7448
    

    // Token: 0x06000CB2 RID: 3250 RVA: 0x000A92A0 File Offset: 0x000A74A0
    public void drawRect(int x, int y, int w, int h)
    {
        int num = 1;
        this.fillRect(x, y, w, num);
        this.fillRect(x, y, num, h);
        this.fillRect(x + w, y, num, h + 1);
        this.fillRect(x, y + h, w + 1, num);
    }

    // Token: 0x06000CB3 RID: 3251 RVA: 0x000A92E4 File Offset: 0x000A74E4
    public void fillRect(int x, int y, int w, int h)
    {
        if (w < 0 || h < 0)
        {
            return;
        }
        if (this.isTranslate)
        {
            x += this.translateX;
            y += this.translateY;
        }
        int num = 1;
        int num2 = 1;
        string key = string.Concat(new object[]
        {
            "fr",
            num,
            num2,
            this.r,
            this.g,
            this.b,
            this.a
        });
        Texture2D texture2D = (Texture2D)MyGraphics.cachedTextures[key];
        if (texture2D == null)
        {
            texture2D = new Texture2D(num, num2);
            Color color = new Color(this.r, this.g, this.b, this.a);
            texture2D.SetPixel(0, 0, color);
            texture2D.Apply();
            this.cache(key, texture2D);
        }
        int num3 = 0;
        int num4 = 0;
        int num5 = 0;
        int num6 = 0;
        if (this.isClip)
        {
            num3 = this.clipX;
            num4 = this.clipY;
            num5 = this.clipW;
            num6 = this.clipH;
            if (this.isTranslate)
            {
                num3 += this.clipTX;
                num4 += this.clipTY;
            }
        }
        if (this.isClip)
        {
            GUI.BeginGroup(new Rect((float)num3, (float)num4, (float)num5, (float)num6));
        }
        GUI.DrawTexture(new Rect((float)(x - num3), (float)(y - num4), (float)w, (float)h), texture2D);
        if (this.isClip)
        {
            GUI.EndGroup();
        }
    }

    // Token: 0x06000CB4 RID: 3252 RVA: 0x000A9484 File Offset: 0x000A7684
    public void setColor(int rgb)
    {
        int num = rgb & 255;
        int num2 = rgb >> 8 & 255;
        int num3 = rgb >> 16 & 255;
        this.b = (float)num / 256f;
        this.g = (float)num2 / 256f;
        this.r = (float)num3 / 256f;
        this.a = 255f;
    }

    // Token: 0x06000CB5 RID: 3253 RVA: 0x000A94E4 File Offset: 0x000A76E4
    public void setColor(Color color)
    {
        this.b = color.b;
        this.g = color.g;
        this.r = color.r;
    }

    // Token: 0x06000CB6 RID: 3254 RVA: 0x000A9510 File Offset: 0x000A7710
    /*public void setBgColor(int rgb)
    {
        if (rgb != this.currentBGColor)
        {
            this.currentBGColor = rgb;
            int num = rgb & 255;
            int num2 = rgb >> 8 & 255;
            int num3 = rgb >> 16 & 255;
            this.b = (float)num / 256f;
            this.g = (float)num2 / 256f;
            this.r = (float)num3 / 256f;
            Main.main.GetComponent<Camera>().backgroundColor = new Color(this.r, this.g, this.b);
        }
    }*/

    // Token: 0x06000CB7 RID: 3255 RVA: 0x000A95A0 File Offset: 0x000A77A0
    /*public void drawString(string s, int x, int y, GUIStyle style)
    {
        if (this.isTranslate)
        {
            x += this.translateX;
            y += this.translateY;
        }
        int num = 0;
        int num2 = 0;
        int num3 = 0;
        int num4 = 0;
        if (this.isClip)
        {
            num = this.clipX;
            num2 = this.clipY;
            num3 = this.clipW;
            num4 = this.clipH;
            if (this.isTranslate)
            {
                num += this.clipTX;
                num2 += this.clipTY;
            }
        }
        if (this.isClip)
        {
            GUI.BeginGroup(new Rect((float)num, (float)num2, (float)num3, (float)num4));
        }
        GUI.Label(new Rect((float)(x - num), (float)(y - num2), ScaleGUI.WIDTH, 100f), s, style);
        if (this.isClip)
        {
            GUI.EndGroup();
        }
    }*/

    // Token: 0x06000CB8 RID: 3256 RVA: 0x000A9664 File Offset: 0x000A7864
    public void setColor(int rgb, float alpha)
    {
        int num = rgb & 255;
        int num2 = rgb >> 8 & 255;
        int num3 = rgb >> 16 & 255;
        this.b = (float)num / 256f;
        this.g = (float)num2 / 256f;
        this.r = (float)num3 / 256f;
        this.a = alpha;
    }

    // Token: 0x06000CB9 RID: 3257 RVA: 0x000A96C0 File Offset: 0x000A78C0
    /*public void drawString(string s, int x, int y, GUIStyle style, int wString)
    {
        if (this.isTranslate)
        {
            x += this.translateX;
            y += this.translateY;
        }
        int num = 0;
        int num2 = 0;
        int num3 = 0;
        int num4 = 0;
        if (this.isClip)
        {
            num = this.clipX;
            num2 = this.clipY;
            num3 = this.clipW;
            num4 = this.clipH;
            if (this.isTranslate)
            {
                num += this.clipTX;
                num2 += this.clipTY;
            }
        }
        if (this.isClip)
        {
            GUI.BeginGroup(new Rect((float)num, (float)num2, (float)num3, (float)num4));
        }
        int num5 = 0;
        if ((float)wString > ScaleGUI.WIDTH)
        {
            num5 = wString;
        }
        GUI.Label(new Rect((float)(x - num), (float)(y - num2 - 4), ScaleGUI.WIDTH + (float)num5, 100f), s, style);
        if (this.isClip)
        {
            GUI.EndGroup();
        }
    }*/

    // Token: 0x06000CBA RID: 3258 RVA: 0x000A97A0 File Offset: 0x000A79A0
    private void UpdatePos(int anchor)
    {
        Vector2 vector = new Vector2(0f, 0f);
        switch (anchor)
        {
            case 3:
                vector = new Vector2(this.size.x / 2f, this.size.y / 2f);
                break;
            default:
                switch (anchor)
                {
                    case 17:
                        vector = new Vector2((float)(Screen.width / 2), 0f);
                        break;
                    default:
                        switch (anchor)
                        {
                            case 33:
                                vector = new Vector2((float)(Screen.width / 2), (float)Screen.height);
                                break;
                            default:
                                if (anchor != 10)
                                {
                                    if (anchor != 24)
                                    {
                                        if (anchor == 40)
                                        {
                                            vector = new Vector2((float)Screen.width, (float)Screen.height);
                                        }
                                    }
                                    else
                                    {
                                        vector = new Vector2((float)Screen.width, 0f);
                                    }
                                }
                                else
                                {
                                    vector = new Vector2((float)Screen.width, (float)(Screen.height / 2));
                                }
                                break;
                            case 36:
                                vector = new Vector2(0f, (float)Screen.height);
                                break;
                        }
                        break;
                    case 20:
                        vector = new Vector2(0f, 0f);
                        break;
                }
                break;
            case 6:
                vector = new Vector2(0f, (float)(Screen.height / 2));
                break;
        }
        this.pos = vector + this.relativePosition;
        this.rect = new Rect(this.pos.x - this.size.x * 0.5f, this.pos.y - this.size.y * 0.5f, this.size.x, this.size.y);
        this.pivot = new Vector2(this.rect.xMin + this.rect.width * 0.5f, this.rect.yMin + this.rect.height * 0.5f);
    }

    // Token: 0x06000CBB RID: 3259 RVA: 0x000A99D0 File Offset: 0x000A7BD0
    /*public void drawRegion(Image arg0, int x0, int y0, int w0, int h0, int arg5, int x, int y, int arg8)
    {
        this._drawRegion(arg0, (float)x0, (float)y0, w0, h0, arg5, x, y, arg8);
    }
*/
    // Token: 0x06000CBC RID: 3260 RVA: 0x000A99F4 File Offset: 0x000A7BF4
    public void _drawRegion(Images image, float x0, float y0, int w, int h, int transform, int x, int y, int anchor)
    {
        if (image == null)
        {
            return;
        }
        if (this.isTranslate)
        {
            x += this.translateX;
            y += this.translateY;
        }
        float num = (float)w;
        float num2 = (float)h;
        float num3 = 0f;
        float num4 = 0f;
        float num5 = 0f;
        float num6 = 0f;
        float num7 = 1f;
        float num8 = 0f;
        int num9 = 1;
        if ((anchor & MyGraphics.HCENTER) == MyGraphics.HCENTER)
        {
            num5 -= num / 2f;
        }
        if ((anchor & MyGraphics.VCENTER) == MyGraphics.VCENTER)
        {
            num6 -= num2 / 2f;
        }
        if ((anchor & MyGraphics.RIGHT) == MyGraphics.RIGHT)
        {
            num5 -= num;
        }
        if ((anchor & MyGraphics.BOTTOM) == MyGraphics.BOTTOM)
        {
            num6 -= num2;
        }
        x += (int)num5;
        y += (int)num6;
        int num10 = 0;
        int num11 = 0;
        if (this.isClip)
        {
            int num12;
            int h2;
            if (transform == 5 && y + w < this.clipY + this.clipH && y > this.clipY)
            {
                num10 = 0;
                num12 = 0;
                num11 = Canvasw;
                h2 = Canvash;
            }
            else
            {
                num10 = this.clipX;
                num12 = this.clipY;
                num11 = this.clipW;
                h2 = this.clipH;
            }
            if (this.isTranslate)
            {
                num10 += this.clipTX;
                num12 += this.clipTY;
            }
            Rect r = new Rect((float)x, (float)y, (float)w, (float)h);
            Rect r2 = new Rect((float)num10, (float)num12, (float)num11, (float)h2);
            Rect rect = this.intersectRect(r, r2);
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }
            num = rect.width;
            num2 = rect.height;
            num3 = rect.x - r.x;
            num4 = rect.y - r.y;
        }
        float num13 = 0f;
        float num14 = 0f;
        if (transform == 2)
        {
            num13 += num;
            num7 = -1f;
            if (this.isClip)
            {
                if (num10 > x)
                {
                    num8 = -num3;
                }
                else if (num10 + num11 < x + w)
                {
                    num8 = (float)(-(float)(num10 + num11 - x - w));
                }
            }
        }
        else if (transform == 1)
        {
            num9 = -1;
            num14 += num2;
        }
        else if (transform == 3)
        {
            num9 = -1;
            num14 += num2;
            num7 = -1f;
            num13 += num;
        }
        int num15 = 0;
        int num16 = 0;
        if (transform == 5 || transform == 6 || transform == 4 || transform == 7)
        {
            this.matrixBackup = GUI.matrix;
            this.size = new Vector2((float)w, (float)h);
            this.relativePosition = new Vector2((float)x, (float)y);
            this.UpdatePos(3);
            if (transform == 6)
            {
                this.UpdatePos(3);
            }
            else if (transform == 5)
            {
                this.size = new Vector2((float)w, (float)h);
                this.UpdatePos(3);
            }
            if (transform == 5)
            {
                GUIUtility.RotateAroundPivot(90f, this.pivot);
            }
            else if (transform == 6)
            {
                GUIUtility.RotateAroundPivot(270f, this.pivot);
            }
            else if (transform == 4)
            {
                GUIUtility.RotateAroundPivot(270f, this.pivot);
                num13 += num;
                num7 = -1f;
                if (this.isClip)
                {
                    if (num10 > x)
                    {
                        num8 = -num3;
                    }
                    else if (num10 + num11 < x + w)
                    {
                        num8 = (float)(-(float)(num10 + num11 - x - w));
                    }
                }
            }
            else if (transform == 7)
            {
                GUIUtility.RotateAroundPivot(270f, this.pivot);
                num9 = -1;
                num14 += num2;
            }
        }
        Graphics.DrawTexture(new Rect((float)x + num3 + num13 + (float)num15, (float)y + num4 + (float)num16 + num14, num * num7, num2 * (float)num9), image.texture, new Rect((x0 + num3 + num8) / (float)image.texture.width, ((float)image.texture.height - num2 - (y0 + num4)) / (float)image.texture.height, num / (float)image.texture.width, num2 / (float)image.texture.height), 0, 0, 0, 0);
        if (transform == 5 || transform == 6 || transform == 4 || transform == 7)
        {
            GUI.matrix = this.matrixBackup;
        }
    }

    // Token: 0x06000CBD RID: 3261 RVA: 0x000A9E98 File Offset: 0x000A8098
    /*public void drawImage(Images image, int x, int y, int anchor)
    {
        if (image == null)
        {
            return;
        }
        this.drawRegion(image, 0, 0, MyGraphics.getImageWidth(image), MyGraphics.getImageHeight(image), 0, x, y, anchor);
    }

    // Token: 0x06000CBE RID: 3262 RVA: 0x000A9EC8 File Offset: 0x000A80C8
    public void drawImage(Images image, int x, int y)
    {
        if (image == null)
        {
            return;
        }
        this.drawRegion(image, 0, 0, MyGraphics.getImageWidth(image), MyGraphics.getImageHeight(image), 0, x, y, MyGraphics.TOP | MyGraphics.LEFT);
    }*/

    // Token: 0x06000CBF RID: 3263 RVA: 0x000A9F00 File Offset: 0x000A8100
    public void drawRoundRect(int x, int y, int w, int h, int arcWidth, int arcHeight)
    {
        this.drawRect(x, y, w, h);
    }

    // Token: 0x06000CC0 RID: 3264 RVA: 0x000A9F10 File Offset: 0x000A8110
    public void fillRoundRect(int x, int y, int width, int height, int arcWidth, int arcHeight)
    {
        this.fillRect(x, y, width, height);
    }

    // Token: 0x06000CC1 RID: 3265 RVA: 0x000A9F20 File Offset: 0x000A8120
    public void reset()
    {
        this.isClip = false;
        this.isTranslate = false;
        this.translateX = 0;
        this.translateY = 0;
    }

    // Token: 0x06000CC2 RID: 3266 RVA: 0x000A9F40 File Offset: 0x000A8140
    public Rect intersectRect(Rect r1, Rect r2)
    {
        float num = r1.x;
        float num2 = r1.y;
        float x = r2.x;
        float y = r2.y;
        float num3 = num;
        num3 += r1.width;
        float num4 = num2;
        num4 += r1.height;
        float num5 = x;
        num5 += r2.width;
        float num6 = y;
        num6 += r2.height;
        if (num < x)
        {
            num = x;
        }
        if (num2 < y)
        {
            num2 = y;
        }
        if (num3 > num5)
        {
            num3 = num5;
        }
        if (num4 > num6)
        {
            num4 = num6;
        }
        num3 -= num;
        num4 -= num2;
        if (num3 < -30000f)
        {
            num3 = -30000f;
        }
        if (num4 < -30000f)
        {
            num4 = -30000f;
        }
        return new Rect(num, num2, (float)((int)num3), (float)((int)num4));
    }

    // Token: 0x06000CC3 RID: 3267 RVA: 0x000AA018 File Offset: 0x000A8218
    /*public void drawImageScale(Image image, int x, int y, int w, int h, int tranform)
    {
        if (image != null)
        {
            Graphics.DrawTexture(new Rect((float)(x + this.translateX), (float)(y + this.translateY), (float)((tranform != 0) ? (-(float)w) : w), (float)h), image.texture);
        }
    }

    // Token: 0x06000CC4 RID: 3268 RVA: 0x000AA058 File Offset: 0x000A8258
    public void drawImageSimple(Image image, int x, int y)
    {
        if (image != null)
        {
            Graphics.DrawTexture(new Rect((float)x, (float)y, (float)image.w, (float)image.h), image.texture);
        }
    }*/

    // Token: 0x06000CC5 RID: 3269 RVA: 0x000AA090 File Offset: 0x000A8290
    public static int getImageWidth(Images image)
    {
        return image.getWidth();
    }

    // Token: 0x06000CC6 RID: 3270 RVA: 0x000AA098 File Offset: 0x000A8298
    public static int getImageHeight(Images image)
    {
        return image.getHeight();
    }

    // Token: 0x0400110A RID: 4362
    public const int BASELINE = 64;

    // Token: 0x0400110B RID: 4363
    public const int SOLID = 0;

    // Token: 0x0400110C RID: 4364
    public const int DOTTED = 1;

    // Token: 0x0400110D RID: 4365
    public const int TRANS_MIRROR = 2;

    // Token: 0x0400110E RID: 4366
    public const int TRANS_MIRROR_ROT180 = 1;

    // Token: 0x0400110F RID: 4367
    public const int TRANS_MIRROR_ROT270 = 4;

    // Token: 0x04001110 RID: 4368
    public const int TRANS_MIRROR_ROT90 = 7;

    // Token: 0x04001111 RID: 4369
    public const int TRANS_NONE = 0;

    // Token: 0x04001112 RID: 4370
    public const int TRANS_ROT180 = 3;

    // Token: 0x04001113 RID: 4371
    public const int TRANS_ROT270 = 6;

    // Token: 0x04001114 RID: 4372
    public const int TRANS_ROT90 = 5;

    // Token: 0x04001115 RID: 4373
    public static int HCENTER = 1;

    // Token: 0x04001116 RID: 4374
    public static int VCENTER = 2;

    // Token: 0x04001117 RID: 4375
    public static int LEFT = 4;

    // Token: 0x04001118 RID: 4376
    public static int RIGHT = 8;

    // Token: 0x04001119 RID: 4377
    public static int TOP = 16;

    // Token: 0x0400111A RID: 4378
    public static int BOTTOM = 32;

    // Token: 0x0400111B RID: 4379
    private float r;

    // Token: 0x0400111C RID: 4380
    private float g;

    // Token: 0x0400111D RID: 4381
    private float b;

    // Token: 0x0400111E RID: 4382
    private float a;

    // Token: 0x0400111F RID: 4383
    public int clipX;

    // Token: 0x04001120 RID: 4384
    public int clipY;

    // Token: 0x04001121 RID: 4385
    public int clipW;

    // Token: 0x04001122 RID: 4386
    public int clipH;

    // Token: 0x04001123 RID: 4387
    private bool isClip;

    // Token: 0x04001124 RID: 4388
    private bool isTranslate = true;

    // Token: 0x04001125 RID: 4389
    private int translateX;

    // Token: 0x04001126 RID: 4390
    private int translateY;

    // Token: 0x04001127 RID: 4391
    public static Hashtable cachedTextures = new Hashtable();

    // Token: 0x04001128 RID: 4392
    private int clipTX;

    // Token: 0x04001129 RID: 4393
    private int clipTY;

    // Token: 0x0400112A RID: 4394
    private Material lineMaterial;

    // Token: 0x0400112B RID: 4395
    public mVector totalLine = new mVector();

    // Token: 0x0400112C RID: 4396
    private int currentBGColor;

    // Token: 0x0400112D RID: 4397
    private Vector2 pos = new Vector2(0f, 0f);

    // Token: 0x0400112E RID: 4398
    private Rect rect;

    // Token: 0x0400112F RID: 4399
    private Matrix4x4 matrixBackup;

    // Token: 0x04001130 RID: 4400
    private Vector2 pivot;

    // Token: 0x04001131 RID: 4401
    public Vector2 size = new Vector2(128f, 128f);

    // Token: 0x04001132 RID: 4402
    public Vector2 relativePosition = new Vector2(0f, 0f);
}
