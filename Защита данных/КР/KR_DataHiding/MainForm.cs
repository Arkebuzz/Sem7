using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace KR_DataHiding {
    public partial class MainForm : Form {
        private WavFile container;

        public MainForm() {
            InitializeComponent();
            container = null;
        }

        private void InputContainer_TextChanged(object sender, EventArgs e) {
            container = null;
            label4.Text = "Доступный объем: -";

            string path = InputContainer.Text.Trim();
            if (!File.Exists(path)) {
                return;
            }

            try {
                container = WavFile.Load(path);
                label4.Text = "Доступный объем: " + container.CapacityBytes + " байт";
            } catch (Exception) {
                // Ошибку покажем при вставке или извлечении.
            }
        }

        private void MenuClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void MenuAbout_Click(object sender, EventArgs e) {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private void BtnBrowseContainer_Click(object sender, EventArgs e) {
            using (OpenFileDialog dialog = new OpenFileDialog()) {
                dialog.Title = "Выбор файла-контейнера";
                dialog.Filter = "Звуковые файлы WAV (*.wav)|*.wav|Все файлы (*.*)|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK) {
                    InputContainer.Text = dialog.FileName;
                }
            }
        }

        private void BtnBrowseUserFile_Click(object sender, EventArgs e) {
            using (OpenFileDialog dialog = new OpenFileDialog()) {
                dialog.Title = "Выбор файла для встраивания";
                dialog.Filter = "Все файлы (*.*)|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK) {
                    InputUserFile.Text = dialog.FileName;
                }
            }
        }

        private void BtnInsert_Click(object sender, EventArgs e) {
            try {
                string containerPath = InputContainer.Text.Trim();
                if (container == null) {
                    ShowError("Не удалось загрузить файл-контейнер. Выберите корректный WAV-файл.");
                    return;
                }

                string password = InputPassword.Text;
                if (password.Length > 0 && password != InputPassRepeat.Text) {
                    ShowError("Введённые парольные фразы не совпадают.");
                    return;
                }

                byte[] content;
                string fileName = null;

                if (tabControl1.SelectedTab == tabFile) {
                    string filePath = InputUserFile.Text.Trim();
                    if (!File.Exists(filePath)) {
                        ShowError("Выберите существующий файл для встраивания.");
                        return;
                    }
                    content = File.ReadAllBytes(filePath);
                    fileName = Path.GetFileName(filePath);
                } else {
                    if (InputMessage.Text.Length == 0) {
                        ShowError("Введите сообщение для встраивания.");
                        return;
                    }
                    content = Encoding.UTF8.GetBytes(InputMessage.Text);
                }

                byte[] hidden = PayloadCodec.Build(content, fileName, password);
                container.Insert(hidden);

                using (SaveFileDialog dialog = new SaveFileDialog()) {
                    dialog.Title = "Сохранение файла-контейнера";
                    dialog.Filter = "Звуковые файлы WAV (*.wav)|*.wav";
                    dialog.FileName = Path.GetFileNameWithoutExtension(containerPath) + "_stego.wav";
                    dialog.InitialDirectory = Path.GetDirectoryName(Path.GetFullPath(containerPath));

                    if (dialog.ShowDialog(this) != DialogResult.OK) {
                        InputContainer_TextChanged(null, null);
                        return;
                    }

                    container.Save(dialog.FileName);

                    InputContainer.Text = dialog.FileName;
                    MessageBox.Show(
                        this, "Информация успешно встроена.\nФайл сохранён: " + dialog.FileName,
                        "Встраивание", MessageBoxButtons.OK, MessageBoxIcon.Information
                    );
                }
            } catch (Exception ex) {
                ShowError(ex.Message);
            }
        }

        private void BtnExtract_Click(object sender, EventArgs e) {
            try {
                if (container == null) {
                    ShowError("Не удалось загрузить файл-контейнер. Выберите корректный WAV-файл.");
                    return;
                }

                ExtractedPayload result = PayloadCodec.Extract(container, InputPassword.Text);

                if (result.FileName == null) {
                    MessageBox.Show(
                        this, Encoding.UTF8.GetString(result.Content),
                        "Извлечённое сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information
                    );
                    return;
                }

                using (SaveFileDialog dialog = new SaveFileDialog()) {
                    dialog.Title = "Сохранение извлечённого файла";
                    dialog.Filter = "Все файлы (*.*)|*.*";

                    string fileName = Path.GetFileName(result.FileName);
                    dialog.FileName = string.IsNullOrEmpty(fileName) ? "extracted_file" : fileName;

                    if (dialog.ShowDialog(this) == DialogResult.OK) {
                        File.WriteAllBytes(dialog.FileName, result.Content);
                        MessageBox.Show(
                            this, "Файл успешно извлечён и сохранён.",
                            "Извлечение", MessageBoxButtons.OK, MessageBoxIcon.Information
                        );
                    }
                }
            } catch (Exception ex) {
                ShowError(ex.Message);
            }
        }

        private void ShowError(string message) {
            MessageBox.Show(this, message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
