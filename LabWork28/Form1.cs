using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace LabWork28
{
    public partial class Form1 : Form
    {
        private TextBox txtSource;
        private TextBox txtDest;
        private TextBox txtContent;

        public Form1()
        {
            InitializeMinimalistUI();
        }

        private void InitializeMinimalistUI()
        {
            // Налаштування головного вікна
            this.Text = "Ray's File Manager";
            this.Size = new Size(620, 520);
            this.BackColor = Color.FromArgb(30, 30, 30); // Матовий графіт
            this.ForeColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Створення елементів керування
            Label lblSource = new Label() { Text = "Шлях 1 (Джерело/Файл):", Location = new Point(20, 20), AutoSize = true };
            txtSource = new TextBox() { Location = new Point(20, 45), Width = 560, BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            Label lblDest = new Label() { Text = "Шлях 2 (Призначення/Архів):", Location = new Point(20, 80), AutoSize = true };
            txtDest = new TextBox() { Location = new Point(20, 105), Width = 560, BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            Label lblContent = new Label() { Text = "Вміст текстового файлу:", Location = new Point(20, 140), AutoSize = true };
            txtContent = new TextBox() { Location = new Point(20, 165), Width = 560, Height = 100, Multiline = true, BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            // Кнопки для Директорій
            Button btnCreateDir = CreateButton("Створити папку", 20, 280, BtnCreateDir_Click);
            Button btnDeleteDir = CreateButton("Видалити папку", 160, 280, BtnDeleteDir_Click);
            Button btnMoveDir = CreateButton("Перемістити папку", 300, 280, BtnMoveDir_Click);
            Button btnCopyDir = CreateButton("Копіювати папку", 440, 280, BtnCopyDir_Click);

            // Кнопки для Файлів
            Button btnCreateFile = CreateButton("Створити файл", 20, 320, BtnCreateFile_Click);
            Button btnDeleteFile = CreateButton("Видалити файл", 160, 320, BtnDeleteFile_Click);
            Button btnMoveFile = CreateButton("Перемістити файл", 300, 320, BtnMoveFile_Click);
            Button btnCopyFile = CreateButton("Копіювати файл", 440, 320, BtnCopyFile_Click);

            // Кнопки для Тексту та Атрибутів
            Button btnWriteText = CreateButton("Записати текст", 20, 360, BtnWriteText_Click);
            Button btnReadText = CreateButton("Читати текст", 160, 360, BtnReadText_Click);
            Button btnSetHidden = CreateButton("Зробити прихованим", 300, 360, BtnSetHidden_Click);
            Button btnSetNormal = CreateButton("Зробити звичайним", 440, 360, BtnSetNormal_Click);

            // Кнопки для ZIP
            Button btnZip = CreateButton("Запакувати в ZIP", 20, 400, BtnZip_Click);
            Button btnUnzip = CreateButton("Розпакувати ZIP", 160, 400, BtnUnzip_Click);

            // Додавання на форму
            this.Controls.AddRange(new Control[] {
                lblSource, txtSource, lblDest, txtDest, lblContent, txtContent,
                btnCreateDir, btnDeleteDir, btnMoveDir, btnCopyDir,
                btnCreateFile, btnDeleteFile, btnMoveFile, btnCopyFile,
                btnWriteText, btnReadText, btnSetHidden, btnSetNormal,
                btnZip, btnUnzip
            });
        }

        private Button CreateButton(string text, int x, int y, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(135, 30);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.Gray;
            btn.BackColor = Color.FromArgb(50, 50, 55);
            btn.Cursor = Cursors.Hand;
            btn.Click += onClick;
            return btn;
        }

        // --- ЛОГІКА РОБОТИ З КАТАЛОГАМИ ---
        private void BtnCreateDir_Click(object sender, EventArgs e) { SafeExecute(() => Directory.CreateDirectory(txtSource.Text)); }
        private void BtnDeleteDir_Click(object sender, EventArgs e) { SafeExecute(() => Directory.Delete(txtSource.Text, true)); }
        private void BtnMoveDir_Click(object sender, EventArgs e) { SafeExecute(() => Directory.Move(txtSource.Text, txtDest.Text)); }
        private void BtnCopyDir_Click(object sender, EventArgs e)
        {
            SafeExecute(() => CopyDirectory(txtSource.Text, txtDest.Text));
        }

        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (var file in Directory.GetFiles(sourceDir))
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            foreach (var dir in Directory.GetDirectories(sourceDir))
                CopyDirectory(dir, Path.Combine(destDir, Path.GetFileName(dir)));
        }

        // --- ЛОГІКА РОБОТИ З ФАЙЛАМИ ---
        private void BtnCreateFile_Click(object sender, EventArgs e) { SafeExecute(() => File.Create(txtSource.Text).Close()); }
        private void BtnDeleteFile_Click(object sender, EventArgs e) { SafeExecute(() => File.Delete(txtSource.Text)); }
        private void BtnMoveFile_Click(object sender, EventArgs e) { SafeExecute(() => File.Move(txtSource.Text, txtDest.Text)); }
        private void BtnCopyFile_Click(object sender, EventArgs e) { SafeExecute(() => File.Copy(txtSource.Text, txtDest.Text, true)); }

        // --- ТЕКСТОВІ ФАЙЛИ ---
        private void BtnWriteText_Click(object sender, EventArgs e) { SafeExecute(() => File.WriteAllText(txtSource.Text, txtContent.Text)); }
        private void BtnReadText_Click(object sender, EventArgs e) { SafeExecute(() => txtContent.Text = File.ReadAllText(txtSource.Text)); }

        // --- АТРИБУТИ ---
        private void BtnSetHidden_Click(object sender, EventArgs e)
        {
            SafeExecute(() => {
                if (File.Exists(txtSource.Text)) File.SetAttributes(txtSource.Text, FileAttributes.Hidden);
                else if (Directory.Exists(txtSource.Text)) { var di = new DirectoryInfo(txtSource.Text); di.Attributes |= FileAttributes.Hidden; }
            });
        }
        private void BtnSetNormal_Click(object sender, EventArgs e)
        {
            SafeExecute(() => {
                if (File.Exists(txtSource.Text)) File.SetAttributes(txtSource.Text, FileAttributes.Normal);
                else if (Directory.Exists(txtSource.Text)) { var di = new DirectoryInfo(txtSource.Text); di.Attributes &= ~FileAttributes.Hidden; }
            });
        }

        // --- ZIP АРХІВАЦІЯ ---
        private void BtnZip_Click(object sender, EventArgs e) { SafeExecute(() => ZipFile.CreateFromDirectory(txtSource.Text, txtDest.Text)); }
        private void BtnUnzip_Click(object sender, EventArgs e) { SafeExecute(() => ZipFile.ExtractToDirectory(txtSource.Text, txtDest.Text)); }

        // Обгортка для перехоплення помилок (наприклад, якщо файл не знайдено)
        private void SafeExecute(Action action)
        {
            try
            {
                action();
                MessageBox.Show("Операція виконана успішно!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}