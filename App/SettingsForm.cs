using System.Windows.Forms;
using ImageFilters.Core;

namespace ImageFilters
{
    public partial class SettingsForm : Form
    {
        private ComboBox border, workers, format, initial;
        private CheckBox alpha, demo, automatic, time;
        private NumericUpDown quality = new NumericUpDown();

        public SettingsForm() : this(new Preferences())
        {
        }

        public SettingsForm(Preferences p)
        {
            InitializeComponent();

            border = Choice("Края изображения", 15,
                new[] { "Повтор пикселя", "Отражение", "Чёрный фон" }, p.Border);
            workers = Choice("Максимум потоков", 52,
                new[] { "Автоматически", "1", "2", "4", "8" }, p.Workers);
            format = Choice("Формат сохранения", 89, new[] { "PNG", "JPEG", "BMP" }, p.Format);
            initial = Choice("Фильтр при запуске", 126, Kernel.Names, p.InitialFilter);

            Controls.Add(new Label { Text = "Качество JPEG, %", Left = 15, Top = 166, Width = 170 });
            quality.SetBounds(192, 163, 226, 25);
            quality.Minimum = 1;
            quality.Value = p.JpegQuality;
            Controls.Add(quality);

            alpha = Flag("Сохранять прозрачность пикселей", 196, p.KeepAlpha);
            demo = Flag("Открывать пример при запуске", 224, p.OpenDemo);
            automatic = Flag("Применять фильтр при открытии файла", 252, p.AutoApply);
            time = Flag("Показывать время обработки", 280, p.ShowTime);
        }

        private ComboBox Choice(string text, int y, string[] items, int selected)
        {
            Controls.Add(new Label { Text = text, Left = 15, Top = y + 3, Width = 174 });

            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.SetBounds(192, y, 226, 25);
            box.Items.AddRange(items);
            box.SelectedIndex = selected;
            Controls.Add(box);
            return box;
        }

        private CheckBox Flag(string text, int y, bool value)
        {
            CheckBox box = new CheckBox();
            box.Text = text;
            box.SetBounds(17, y, 400, 24);
            box.Checked = value;
            Controls.Add(box);
            return box;
        }

        public Preferences ReadSettings()
        {
            return new Preferences
            {
                Border = border.SelectedIndex,
                Workers = workers.SelectedIndex,
                Format = format.SelectedIndex,
                InitialFilter = initial.SelectedIndex,
                JpegQuality = (int)quality.Value,
                KeepAlpha = alpha.Checked,
                OpenDemo = demo.Checked,
                AutoApply = automatic.Checked,
                ShowTime = time.Checked
            };
        }
    }
}
