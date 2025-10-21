using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace ImageProcessingViolettaLab2
{
    public partial class Form1 : Form
    {
        // зберігаємо оригінальне та напівтонове зображення
        private Bitmap _originalBitmap;
        private Bitmap _grayscaleBitmap;
        private string _sourcePath;

        // ваги для перетворення
        private int _redWeight = 77;
        private int _greenWeight = 150;
        private int _blueWeight = 29;

        public Form1()
        {
            InitializeComponent();
            InitializeWeightLabels();
        }

        // ініціалізація початкових значень labels для ваг
        private void InitializeWeightLabels()
        {
            lblRedValue.Text = _redWeight.ToString();
            lblGreenValue.Text = _greenWeight.ToString();
            lblBlueValue.Text = _blueWeight.ToString();
        }

        // відкриття зображення
        private void BtnOpenClicked(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Виберіть зображення";
                dialog.Filter = "Зображення|*.bmp;*.jpg;*.jpeg;*.png";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                _sourcePath = dialog.FileName;

                // очищуємо попередні зображення
                _originalBitmap?.Dispose();
                _grayscaleBitmap?.Dispose();

                // завантажуємо нове зображення
                _originalBitmap = new Bitmap(_sourcePath);
                pbOriginal.Image = _originalBitmap;

                //очищуємо попередній результат
                pbGrayscale.Image = null;

                // активуємо кнопку "Перетворити"
                btnConvert.Enabled = true;
                btnSave.Enabled = false;

                MessageBox.Show("Зображення завантажено.", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Перетворення до напівтонового зображення
        private void BtnConvertClicked(object sender, EventArgs e)
        {
            if (_originalBitmap == null)
            {
                MessageBox.Show("Спочатку відкрийте зображення!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // отримуємо поточні ваги з TrackBar
            _redWeight = trackBarRed.Value;
            _greenWeight = trackBarGreen.Value;
            _blueWeight = trackBarBlue.Value;

            // перевірка ваги
            if (_redWeight == 0 && _greenWeight == 0 && _blueWeight == 0)
            {
                MessageBox.Show("Хоча б одна вага повинна бути більше 0", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // виконуємо перетворення
            _grayscaleBitmap?.Dispose();
            _grayscaleBitmap = ConvertToGrayscale(_originalBitmap, _redWeight, _greenWeight, _blueWeight);

            //відображаємо результат
            pbGrayscale.Image = _grayscaleBitmap;

            // активуємо кнопку збереження
            btnSave.Enabled = true;

            MessageBox.Show("Перетворення виконано успішно", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Формула перетворення
        // gray = (KR·R + KG·G + KB·B) / (KR + KG + KB)
    
        private Bitmap ConvertToGrayscale(Bitmap source, int kr, int kg, int kb)
        {
            int width = source.Width;
            int height = source.Height;
            Bitmap result = new Bitmap(width, height);

            // сума ваг для формули
            int weightSum = kr + kg + kb;

            // проходимо по кожному пікселю
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color pixelColor = source.GetPixel(x, y);

                    int r = pixelColor.R;
                    int g = pixelColor.G;
                    int b = pixelColor.B;
                    int a = pixelColor.A; // зберігаємо прозорість

                    // обчислюємо значення gray за формулою
                    int gray = (kr * r + kg * g + kb * b) / weightSum;

                    // перевіряємо перевищення максимального значення
                    if (gray > 255)
                        gray = 255;

                    // створюємо новий колір (однакові значення R, G, B = сірий)
                    Color grayColor = Color.FromArgb(a, gray, gray, gray);
                    result.SetPixel(x, y, grayColor);
                }
            }

            return result;
        }

        // Встановлення стандартних ваг
        private void BtnStandardWeightsClicked(object sender, EventArgs e)
        {
            // встановлюємо стандартні значення
            trackBarRed.Value = 77;
            trackBarGreen.Value = 150;
            trackBarBlue.Value = 29;

            // оновлюємо labels
            lblRedValue.Text = "77";
            lblGreenValue.Text = "150";
            lblBlueValue.Text = "29";

            MessageBox.Show("Встановлено стандартні ваги:\nKR = 77\nKG = 150\nKB = 29",
                "Стандартні ваги", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Збереження напівтонового зображення
        private void BtnSaveClicked(object sender, EventArgs e)
        {
            if (_grayscaleBitmap == null)
            {
                MessageBox.Show("Спочатку виконайте перетворення", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Зберегти напівтонове зображення";
                dialog.Filter = "BMP зображення|*.bmp|JPEG зображення|*.jpg";
                dialog.FileName = Path.GetFileNameWithoutExtension(_sourcePath) + "_grayscale";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // визначаємо формат за розширенням
                    ImageFormat format = dialog.FilterIndex == 1
                        ? ImageFormat.Bmp
                        : ImageFormat.Jpeg;

                    _grayscaleBitmap.Save(dialog.FileName, format);

                    MessageBox.Show($"Зображення збережено:\n{dialog.FileName}",
                        "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка збереження: {ex.Message}",
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // TrackBar 
        private void TrackBarRed_Scroll(object sender, EventArgs e)
        {
            lblRedValue.Text = trackBarRed.Value.ToString();
        }

        private void TrackBarGreen_Scroll(object sender, EventArgs e)
        {
            lblGreenValue.Text = trackBarGreen.Value.ToString();
        }

        private void TrackBarBlue_Scroll(object sender, EventArgs e)
        {
            lblBlueValue.Text = trackBarBlue.Value.ToString();
        }

        // Очищення ресурсів 
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            _originalBitmap?.Dispose();
            _grayscaleBitmap?.Dispose();
        }
    }
}