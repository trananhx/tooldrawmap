using System;
using System.Threading;
using UnityEngine;

// Token: 0x020000FD RID: 253
public class Images
{
    // Token: 0x06000C87 RID: 3207 RVA: 0x000A84DC File Offset: 0x000A66DC
    public static Images createEmptyImages()
    {
        return Images.__createEmptyImages();
    }

    // Token: 0x06000C88 RID: 3208 RVA: 0x000A84E4 File Offset: 0x000A66E4
    public static Images createImages(string filename)
    {
        return Images.__createImages(filename);
    }

    // Token: 0x06000C89 RID: 3209 RVA: 0x000A84EC File Offset: 0x000A66EC
    public static Images createImages(byte[] ImagesData)
    {
        return Images.__createImages(ImagesData);
    }

    // Token: 0x06000C8A RID: 3210 RVA: 0x000A84F4 File Offset: 0x000A66F4
    public static Images createImages(Images src, int x, int y, int w, int h, int transform)
    {
        return Images.__createImages(src, x, y, w, h, transform);
    }

    // Token: 0x06000C8B RID: 3211 RVA: 0x000A8504 File Offset: 0x000A6704
    public static Images createImages(int w, int h)
    {
        return Images.__createImages(w, h);
    }

    // Token: 0x06000C8C RID: 3212 RVA: 0x000A8510 File Offset: 0x000A6710
    public static void update()
    {
        if (Images.status == 2)
        {
            Images.status = 1;
            Images.imgTemp = Images.__createEmptyImages();
            Images.status = 0;
        }
        else if (Images.status == 3)
        {
            Images.status = 1;
            Images.imgTemp = Images.__createImages(Images.filenametemp);
            Images.status = 0;
        }
        else if (Images.status == 4)
        {
            Images.status = 1;
            Images.imgTemp = Images.__createImages(Images.datatemp);
            Images.status = 0;
        }
        else if (Images.status == 5)
        {
            Images.status = 1;
            Images.imgTemp = Images.__createImages(Images.imgSrcTemp, Images.xtemp, Images.ytemp, Images.wtemp, Images.htemp, Images.transformtemp);
            Images.status = 0;
        }
        else if (Images.status == 6)
        {
            Images.status = 1;
            Images.imgTemp = Images.__createImages(Images.wtemp, Images.htemp);
            Images.status = 0;
        }
    }

    // Token: 0x06000C8D RID: 3213 RVA: 0x000A8608 File Offset: 0x000A6808
    private static Images _createEmptyImages()
    {
        if (Images.status != 0)
        {
            Debug.LogError("CANNOT CREATE EMPTY Images WHEN CREATING OTHER Images");
            return null;
        }
        Images.imgTemp = null;
        Images.status = 2;
        int i;
        for (i = 0; i < 500; i++)
        {
            Thread.Sleep(5);
            if (Images.status == 0)
            {
                break;
            }
        }
        if (i == 500)
        {
            Debug.LogError("TOO LONG FOR CREATE EMPTY Images");
            Images.status = 0;
        }
        return Images.imgTemp;
    }

    // Token: 0x06000C8E RID: 3214 RVA: 0x000A8684 File Offset: 0x000A6884
    private static Images _createImages(string filename)
    {
        if (Images.status != 0)
        {
            Debug.LogError("CANNOT CREATE Images " + filename + " WHEN CREATING OTHER Images");
            return null;
        }
        Images.imgTemp = null;
        Images.filenametemp = filename;
        Images.status = 3;
        int i;
        for (i = 0; i < 500; i++)
        {
            Thread.Sleep(5);
            if (Images.status == 0)
            {
                break;
            }
        }
        if (i == 500)
        {
            Debug.LogError("TOO LONG FOR CREATE Images " + filename);
            Images.status = 0;
        }
        return Images.imgTemp;
    }

