using System.Drawing;

namespace ToolDrawMapKPAH.Class
{
    public static class Datagame
    {
        public static int countTileSet;
        public class ImageWithId
        {
            public int Id { get; set; }
            public Image Image { get; set; }
        }

        public class TreeWithId
        {
            public int Id { get; set; }
            public Image Image { get; set; }
            public Size size { get; set; }
        }

        public static ImageWithId[] CutImageIntoSmaller(Image originalImage, int width, int height, int numColumns, int numRows)
        {
            int totalImages = numColumns * numRows;
            ImageWithId[] smallImagesWithIds = new ImageWithId[totalImages];

            int index = 0;
            for (int y = 0; y < numRows; y++)
            {
                for (int x = 0; x < numColumns; x++)
                {
                    Rectangle rect = new Rectangle(x * width, y * height, width, height);
                    Bitmap smallBitmap = new Bitmap(rect.Width, rect.Height);
                    using (Graphics g = Graphics.FromImage(smallBitmap))
                    {
                        g.DrawImage(originalImage, 0, 0, rect, GraphicsUnit.Pixel);
                    }

                    ImageWithId imageWithId = new ImageWithId
                    {
                        Id = index + 1,
                        Image = smallBitmap
                    };

                    smallImagesWithIds[index++] = imageWithId;
                }
            }

            return smallImagesWithIds;
        }
        public static ImageWithId[] smallImagesWithIds;
        public static TreeWithId[] TreeImageId;

    }
}
