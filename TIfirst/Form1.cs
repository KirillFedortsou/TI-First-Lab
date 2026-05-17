using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TIfirst
{
    public partial class Form1 : Form
    {
        private bool isFileLoaded = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxAlgorithm.SelectedIndex = 0;
            comboBoxMode.SelectedIndex = 0;
            UpdateKeyTextBoxState();
        }

        private void comboBoxAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateKeyTextBoxState();
            txtKey.Clear();
        }

        private void UpdateKeyTextBoxState()
        {
            if (comboBoxAlgorithm.SelectedItem != null)
            {
                string algorithm = comboBoxAlgorithm.SelectedItem.ToString();

                if (algorithm == "Шифр Плейфейра (английский)")
                {
                    txtKey.MaxLength = 25;
                }
                else
                {
                    txtKey.MaxLength = 0;
                }
            }
        }

        private void txtKey_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxAlgorithm.SelectedItem == null)
                return;

            string algorithm = comboBoxAlgorithm.SelectedItem.ToString();
            char keyChar = e.KeyChar;

            if (char.IsControl(keyChar))
                return;

            if (algorithm == "Шифр Плейфейра (английский)")
            {
                if (!((keyChar >= 'A' && keyChar <= 'Z') || (keyChar >= 'a' && keyChar <= 'z')))
                {
                    e.Handled = true;
                    MessageBox.Show("Для шифра Плейфейра используйте только английские буквы (A-Z, a-z)!",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (algorithm == "Алгоритм Виженера (русский)")
            {
                if (!((keyChar >= 'А' && keyChar <= 'Я') || keyChar == 'Ё' || keyChar == 'ё' ||
                      (keyChar >= 'а' && keyChar <= 'я')))
                {
                    e.Handled = true;
                    MessageBox.Show("Для алгоритма Виженера используйте только русские буквы (А-Я, а-я, Ё, ё)!",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private bool ValidateKey(string key, string algorithm)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Ключ не может быть пустым!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (algorithm == "Шифр Плейфейра (английский)")
            {
                if (!key.All(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
                {
                    MessageBox.Show("Ключ должен содержать только английские буквы (A-Z, a-z)!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                string upperKey = key.ToUpper().Replace("J", "I");
                int uniqueChars = upperKey.Distinct().Count(c => c >= 'A' && c <= 'Z');
                if (uniqueChars == 0)
                {
                    MessageBox.Show("Ключ должен содержать хотя бы одну букву английского алфавита!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            else if (algorithm == "Алгоритм Виженера (русский)")
            {
                if (!key.All(c => (c >= 'А' && c <= 'Я') || c == 'Ё' || c == 'ё' ||
                                  (c >= 'а' && c <= 'я')))
                {
                    MessageBox.Show("Ключ должен содержать только русские буквы (А-Я, а-я, Ё, ё)!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private bool ValidateInputText(string text, string algorithm)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введите текст для обработки!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (algorithm == "Шифр Плейфейра (английский)")
            {
                if (!text.All(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' ' || char.IsPunctuation(c) || char.IsDigit(c)))
                {
                    bool hasEnglishLetters = text.Any(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'));
                    if (!hasEnglishLetters)
                    {
                        MessageBox.Show("Для шифра Плейфейра текст должен содержать хотя бы одну английскую букву (A-Z, a-z)!",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            else if (algorithm == "Алгоритм Виженера (русский)")
            {
                bool hasRussianLetters = text.Any(c => (c >= 'А' && c <= 'Я') || c == 'Ё' || c == 'ё' ||
                                                        (c >= 'а' && c <= 'я'));
                if (!hasRussianLetters)
                {
                    MessageBox.Show("Для алгоритма Виженера текст должен содержать хотя бы одну русскую букву (А-Я, а-я, Ё, ё)!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private void btnEncryptDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = txtInput.Text;
                string key = txtKey.Text;
                string algorithm = comboBoxAlgorithm.SelectedItem.ToString();
                string mode = comboBoxMode.SelectedItem.ToString();

                if (!ValidateKey(key, algorithm))
                    return;

                if (!ValidateInputText(inputText, algorithm))
                    return;

                string result = "";

                if (algorithm == "Шифр Плейфейра (английский)")
                {
                    if (mode == "Шифрование")
                        result = PlayfairCipher.Encrypt(inputText, key);
                    else
                        result = PlayfairCipher.Decrypt(inputText, key);
                }
                else if (algorithm == "Алгоритм Виженера (русский)")
                {
                    if (mode == "Шифрование")
                        result = VigenereCipher.Encrypt(inputText, key);
                    else
                        result = VigenereCipher.Decrypt(inputText, key);
                }

                txtOutput.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.FilterIndex = 1;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string content = File.ReadAllText(openFileDialog.FileName, Encoding.UTF8);
                        txtInput.Text = content;
                        lblFileInfo.Text = $"Загружен файл: {openFileDialog.FileName}";
                        isFileLoaded = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text))
            {
                MessageBox.Show("Нет данных для сохранения!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                saveFileDialog.FilterIndex = 1;
                saveFileDialog.DefaultExt = "txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(saveFileDialog.FileName, txtOutput.Text, Encoding.UTF8);
                        MessageBox.Show($"Файл успешно сохранен: {saveFileDialog.FileName}", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();
            txtKey.Clear();
            lblFileInfo.Text = "Файл не загружен";
            isFileLoaded = false;
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            string temp = txtInput.Text;
            txtInput.Text = txtOutput.Text;
            txtOutput.Text = temp;
        }
    }
}