    // Token: 0x06000C8F RID: 3215 RVA: 0x000A8718 File Offset: 0x000A6918
    private static Images _createImages(byte[] ImagesData)
    {
        if (Images.status != 0)
        {
            Debug.LogError("CANNOT CREATE Images(FromArray) WHEN CREATING OTHER Images");
            return null;
        }
        Images.imgTemp = null;
        Images.datatemp = ImagesData;
        Images.status = 4;
        int i;
        for (i = 0; i < 500; i++)
        {
            Thread.Sleep(5);
            if (Images.status == 0)
            {
                break;
            }
        }
        if (i == 500)
        {
            Debug.LogError("TOO LONG FOR CREATE Images(FromArray)");
            Images.status = 0;
        }
        return Images.imgTemp;
    }

    // Token: 0x06000C90 RID: 3216 RVA: 0x000A8798 File Offset: 0x000A6998
    private static Images _createImages(Images src, int x, int y, int w, int h, int transform)
    {
        if (Images.status != 0)
        {
            Debug.LogError("CANNOT CREATE Images(FromSrcPart) WHEN CREATING OTHER Images");
            return null;
        }
        Images.imgTemp = null;
        Images.imgSrcTemp = src;
        Images.xtemp = x;
        Images.ytemp = y;
        Images.wtemp = w;
        Images.htemp = h;
        Images.transformtemp = transform;
        Images.status = 5;
        int i;
        for (i = 0; i < 500; i++)
        {
            Thread.Sleep(5);
            if (Images.status == 0)
            {
                break;
            }
        }
        if (i == 500)
        {
            Debug.LogError("TOO LONG FOR CREATE Images(FromSrcPart)");
            Images.status = 0;
        }
        return Images.imgTemp;
    }

    // Token: 0x06000C91 RID: 3217 RVA: 0x000A8838 File Offset: 0x000A6A38
    private static Images _createImages(int w, int h)
    {
        if (Images.status != 0)
        {
            Debug.LogError("CANNOT CREATE Images(w,h) WHEN CREATING OTHER Images");
            return null;
        }
        Images.imgTemp = null;
        Images.wtemp = w;
        Images.htemp = h;
        Images.status = 6;
        int i;
        for (i = 0; i < 500; i++)
        {
            Thread.Sleep(5);
            if (Images.status == 0)
            {
                break;
            }
        }
        if (i == 500)
        {
            Debug.LogError("TOO LONG FOR CREATE Images(w,h)");
            Images.status = 0;
        }
        return Images.imgTemp;
    }

    // Token: 0x06000C92 RID: 3218 RVA: 0x000A88C0 File Offset: 0x000A6AC0
    private static Images __createImages(string filename)
    {
        Images Images = new Images();
        TextAsset textAsset = (TextAsset)Resources.Load(filename, typeof(TextAsset));
        if (textAsset == null || textAsset.bytes == null || textAsset.bytes.Length == 0)
        {
            Debug.LogError("Create Images " + filename + " fail");
            return null;
        }
        Images.texture.LoadImage(textAsset.bytes);
        Images.w = Images.texture.width;
        Images.h = Images.texture.height;
        Images.setTextureQuality(Images);

        return Images;
    }

    // Token: 0x06000C93 RID: 3219 RVA: 0x000A8960 File Offset: 0x000A6B60
    private static Images __createImages(byte[] ImagesData)
    {
        if (ImagesData == null || ImagesData.Length == 0)
        {
            Debug.LogError("Create Images from byte array fail");
            return null;
        }
        Images Images = new Images();
        try
        {
            Images.texture.LoadImage(ImagesData);
            Images.w = Images.texture.width;
            Images.h = Images.texture.height;
            Images.setTextureQuality(Images);
        }
        catch (Exception ex)
        {
            Debug.LogError("CREAT Images FROM ARRAY FAIL \n" + Environment.StackTrace);
        }
        return Images;
    }

    // Token: 0x06000C94 RID: 3220 RVA: 0x000A8A00 File Offset: 0x000A6C00
    private static Images __createImages(Images src, int x, int y, int w, int h, int transform)
    {
        Images Images = new Images();
        Images.texture = new Texture2D(w, h);
        y = src.texture.height - y - h;
        for (int i = 0; i < w; i++)
        {
            for (int j = 0; j < h; j++)
            {
                int num = i;
                if (transform == 2)
                {
                    num = w - i;
                }
                int num2 = j;
                Images.texture.SetPixel(i, j, src.texture.GetPixel(x + num, y + num2));
            }
        }
        Images.texture.Apply();
        Images.w = Images.texture.width;
        Images.h = Images.texture.height;
        Images.setTextureQuality(Images);
        return Images;
    }

