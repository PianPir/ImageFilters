using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace ImageFilters.Core
{
    public static class Storage
    {
        // Заменяем старый файл только после успешной записи нового.
        public static void Write(string path, Action<Stream> action)
        {
            path = Path.GetFullPath(path);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    action(stream);
                }

                if (File.Exists(path))
                    File.Replace(temp, path, null);
                else
                    File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }
        }

        public static Bitmap Open(string path)
        {
            using (var stream = File.OpenRead(path))
            using (var image = Image.FromStream(stream, true, false))
            {
                Guid format = image.RawFormat.Guid;
                if (format != ImageFormat.Png.Guid && format != ImageFormat.Jpeg.Guid &&
                    format != ImageFormat.Bmp.Guid)
                    throw new InvalidDataException("Выберите изображение PNG, JPEG или BMP.");

                if ((long)image.Width * image.Height > 24000000 || image.Width > 20000 || image.Height > 20000)
                    throw new InvalidDataException("Максимум 24 мегапикселя и 20 000 пикселей по каждой стороне.");

                // В фотографиях поворот камеры хранится в поле Orientation формата EXIF.
                const int orientationId = 0x0112;
                if (image.PropertyIdList.Contains(orientationId))
                {
                    byte orientation = image.GetPropertyItem(orientationId).Value[0];
                    int[] rotations = { 0, 0, 4, 2, 6, 5, 1, 7, 3 };
                    if (orientation < rotations.Length)
                        image.RotateFlip((RotateFlipType)rotations[orientation]);
                }

                var copy = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
                using (var g = Graphics.FromImage(copy))
                {
                    g.CompositingMode = CompositingMode.SourceCopy;
                    g.DrawImageUnscaled(image, 0, 0);
                }
                return copy;
            }
        }

        public static void Export(Bitmap image, string path, int quality)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext != ".png" && ext != ".bmp" && ext != ".jpg" && ext != ".jpeg")
                throw new FormatException("Выберите расширение .png, .jpg, .jpeg или .bmp.");

            Write(path, stream =>
            {
                if (ext == ".png")
                {
                    image.Save(stream, ImageFormat.Png);
                    return;
                }

                // Для JPEG и BMP заменяем прозрачность белым фоном.
                using (var flat = new Bitmap(image.Width, image.Height, PixelFormat.Format24bppRgb))
                {
                    using (var g = Graphics.FromImage(flat))
                    {
                        g.Clear(Color.White);
                        g.DrawImageUnscaled(image, 0, 0);
                    }

                    if (ext == ".bmp")
                    {
                        flat.Save(stream, ImageFormat.Bmp);
                        return;
                    }

                    var jpeg = ImageCodecInfo.GetImageEncoders().First(x => x.FormatID == ImageFormat.Jpeg.Guid);
                    using (var settings = new EncoderParameters(1))
                    {
                        settings.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);
                        flat.Save(stream, jpeg, settings);
                    }
                }
            });
        }
    }
}
