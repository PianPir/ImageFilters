namespace ImageFilters
{
    partial class MainForm
    {
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnDemo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnOptions;
        private System.Windows.Forms.TableLayoutPanel images;
        private System.Windows.Forms.Label heading0;
        private System.Windows.Forms.PictureBox picture0;
        private System.Windows.Forms.Label heading1;
        private System.Windows.Forms.PictureBox picture1;
        private System.Windows.Forms.GroupBox group;
        private System.Windows.Forms.ComboBox filters;
        private System.Windows.Forms.Label sizeTitle;
        private System.Windows.Forms.ComboBox sizes;
        private System.Windows.Forms.DataGridView matrix;
        private System.Windows.Forms.Label divTitle;
        private System.Windows.Forms.Label offTitle;
        private System.Windows.Forms.TextBox divisor;
        private System.Windows.Forms.TextBox offset;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label status;

        private void InitializeComponent()
        {
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnDemo = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnOptions = new System.Windows.Forms.Button();
            this.images = new System.Windows.Forms.TableLayoutPanel();
            this.heading0 = new System.Windows.Forms.Label();
            this.picture0 = new System.Windows.Forms.PictureBox();
            this.heading1 = new System.Windows.Forms.Label();
            this.picture1 = new System.Windows.Forms.PictureBox();
            this.group = new System.Windows.Forms.GroupBox();
            this.filters = new System.Windows.Forms.ComboBox();
            this.sizeTitle = new System.Windows.Forms.Label();
            this.sizes = new System.Windows.Forms.ComboBox();
            this.matrix = new System.Windows.Forms.DataGridView();
            this.divTitle = new System.Windows.Forms.Label();
            this.offTitle = new System.Windows.Forms.Label();
            this.divisor = new System.Windows.Forms.TextBox();
            this.offset = new System.Windows.Forms.TextBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // btnOpen
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Location = new System.Drawing.Point(12, 10);
            this.btnOpen.Size = new System.Drawing.Size(160, 32);
            this.btnOpen.Text = "Открыть изображение";
            this.Controls.Add(this.btnOpen);
            // btnDemo
            this.btnDemo.Name = "btnDemo";
            this.btnDemo.Location = new System.Drawing.Point(180, 10);
            this.btnDemo.Size = new System.Drawing.Size(96, 32);
            this.btnDemo.Text = "Пример";
            this.Controls.Add(this.btnDemo);
            // btnSave
            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new System.Drawing.Point(284, 10);
            this.btnSave.Size = new System.Drawing.Size(174, 32);
            this.btnSave.Text = "Сохранить результат";
            this.Controls.Add(this.btnSave);
            // btnOptions
            this.btnOptions.Name = "btnOptions";
            this.btnOptions.Location = new System.Drawing.Point(914, 10);
            this.btnOptions.Size = new System.Drawing.Size(132, 32);
            this.btnOptions.Text = "Настройки";
            this.btnOptions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.btnOptions);
            // images
            this.images.Name = "images";
            this.images.Location = new System.Drawing.Point(9, 48);
            this.images.Size = new System.Drawing.Size(738, 495);
            this.images.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.images.ColumnCount = 2;
            this.images.RowCount = 2;
            this.images.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.images.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.images.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.images.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.Controls.Add(this.images);
            // heading0
            this.heading0.Name = "heading0";
            this.heading0.Location = new System.Drawing.Point(0, 0);
            this.heading0.Size = new System.Drawing.Size(220, 23);
            this.heading0.Text = "Исходное изображение";
            this.heading0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // picture0
            this.picture0.Name = "picture0";
            this.picture0.Location = new System.Drawing.Point(0, 0);
            this.picture0.Size = new System.Drawing.Size(360, 465);
            this.picture0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picture0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picture0.BackColor = System.Drawing.Color.White;
            this.picture0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.images.Controls.Add(this.heading0, 0, 0);
            this.images.Controls.Add(this.picture0, 0, 1);
            // heading1
            this.heading1.Name = "heading1";
            this.heading1.Location = new System.Drawing.Point(0, 0);
            this.heading1.Size = new System.Drawing.Size(220, 23);
            this.heading1.Text = "Результат";
            this.heading1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // picture1
            this.picture1.Name = "picture1";
            this.picture1.Location = new System.Drawing.Point(0, 0);
            this.picture1.Size = new System.Drawing.Size(360, 465);
            this.picture1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picture1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picture1.BackColor = System.Drawing.Color.White;
            this.picture1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.images.Controls.Add(this.heading1, 1, 0);
            this.images.Controls.Add(this.picture1, 1, 1);
            // group
            this.group.Name = "group";
            this.group.Location = new System.Drawing.Point(758, 52);
            this.group.Size = new System.Drawing.Size(288, 488);
            this.group.Text = "Параметры фильтра";
            this.group.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.Controls.Add(this.group);
            // filters
            this.filters.Name = "filters";
            this.filters.Location = new System.Drawing.Point(14, 26);
            this.filters.Size = new System.Drawing.Size(260, 26);
            this.filters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.group.Controls.Add(this.filters);
            // sizeTitle
            this.sizeTitle.Name = "sizeTitle";
            this.sizeTitle.Location = new System.Drawing.Point(13, 62);
            this.sizeTitle.Size = new System.Drawing.Size(165, 25);
            this.sizeTitle.Text = "Размер матрицы";
            this.sizeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.group.Controls.Add(this.sizeTitle);
            // sizes
            this.sizes.Name = "sizes";
            this.sizes.Location = new System.Drawing.Point(176, 62);
            this.sizes.Size = new System.Drawing.Size(98, 25);
            this.sizes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.group.Controls.Add(this.sizes);
            // matrix
            this.matrix.Name = "matrix";
            this.matrix.Location = new System.Drawing.Point(14, 99);
            this.matrix.Size = new System.Drawing.Size(260, 217);
            this.matrix.AllowUserToAddRows = false;
            this.matrix.AllowUserToDeleteRows = false;
            this.matrix.AllowUserToResizeRows = false;
            this.matrix.AllowUserToResizeColumns = false;
            this.matrix.ColumnHeadersVisible = false;
            this.matrix.RowHeadersVisible = false;
            this.matrix.BackgroundColor = System.Drawing.Color.White;
            this.matrix.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.matrix.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.group.Controls.Add(this.matrix);
            // divTitle
            this.divTitle.Name = "divTitle";
            this.divTitle.Location = new System.Drawing.Point(13, 328);
            this.divTitle.Size = new System.Drawing.Size(122, 22);
            this.divTitle.Text = "Делитель";
            this.divTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.group.Controls.Add(this.divTitle);
            // offTitle
            this.offTitle.Name = "offTitle";
            this.offTitle.Location = new System.Drawing.Point(150, 328);
            this.offTitle.Size = new System.Drawing.Size(124, 22);
            this.offTitle.Text = "Смещение";
            this.offTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.group.Controls.Add(this.offTitle);
            // divisor
            this.divisor.Name = "divisor";
            this.divisor.Location = new System.Drawing.Point(14, 352);
            this.divisor.Size = new System.Drawing.Size(122, 25);
            this.group.Controls.Add(this.divisor);
            // offset
            this.offset.Name = "offset";
            this.offset.Location = new System.Drawing.Point(151, 352);
            this.offset.Size = new System.Drawing.Size(123, 25);
            this.group.Controls.Add(this.offset);
            // btnImport
            this.btnImport.Name = "btnImport";
            this.btnImport.Location = new System.Drawing.Point(13, 390);
            this.btnImport.Size = new System.Drawing.Size(127, 33);
            this.btnImport.Text = "Загрузить фильтр";
            this.group.Controls.Add(this.btnImport);
            // btnExport
            this.btnExport.Name = "btnExport";
            this.btnExport.Location = new System.Drawing.Point(145, 390);
            this.btnExport.Size = new System.Drawing.Size(130, 33);
            this.btnExport.Text = "Сохранить фильтр";
            this.group.Controls.Add(this.btnExport);
            // btnApply
            this.btnApply.Name = "btnApply";
            this.btnApply.Location = new System.Drawing.Point(13, 434);
            this.btnApply.Size = new System.Drawing.Size(262, 39);
            this.btnApply.Text = "Применить фильтр";
            this.group.Controls.Add(this.btnApply);
            // status
            this.status.Name = "status";
            this.status.Location = new System.Drawing.Point(12, 548);
            this.status.Size = new System.Drawing.Size(1032, 26);
            this.status.Text = "Откройте изображение";
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.status.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.status.AutoEllipsis = true;
            this.Controls.Add(this.status);
            this.btnOpen.Click += new System.EventHandler(this.OpenClick);
            this.btnDemo.Click += new System.EventHandler(this.DemoClick);
            this.btnSave.Click += new System.EventHandler(this.SaveClick);
            this.btnOptions.Click += new System.EventHandler(this.OptionsClick);
            this.btnImport.Click += new System.EventHandler(this.ImportClick);
            this.btnExport.Click += new System.EventHandler(this.ExportClick);
            this.btnApply.Click += new System.EventHandler(this.ApplyClick);
            this.filters.SelectionChangeCommitted += new System.EventHandler(this.SelectFilter);
            this.sizes.SelectionChangeCommitted += new System.EventHandler(this.ChangeSize);
            this.matrix.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.FilterChanged);
            this.divisor.TextChanged += new System.EventHandler(this.FilterChanged);
            this.offset.TextChanged += new System.EventHandler(this.FilterChanged);
            // MainForm
            this.Shown += new System.EventHandler(this.FormShown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BeforeClosing);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(1058, 580);
            this.MinimumSize = new System.Drawing.Size(890, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "MainForm";
            this.Text = "Обработка изображения фильтрами";
            this.ResumeLayout(false);
        }
    }
}
