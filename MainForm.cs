using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Pr4
{
    public partial class MainForm : Form
    {
        private TextBox txtInputFile;
        private TextBox txtOutputFile;
        private TextBox txtKey;
        private TextBox txtIV;
        private ComboBox cmbMode;
        private Button btnBrowseInput;
        private Button btnBrowseOutput;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private RichTextBox txtStatus;
        private Label lblTitle;
        private Label lblInputFile;
        private Label lblOutputFile;
        private Label lblKey;
        private Label lblIV;
        private Label lblMode;
        private Button btnGenerateKey;
        private Button btnGenerateIV;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Налаштування форми
            this.Text = "Система шифрування DES";
            this.Size = new System.Drawing.Size(700, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "Криптографічна система шифрування DES";
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 10);
            lblTitle.Size = new System.Drawing.Size(650, 30);
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // Вхідний файл
            lblInputFile = new Label();
            lblInputFile.Text = "Вхідний файл:";
            lblInputFile.Location = new System.Drawing.Point(20, 60);
            lblInputFile.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblInputFile);

            txtInputFile = new TextBox();
            txtInputFile.Location = new System.Drawing.Point(20, 85);
            txtInputFile.Size = new System.Drawing.Size(500, 20);
            this.Controls.Add(txtInputFile);

            btnBrowseInput = new Button();
            btnBrowseInput.Text = "Обрати...";
            btnBrowseInput.Location = new System.Drawing.Point(530, 83);
            btnBrowseInput.Size = new System.Drawing.Size(100, 25);
            btnBrowseInput.Click += BtnBrowseInput_Click;
            this.Controls.Add(btnBrowseInput);

            // Вихідний файл
            lblOutputFile = new Label();
            lblOutputFile.Text = "Вихідний файл:";
            lblOutputFile.Location = new System.Drawing.Point(20, 120);
            lblOutputFile.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblOutputFile);

            txtOutputFile = new TextBox();
            txtOutputFile.Location = new System.Drawing.Point(20, 145);
            txtOutputFile.Size = new System.Drawing.Size(500, 20);
            this.Controls.Add(txtOutputFile);

            btnBrowseOutput = new Button();
            btnBrowseOutput.Text = "Обрати...";
            btnBrowseOutput.Location = new System.Drawing.Point(530, 143);
            btnBrowseOutput.Size = new System.Drawing.Size(100, 25);
            btnBrowseOutput.Click += BtnBrowseOutput_Click;
            this.Controls.Add(btnBrowseOutput);

            // Ключ
            lblKey = new Label();
            lblKey.Text = "Ключ (8 символів):";
            lblKey.Location = new System.Drawing.Point(20, 180);
            lblKey.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblKey);

            txtKey = new TextBox();
            txtKey.Location = new System.Drawing.Point(20, 205);
            txtKey.Size = new System.Drawing.Size(500, 20);
            txtKey.Text = "ABCDEFGH";
            txtKey.MaxLength = 8;
            this.Controls.Add(txtKey);

            btnGenerateKey = new Button();
            btnGenerateKey.Text = "Згенерувати";
            btnGenerateKey.Location = new System.Drawing.Point(530, 203);
            btnGenerateKey.Size = new System.Drawing.Size(100, 25);
            btnGenerateKey.Click += BtnGenerateKey_Click;
            this.Controls.Add(btnGenerateKey);

            // Вектор ініціалізації
            lblIV = new Label();
            lblIV.Text = "Вектор ініціалізації (8 символів):";
            lblIV.Location = new System.Drawing.Point(20, 240);
            lblIV.Size = new System.Drawing.Size(200, 20);
            this.Controls.Add(lblIV);

            txtIV = new TextBox();
            txtIV.Location = new System.Drawing.Point(20, 265);
            txtIV.Size = new System.Drawing.Size(500, 20);
            txtIV.Text = "ABCDEFGH";
            txtIV.MaxLength = 8;
            this.Controls.Add(txtIV);

            btnGenerateIV = new Button();
            btnGenerateIV.Text = "Згенерувати";
            btnGenerateIV.Location = new System.Drawing.Point(530, 263);
            btnGenerateIV.Size = new System.Drawing.Size(100, 25);
            btnGenerateIV.Click += BtnGenerateIV_Click;
            this.Controls.Add(btnGenerateIV);

            // Режим шифрування
            lblMode = new Label();
            lblMode.Text = "Режим шифрування:";
            lblMode.Location = new System.Drawing.Point(20, 300);
            lblMode.Size = new System.Drawing.Size(150, 20);
            this.Controls.Add(lblMode);

            cmbMode = new ComboBox();
            cmbMode.Location = new System.Drawing.Point(20, 325);
            cmbMode.Size = new System.Drawing.Size(300, 25);
            cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMode.Items.AddRange(new object[] {
                "CBC (Cipher Block Chaining)",
                "ECB (Electronic Codebook)",
                "CFB (Cipher Feedback)",
                "OFB (Output Feedback)",
                "CTS (Cipher Text Stealing)"
            });
            cmbMode.SelectedIndex = 0;
            this.Controls.Add(cmbMode);

            // Кнопки шифрування/розшифрування
            btnEncrypt = new Button();
            btnEncrypt.Text = "Зашифрувати";
            btnEncrypt.Location = new System.Drawing.Point(20, 370);
            btnEncrypt.Size = new System.Drawing.Size(150, 40);
            btnEncrypt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            btnEncrypt.BackColor = System.Drawing.Color.LightGreen;
            btnEncrypt.Click += BtnEncrypt_Click;
            this.Controls.Add(btnEncrypt);

            btnDecrypt = new Button();
            btnDecrypt.Text = "Розшифрувати";
            btnDecrypt.Location = new System.Drawing.Point(190, 370);
            btnDecrypt.Size = new System.Drawing.Size(150, 40);
            btnDecrypt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            btnDecrypt.BackColor = System.Drawing.Color.LightBlue;
            btnDecrypt.Click += BtnDecrypt_Click;
            this.Controls.Add(btnDecrypt);

            // Область статусу
            txtStatus = new RichTextBox();
            txtStatus.Location = new System.Drawing.Point(20, 430);
            txtStatus.Size = new System.Drawing.Size(640, 120);
            txtStatus.ReadOnly = true;
            txtStatus.BackColor = System.Drawing.Color.White;
            txtStatus.Font = new System.Drawing.Font("Consolas", 9F);
            this.Controls.Add(txtStatus);

            this.ResumeLayout(false);
        }

        private void BtnBrowseInput_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Всі файли (*.*)|*.*";
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtInputFile.Text = openFileDialog.FileName;
                }
            }
        }

        private void BtnBrowseOutput_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Всі файли (*.*)|*.*";
                saveFileDialog.RestoreDirectory = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtOutputFile.Text = saveFileDialog.FileName;
                }
            }
        }

        private void BtnGenerateKey_Click(object sender, EventArgs e)
        {
            txtKey.Text = GenerateRandomString(8);
            AddStatus("Згенеровано новий ключ");
        }

        private void BtnGenerateIV_Click(object sender, EventArgs e)
        {
            txtIV.Text = GenerateRandomString(8);
            AddStatus("Згенеровано новий вектор ініціалізації");
        }

        private string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            Random random = new Random();
            char[] result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = chars[random.Next(chars.Length)];
            }
            return new string(result);
        }

        private CipherMode GetSelectedMode()
        {
            switch (cmbMode.SelectedIndex)
            {
                case 0: return CipherMode.CBC;
                case 1: return CipherMode.ECB;
                case 2: return CipherMode.CFB;
                case 3: return CipherMode.OFB;
                case 4: return CipherMode.CTS;
                default: return CipherMode.CBC;
            }
        }

        private void BtnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                // Перевірка введених даних
                if (string.IsNullOrWhiteSpace(txtInputFile.Text))
                {
                    MessageBox.Show("Будь ласка, оберіть вхідний файл!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!File.Exists(txtInputFile.Text))
                {
                    MessageBox.Show("Вхідний файл не існує!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtOutputFile.Text))
                {
                    MessageBox.Show("Будь ласка, вкажіть вихідний файл!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtKey.Text.Length != 8)
                {
                    MessageBox.Show("Ключ повинен містити рівно 8 символів!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtIV.Text.Length != 8)
                {
                    MessageBox.Show("Вектор ініціалізації повинен містити рівно 8 символів!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CipherMode mode = GetSelectedMode();
                AddStatus($"Початок шифрування...\nРежим: {cmbMode.SelectedItem}\nКлюч: {txtKey.Text}\nIV: {txtIV.Text}");

                string result = DESCryptography.EncryptFile(
                    txtInputFile.Text,
                    txtOutputFile.Text,
                    txtKey.Text,
                    txtIV.Text,
                    mode
                );

                AddStatus(result);
                MessageBox.Show(result, "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string errorMsg = $"Помилка: {ex.Message}";
                AddStatus(errorMsg);
                MessageBox.Show(errorMsg, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                // Перевірка введених даних
                if (string.IsNullOrWhiteSpace(txtInputFile.Text))
                {
                    MessageBox.Show("Будь ласка, оберіть зашифрований файл!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!File.Exists(txtInputFile.Text))
                {
                    MessageBox.Show("Вхідний файл не існує!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtOutputFile.Text))
                {
                    MessageBox.Show("Будь ласка, вкажіть вихідний файл!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtKey.Text.Length != 8)
                {
                    MessageBox.Show("Ключ повинен містити рівно 8 символів!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtIV.Text.Length != 8)
                {
                    MessageBox.Show("Вектор ініціалізації повинен містити рівно 8 символів!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CipherMode mode = GetSelectedMode();
                AddStatus($"Початок розшифрування...\nРежим: {cmbMode.SelectedItem}\nКлюч: {txtKey.Text}\nIV: {txtIV.Text}");

                string result = DESCryptography.DecryptFile(
                    txtInputFile.Text,
                    txtOutputFile.Text,
                    txtKey.Text,
                    txtIV.Text,
                    mode
                );

                AddStatus(result);
                MessageBox.Show(result, "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string errorMsg = $"Помилка: {ex.Message}";
                AddStatus(errorMsg);
                MessageBox.Show(errorMsg, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddStatus(string message)
        {
            txtStatus.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            txtStatus.ScrollToCaret();
        }
    }
}

