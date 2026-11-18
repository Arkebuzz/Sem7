using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace KR_DataHiding {
    public partial class MainForm : Form {
        private WavFile container;
        private string err_load;

        public MainForm() {
            InitializeComponent();
            container = null;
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
                dialog.Filter = "Звуковые файлы WAV (*.wav)|*.wav";
                if (dialog.ShowDialog() == DialogResult.OK) {
                    InputContainer.Text = dialog.FileName;
                }
            }
        }

        private void BtnBrowseUserFile_Click(object sender, EventArgs e) {
            using (OpenFileDialog dialog = new OpenFileDialog()) {
                dialog.Title = "Выбор файла для встраивания";
                dialog.Filter = "Все файлы (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK) {
                    InputUserFile.Text = dialog.FileName;
                }
            }
        }

        private void InputContainer_TextChanged(object sender, EventArgs e) {
            container = null;
            LblAvailableSize.Text = "Доступный объем: -";

            string path = InputContainer.Text.Trim();
            if (!File.Exists(path)) {
                return;
            }

            try {
                container = WavFile.Load(path);
                LblAvailableSize.Text = "Доступный объем: " + container.CapacityBytes + " байт";
            }
            catch (Exception ex) {
                err_load = ex.Message;
            }
        }

        private void BtnInsert_Click(object sender, EventArgs e) {
            try {
                string containerPath = InputContainer.Text.Trim();
                if (container == null) {
                    ShowError(err_load);
                    return;
                }

                string password = InputPassword.Text;
                if (password != InputPassRepeat.Text) {
                    InputPassword.Text = "";
                    InputPassRepeat.Text = "";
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
                InputPassword.Text = "";
                InputPassRepeat.Text = "";

                using (SaveFileDialog dialog = new SaveFileDialog()) {
                    dialog.Title = "Сохранение файла-контейнера";
                    dialog.Filter = "Звуковые файлы WAV (*.wav)|*.wav";
                    dialog.FileName = Path.GetFileNameWithoutExtension(containerPath) + "_stego.wav";
                    dialog.InitialDirectory = Path.GetDirectoryName(Path.GetFullPath(containerPath));

                    if (dialog.ShowDialog() != DialogResult.OK) {
                        InputContainer_TextChanged(null, null);
                        return;
                    }

                    container.Save(dialog.FileName);

                    InputContainer.Text = dialog.FileName;
                    MessageBox.Show(
                        "Информация успешно встроена.\nФайл сохранён: " + dialog.FileName,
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
                    ShowError(err_load);
                    return;
                }

                ExtractedPayload result = PayloadCodec.Extract(container, InputPassword.Text);
                InputPassword.Text = "";
                InputPassRepeat.Text = "";

                if (result.FileName == null) {
                    MessageBox.Show(
                        Encoding.UTF8.GetString(result.Content),
                        "Извлечённое сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information
                    );
                    return;
                }

                using (SaveFileDialog dialog = new SaveFileDialog()) {
                    dialog.Title = "Сохранение извлечённого файла";
                    dialog.Filter = "Все файлы (*.*)|*.*";

                    string fileName = Path.GetFileName(result.FileName);
                    dialog.FileName = string.IsNullOrEmpty(fileName) ? "extracted_file" : fileName;

                    if (dialog.ShowDialog() == DialogResult.OK) {
                        File.WriteAllBytes(dialog.FileName, result.Content);
                        MessageBox.Show(
                            "Файл успешно извлечён и сохранён.",
                            "Извлечение", MessageBoxButtons.OK, MessageBoxIcon.Information
                        );
                    }
                }
            } catch (Exception ex) {
                ShowError(ex.Message);
            }
        }

        private void ShowError(string message) {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void InfoToolStripMenuItem1_Click(object sender, EventArgs e) {
            MessageBox.Show(
                "Для ВСТРАИВАНИЯ информации:\n" + 
                "   1. Выберите файл-контейнер, куда будет встроено сообщение.\n" +
                "   2. Опционально, введите дважды пароль шифрования.\n" + 
                "       При отсутствии пароля информация будет встроена в открытом виде!\n" +
                "   3.1 Для встраивания файла переключитесь на вкладку 'Файл' и \n" +
                "         выберите файл.\n" +
                "   3.2 Для встраивания текста переключитесь на вкладку 'Сообщение' и \n" + 
                "         введите текст.\n" +
                "   4. Нажмите кнопку 'Встроить'.\n" +
                "   5. Сохраните созданный файл.\n\n" +  
                "Для ИЗВЛЕЧЕНИЯ информации:\n" +
                "   1. Выберите файл-контейнер.\n" +
                "   2. Введите пароль (подтверждение не требуется).\n" +
                "   3. Нажмите 'Извлечь', тип информации определяется автоматически.\n" +
                "   4. Сохраните созданный файл.", 
                "Информация", 
                MessageBoxButtons.OK
            );
        }
    }
}
