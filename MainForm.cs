namespace BmpLoaderNProcessor
{
    public partial class MainForm : Form
    {
        private Bitmap currentBitmap;

        public MainForm()
        {
            InitializeUi();
            InitializeComponent();
        }

        private void InitializeUi()
        {
            Width = 1000;
            Height = 700;

            Text = "BMP Editor";

            var menu = CreateMenu();

            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private MenuStrip CreateMenu()
        {
            var menu = new MenuStrip();

            var file = new ToolStripMenuItem("Файл");
            var processing = new ToolStripMenuItem("Обработка");

            file.DropDownItems.Add("Открыть", null, OpenFile);
            file.DropDownItems.Add("Создать тестовый", null, CreateTest);
            file.DropDownItems.Add("Сохранить", null, SaveFile);

            processing.DropDownItems.Add("Оттенки серого", null,
                (_, _) => Apply(ImageProcessor.ToGray)
            );

            processing.DropDownItems.Add("Яркость +", null,
                (_, _) => Apply(x => ImageProcessor.Brightness(x, 40))
            );

            processing.DropDownItems.Add("Яркость -", null,
                (_, _) => Apply(x => ImageProcessor.Brightness(x, -40))
            );

            processing.DropDownItems.Add("Негатив", null,
                (_, _) => Apply(x => ImageProcessor.Negative(x))
            );

            processing.DropDownItems.Add("Бинаризация", null,
                (_, _) => Apply(x => ImageProcessor.Threshold(x, 120))
            );

            processing.DropDownItems.Add("Контраст +", null,
                (_, _) => Apply(x => ImageProcessor.StretchContrast(x, 50, 200))
            );

            processing.DropDownItems.Add("Контраст -", null,
                (_, _) => Apply(x => ImageProcessor.ShrinkContrast(x, 50, 200))
            );

            processing.DropDownItems.Add("Гамма", null,
                (_, _) => Apply(x => ImageProcessor.Gamma(x, 0.5))
            );

            processing.DropDownItems.Add("Гистограмма", null,
                ShowHistogram
            );

            menu.Items.Add(file);
            menu.Items.Add(processing);

            return menu;
        }

        private void Apply(Func<Bitmap, Bitmap> operation)
        {
            if (currentBitmap == null) return;

            currentBitmap = operation(currentBitmap);

            pictureBox.Image = currentBitmap;
        }

        private void OpenFile(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog();

            dialog.Filter = "BMP|*.bmp";

            if (dialog.ShowDialog() != DialogResult.OK) return;

            currentBitmap = BmpLoader.Load(dialog.FileName);

            pictureBox.Image = currentBitmap;
        }

        private void CreateTest(object sender, EventArgs e)
        {
            currentBitmap = TestImageGenerator.Create();

            pictureBox.Image = currentBitmap;
        }

        private void SaveFile(object sender, EventArgs e)
        {
            if (currentBitmap == null) return;

            using var dialog = new SaveFileDialog();

            dialog.Filter = "BMP|*.bmp";

            if (dialog.ShowDialog() != DialogResult.OK) return;

            currentBitmap.Save(
                dialog.FileName,
                System.Drawing.Imaging.ImageFormat.Bmp
            );
        }

        private void ShowHistogram(object sender, EventArgs e)
        {
            if (currentBitmap == null) return;

            int[] histogram = ImageProcessor.BuildHistogram(currentBitmap);

            var form = new HistogramForm(histogram);

            form.Show();
        }

        private void PictureBox_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void PictureBox_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files.Length == 0) return;

            string filePath = files[0];

            if (!filePath.EndsWith(".bmp",StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Поддерживаются только BMP файлы");

                return;
            }

            try
            {
                currentBitmap = BmpLoader.Load(filePath);

                pictureBox.Image =currentBitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
