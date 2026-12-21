using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ImageFilters.Core
{
    public static class Convolution
    {
        // За пределами изображения берём крайний пиксель, отражаем координату
        // или возвращаем -1 для чёрного фона.
        private static int Coordinate(int x, int length, int mode)
        {
            if (x >= 0 && x < length) return x;
            if (mode == 2) return -1;
            if (mode == 0 || length == 1) return x < 0 ? 0 : length - 1;
            while (x < 0 || x >= length)
                x = x < 0 ? -x : 2 * length - 2 - x;
            return x;
        }

        private static int Limit(double value)
        {
            if (value < 0) return 0;
            if (value > 255) return 255;
            return (int)(value + 0.5);
        }

        // LockBits даёт доступ сразу ко всей строке, без вызова GetPixel для каждой точки.
        private static void CopyPixels(Bitmap image, int[] pixels, bool read)
        {
            Rectangle rect = new Rectangle(0, 0, image.Width, image.Height);
            ImageLockMode mode = read ? ImageLockMode.ReadOnly : ImageLockMode.WriteOnly;
            BitmapData data = image.LockBits(rect, mode, PixelFormat.Format32bppArgb);
            try
            {
                for (int y = 0; y < rect.Height; y++)
                {
                    IntPtr row = IntPtr.Add(data.Scan0, y * data.Stride);
                    if (read) Marshal.Copy(row, pixels, y * rect.Width, rect.Width);
                    else Marshal.Copy(pixels, y * rect.Width, row, rect.Width);
                }
            }
            finally
            {
                image.UnlockBits(data);
            }
        }

        public static Bitmap Apply(Bitmap image, Kernel filter, Preferences settings,
                                   CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            int width = image.Width;
            int height = image.Height;
            int radius = filter.Size / 2;
            int[] original = new int[width * height];
            int[] result = new int[width * height];
            CopyPixels(image, original, true);

            int[] threads = { -1, 1, 2, 4, 8 };
            ParallelOptions options = new ParallelOptions();
            options.CancellationToken = token;
            options.MaxDegreeOfParallelism = threads[settings.Workers];

            // Потоки читают один исходный массив и записывают разные строки результата.
            Parallel.For(0, height, options, y =>
            {
                for (int x = 0; x < width; x++)
                {
                    double red = 0, green = 0, blue = 0;
                    for (int i = 0; i < filter.Size; i++)
                    {
                        int sy = Coordinate(y + radius - i, height, settings.Border);
                        if (sy == -1) continue;

                        for (int j = 0; j < filter.Size; j++)
                        {
                            double weight = filter.Values[i * filter.Size + j];
                            if (weight == 0) continue;
                            int sx = Coordinate(x + radius - j, width, settings.Border);
                            if (sx == -1) continue;

                            Color pixel = Color.FromArgb(original[sy * width + sx]);
                            red += pixel.R * weight;
                            green += pixel.G * weight;
                            blue += pixel.B * weight;
                        }
                    }

                    int index = y * width + x;
                    int alpha = settings.KeepAlpha ? Color.FromArgb(original[index]).A : 255;
                    int r = Limit(red / filter.Divisor + filter.Offset);
                    int g = Limit(green / filter.Divisor + filter.Offset);
                    int b = Limit(blue / filter.Divisor + filter.Offset);
                    result[index] = Color.FromArgb(alpha, r, g, b).ToArgb();
                }
            });

            token.ThrowIfCancellationRequested();

            Bitmap output = new Bitmap(width, height);
            CopyPixels(output, result, false);
            return output;
        }
    }
}
