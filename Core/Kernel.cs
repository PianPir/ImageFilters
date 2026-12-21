using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Linq;

namespace ImageFilters.Core
{
    // Коэффициенты записаны в том порядке, в котором они видны в редакторе.
    public sealed class Kernel
    {
        public readonly int Size;
        public readonly double[] Values;
        public readonly double Divisor, Offset;
        public static readonly string[] Names =
        {
            "Повышение резкости", "Размытие по Гауссу", "Усреднение",
            "Выделение границ", "Тиснение", "Размытие в движении", "Без изменений"
        };

        public Kernel(double[] values, double divisor, double offset)
        {
            Size = (int)Math.Sqrt(values.Length);
            if (Size < 3 || Size > 9 || Size % 2 == 0 || Size * Size != values.Length)
                throw new FormatException("Допустимы квадратные матрицы 3, 5, 7 и 9.");
            if (!Valid(divisor) || Math.Abs(divisor) < 0.000001)
                throw new FormatException("Делитель должен быть ненулевым числом от 0,000001 до 10000 по модулю.");
            if (!Valid(offset) || Math.Abs(offset) > 255)
                throw new FormatException("Смещение должно быть от −255 до 255.");
            if (!values.All(Valid))
                throw new FormatException("Коэффициенты должны быть от −10000 до 10000.");
            Values = (double[])values.Clone();
            Divisor = divisor;
            Offset = offset;
        }

        private static bool Valid(double n)
        {
            return Math.Abs(n) <= 10000;
        }

        public static double Number(string s)
        {
            double n;
            if (!double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out n) || !Valid(n))
                throw new FormatException("Введите число от −10000 до 10000. Дробную часть можно отделять точкой или запятой.");
            return n;
        }

        public static Kernel Preset(int id)
        {
            switch (id)
            {
                case 0: // Повышение резкости
                    return new Kernel(new double[] {
                         0, -1,  0,
                        -1,  5, -1,
                         0, -1,  0
                    }, 1, 0);
                case 1: // Размытие по Гауссу
                    return new Kernel(new double[] {
                        1,  4,  6,  4, 1,
                        4, 16, 24, 16, 4,
                        6, 24, 36, 24, 6,
                        4, 16, 24, 16, 4,
                        1,  4,  6,  4, 1
                    }, 256, 0);
                case 2: // Усреднение по квадрату 7 × 7
                    double[] average = new double[49];
                    for (int i = 0; i < average.Length; i++) average[i] = 1;
                    return new Kernel(average, 49, 0);
                case 3: // Выделение границ
                    return new Kernel(new double[] {
                        -1, -1, -1,
                        -1,  8, -1,
                        -1, -1, -1
                    }, 1, 0);
                case 4: // Тиснение
                    return new Kernel(new double[] {
                        -2, -1, 0,
                        -1,  0, 1,
                         0,  1, 2
                    }, 1, 128);
                case 5: // Размытие по главной диагонали
                    double[] motion = new double[81];
                    for (int i = 0; i < 9; i++) motion[i * 9 + i] = 1;
                    return new Kernel(motion, 9, 0);
                default: // Исходный цвет пикселя
                    return new Kernel(new double[] {
                        0, 0, 0,
                        0, 1, 0,
                        0, 0, 0
                    }, 1, 0);
            }
        }

        public void Save(string path)
        {
            var culture = CultureInfo.InvariantCulture;
            var text = new StringBuilder("MATRIX 1\r\n");
            text.AppendLine(Size + " " + Divisor.ToString("R", culture) + " " + Offset.ToString("R", culture));
            for (int i = 0; i < Values.Length; i++)
            {
                text.Append(Values[i].ToString("R", culture));
                text.Append((i + 1) % Size == 0 ? "\r\n" : " ");
            }

            byte[] data = Encoding.UTF8.GetBytes(text.ToString());
            Storage.Write(path, stream => stream.Write(data, 0, data.Length));
        }

        public static Kernel Load(string path)
        {
            if (new FileInfo(path).Length > 32768)
                throw new FormatException("Файл фильтра слишком велик.");

            string[] parts = File.ReadAllText(path).Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            int size;
            if (parts.Length < 5 || (parts[0] != "MATRIX" && parts[0] != "SPECTRUM") || parts[1] != "1" ||
                !int.TryParse(parts[2], out size) || size < 3 || size > 9 || size % 2 == 0 ||
                parts.Length != 5 + size * size)
            {
                throw new FormatException("Проверьте заголовок, размер и количество чисел в файле фильтра.");
            }

            double divisor = Number(parts[3]);
            double offset = Number(parts[4]);
            double[] values = new double[size * size];
            for (int i = 0; i < values.Length; i++)
                values[i] = Number(parts[i + 5]);

            return new Kernel(values, divisor, offset);
        }
    }
}