    // Token: 0x06000C95 RID: 3221 RVA: 0x000A8ABC File Offset: 0x000A6CBC
    private static Images __createEmptyImages()
    {
        return new Images();
    }

    // Token: 0x06000C96 RID: 3222 RVA: 0x000A8AC4 File Offset: 0x000A6CC4
    public static Images __createImages(int w, int h)
    {
        Images Images = new Images();
        Images.texture = new Texture2D(w, h);
        Images.w = w;
        Images.h = h;
        Images.setTextureQuality(Images);
        return Images;
    }

    // Token: 0x06000C97 RID: 3223 RVA: 0x000A8AFC File Offset: 0x000A6CFC
    public static Images creatImagesByImages(Images i)
    {
        int width = i.getWidth();
        int height = i.getHeight();
        return new Images
        {
            texture = new Texture2D(width, height)
        };
    }

    // Token: 0x06000C98 RID: 3224 RVA: 0x000A8B2C File Offset: 0x000A6D2C
    public static byte convertSbyteToByte(sbyte var)
    {
        if ((int)var > 0)
        {
            return (byte)var;
        }
        return (byte)((int)var + 256);
    }

    // Token: 0x06000C99 RID: 3225 RVA: 0x000A8B44 File Offset: 0x000A6D44
    public static byte[] convertArrSbyteToArrByte(sbyte[] var)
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

    // Token: 0x06000C9A RID: 3226 RVA: 0x000A8B94 File Offset: 0x000A6D94
    public static Images createImages(sbyte[] ImagesData, int offset, int lenght)
    {
        if (offset + lenght > ImagesData.Length)
        {
            return null;
        }
        sbyte[] array = new sbyte[lenght];
        for (int i = 0; i < lenght; i++)
        {
            array[i] = ImagesData[i + offset];
        }
        byte[] ImagesData2 = Images.convertArrSbyteToArrByte(array);
        return Images.createImages(ImagesData2);
    }

    // Token: 0x06000C9B RID: 3227 RVA: 0x000A8BDC File Offset: 0x000A6DDC
    public int getWidth()
    {
        return this.w;
    }

    // Token: 0x06000C9C RID: 3228 RVA: 0x000A8BE4 File Offset: 0x000A6DE4
    public int getHeight()
    {
        return this.h;
    }

    // Token: 0x06000C9D RID: 3229 RVA: 0x000A8BEC File Offset: 0x000A6DEC
    // Token: 0x06000C9E RID: 3230 RVA: 0x000A8BFC File Offset: 0x000A6DFC
    private static void setTextureQuality(Texture2D texture)
    {
        texture.anisoLevel = 0;
        texture.filterMode = FilterMode.Point;
        texture.mipMapBias = 0f;
        texture.wrapMode = TextureWrapMode.Clamp;
    }

    internal static void setTextureQuality(Images image)
    {
        Images.setTextureQuality(image.texture);
    }

    // Token: 0x040010F8 RID: 4344
    private const int INTERVAL = 5;

    // Token: 0x040010F9 RID: 4345
    private const int MAXTIME = 500;

    // Token: 0x040010FA RID: 4346
    public Texture2D texture = new Texture2D(1, 1);

    // Token: 0x040010FB RID: 4347
    public static Images imgTemp;

    // Token: 0x040010FC RID: 4348
    public static string filenametemp;

    // Token: 0x040010FD RID: 4349
    public static byte[] datatemp;

    // Token: 0x040010FE RID: 4350
    public static Images imgSrcTemp;

    // Token: 0x040010FF RID: 4351
    public static int xtemp;

    // Token: 0x04001100 RID: 4352
    public static int ytemp;

    // Token: 0x04001101 RID: 4353
    public static int wtemp;

    // Token: 0x04001102 RID: 4354
    public static int htemp;

    // Token: 0x04001103 RID: 4355
    public static int transformtemp;

    // Token: 0x04001104 RID: 4356
    public int w;

    // Token: 0x04001105 RID: 4357
    public int h;

    // Token: 0x04001106 RID: 4358
    public static int status;
}
