using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;
using ImageFilters.Core;

namespace ImageFilters
{
    public partial class MainForm : Form
    {
        private readonly string settingsFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ImageFilters", "settings.xml");
        private string sourceFile;
        private Preferences settings;
        private CancellationTokenSource operation;
        private bool filling, closing;

        public MainForm()
        {
            InitializeComponent();
            try
            {
                settings = Preferences.Load(settingsFile);
            }
            catch (Exception)
            {
                // Повреждённый файл настроек не должен мешать запуску.
                settings = new Preferences();
            }

            filters.Items.AddRange(Kernel.Names);
            filters.Items.Add("Свой фильтр");
            sizes.Items.AddRange(new[] { "3 × 3", "5 × 5", "7 × 7", "9 × 9" });
            matrix.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            FillTable(Kernel.Preset(settings.InitialFilter), settings.InitialFilter);
        }

        private void FormShown(object sender, EventArgs e)
        {
            if (settings.OpenDemo) DemoClick(sender, e);
        }

        private void DemoClick(object sender, EventArgs e)
        {
            OpenImage(Path.Combine(Application.StartupPath, "Demo", "Горное озеро.jpg"));
        }

        private void OpenClick(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp";
                if (dialog.ShowDialog(this) == DialogResult.OK) OpenImage(dialog.FileName);
            }
        }

        private void OpenImage(string file)
        {
            try
            {
                Bitmap image = Storage.Open(file);
                if (picture0.Image != null) picture0.Image.Dispose();
                picture0.Image = image;
                sourceFile = file;
                ClearResult();
                if (settings.AutoApply) ApplyClick(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Error(ex);
            }
        }

        private void ClearResult()
        {
            if (picture1.Image != null) picture1.Image.Dispose();
            picture1.Image = null;
            btnSave.Enabled = false;
            btnApply.Enabled = picture0.Image != null;
            if (picture0.Image != null)
            {
                status.Text = string.Format("{0}     {1} × {2} пикс.     Нажмите «Применить фильтр»",
                    Path.GetFileName(sourceFile), picture0.Image.Width, picture0.Image.Height);
            }
        }

        private void SelectFilter(object sender, EventArgs e)
        {
            int index = filters.SelectedIndex;
            FillTable(Kernel.Preset(index), index);
        }

        // При заполнении таблицы игнорируем события изменения ячеек.
        private void FillTable(Kernel filter, int index)
        {
            filling = true;
            int n = filter.Size;
            filters.SelectedIndex = index;
            sizes.SelectedIndex = (n - 3) / 2;
            matrix.Columns.Clear();
            matrix.ColumnCount = n;
            matrix.RowCount = n;

            int width = matrix.Width - 2;
            int height = matrix.Height - 2;
            for (int i = 0; i < n; i++)
            {
                matrix.Columns[i].Width = width * (i + 1) / n - width * i / n;
                matrix.Rows[i].Height = height * (i + 1) / n - height * i / n;
                for (int j = 0; j < n; j++)
                    matrix[j, i].Value = filter.Values[i * n + j].ToString("R");
            }
            matrix.CurrentCell = null;
            divisor.Text = filter.Divisor.ToString("R");
            offset.Text = filter.Offset.ToString("R");
            filling = false;
            ClearResult();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (filling) return;
            filters.SelectedIndex = Kernel.Names.Length;
            ClearResult();
        }

        private Kernel ReadTable()
        {
            matrix.EndEdit();
            int n = matrix.RowCount;
            double[] values = new double[n * n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    values[i * n + j] = Kernel.Number(Convert.ToString(matrix[j, i].Value));
            }
            return new Kernel(values, Kernel.Number(divisor.Text), Kernel.Number(offset.Text));
        }

        private void ChangeSize(object sender, EventArgs e)
        {
            try
            {
                int n = sizes.SelectedIndex * 2 + 3;
                Kernel old = ReadTable();
                int shift = (n - old.Size) / 2;
                double[] values = new double[n * n];

                // Совмещаем центры старой и новой матриц.
                for (int i = 0; i < old.Size; i++)
                {
                    for (int j = 0; j < old.Size; j++)
                    {
                        int row = i + shift, col = j + shift;
                        if (row >= 0 && row < n && col >= 0 && col < n)
                            values[row * n + col] = old.Values[i * old.Size + j];
                    }
                }

                FillTable(new Kernel(values, old.Divisor, old.Offset), Kernel.Names.Length);
            }
            catch (Exception ex)
            {
                sizes.SelectedIndex = (matrix.RowCount - 3) / 2;
                Error(ex);
            }
        }

        private async void ApplyClick(object sender, EventArgs e)
        {
            if (operation != null)
            {
                operation.Cancel();
                return;
            }

            try
            {
                Kernel filter = ReadTable();
                ClearResult();
                operation = new CancellationTokenSource();
                SetBusy(true);
                status.Text = "Обработка изображения…";
                Stopwatch watch = Stopwatch.StartNew();

                // Работаем с копией, чтобы форма могла рисовать оригинал во время расчёта.
                using (Bitmap copy = (Bitmap)picture0.Image.Clone())
                {
                    var token = operation.Token;
                    Bitmap result = await Task.Run(() =>
                        Convolution.Apply(copy, filter, settings, token), token);

                    // Отмена могла прийти, пока форма ждала возврата в поток интерфейса.
                    if (token.IsCancellationRequested)
                    {
                        result.Dispose();
                        status.Text = "Обработка отменена.";
                        return;
                    }
                    picture1.Image = result;
                }

                watch.Stop();
                status.Text = string.Format("{0}     {1}     {2}", Path.GetFileName(sourceFile), filters.Text, sizes.Text);
                if (settings.ShowTime) status.Text += "     " + watch.ElapsedMilliseconds + " мс";
            }
            catch (OperationCanceledException)
            {
                status.Text = "Обработка отменена.";
            }
            catch (Exception ex)
            {
                status.Text = ex.Message;
                Error(ex);
            }
            finally
            {
                if (operation != null) operation.Dispose();
                operation = null;
                SetBusy(false);
                if (closing) Close();
            }
        }

        private void SetBusy(bool busy)
        {
            foreach (Control control in group.Controls)
                if (control != btnApply) control.Enabled = !busy;
            btnOpen.Enabled = btnOptions.Enabled = btnDemo.Enabled = !busy;
            btnSave.Enabled = !busy && picture1.Image != null;
            btnApply.Text = busy ? "Отменить" : "Применить фильтр";
        }

        private void SaveClick(object sender, EventArgs e)
        {
            if (picture1.Image == null) return;
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
                dialog.FilterIndex = settings.Format + 1;
                dialog.FileName = Path.GetFileNameWithoutExtension(sourceFile) + "_результат";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    if (String.Equals(dialog.FileName, sourceFile, StringComparison.OrdinalIgnoreCase))
                        throw new IOException("Укажите другое имя.");
                    Storage.Export((Bitmap)picture1.Image, dialog.FileName, settings.JpegQuality);
                    status.Text = "Сохранено: " + Path.GetFileName(dialog.FileName);
                }
                catch (Exception ex)
                {
                    Error(ex);
                }
            }
        }

        private void ImportClick(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Фильтр|*.kernel";
                dialog.InitialDirectory = Path.Combine(Application.StartupPath, "Filters");
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    FillTable(Kernel.Load(dialog.FileName), Kernel.Names.Length);
                }
                catch (Exception ex)
                {
                    Error(ex);
                }
            }
        }

        private void ExportClick(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Фильтр|*.kernel";
                dialog.FileName = "Мой фильтр";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    ReadTable().Save(dialog.FileName);
                    status.Text = "Фильтр сохранён.";
                }
                catch (Exception ex)
                {
                    Error(ex);
                }
            }
        }

        private void OptionsClick(object sender, EventArgs e)
        {
            using (var dialog = new SettingsForm(settings))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Preferences next = dialog.ReadSettings();
                    next.Save(settingsFile);
                    if (next.Border != settings.Border || next.KeepAlpha != settings.KeepAlpha)
                        ClearResult();
                    settings = next;
                    status.Text = "Настройки сохранены.";
                }
                catch (Exception ex)
                {
                    Error(ex);
                }
            }
        }

        private void Error(Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BeforeClosing(object sender, FormClosingEventArgs e)
        {
            if (operation != null)
            {
                e.Cancel = true;
                closing = true;
                operation.Cancel();
                return;
            }
            if (picture0.Image != null) picture0.Image.Dispose();
            if (picture1.Image != null) picture1.Image.Dispose();
        }
    }
}
