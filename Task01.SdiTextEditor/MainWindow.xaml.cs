using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace Task01.SdiTextEditor;

public partial class MainWindow : Window
{
    private string? _currentFilePath;

    /// <summary>
    /// Инициализирует окно текстового редактора и устанавливает заголовок.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        UpdateTitle();
    }

    /// <summary>
    /// Открывает диалог выбора файла и загружает его содержимое в редактор.
    /// </summary>
    private void LoadButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Открыть текстовый файл",
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            DefaultExt = ".txt"
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            EditorTextBox.Text = File.ReadAllText(dialog.FileName, Encoding.UTF8);
            _currentFilePath = dialog.FileName;
            UpdateTitle();
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                $"Не удалось открыть файл:\n{ex.Message}",
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Сохраняет текст в текущий файл или открывает диалог, если файл ещё не выбран.
    /// </summary>
    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentFilePath == null)
        {
            SaveAsButton_Click(sender, e);
            return;
        }

        SaveToFile(_currentFilePath);
    }

    /// <summary>
    /// Открывает диалог сохранения и записывает текст редактора в новый файл.
    /// </summary>
    private void SaveAsButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Сохранить текст в файл",
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            DefaultExt = ".txt",
            FileName = _currentFilePath != null ? Path.GetFileName(_currentFilePath) : "document.txt"
        };

        if (!string.IsNullOrEmpty(_currentFilePath))
            dialog.InitialDirectory = Path.GetDirectoryName(_currentFilePath);

        if (dialog.ShowDialog() != true)
            return;

        SaveToFile(dialog.FileName);
    }

    /// <summary>
    /// Записывает текст редактора в указанный файл.
    /// </summary>
    private void SaveToFile(string filePath)
    {
        try
        {
            File.WriteAllText(filePath, EditorTextBox.Text, Encoding.UTF8);
            _currentFilePath = filePath;
            UpdateTitle();
            MessageBox.Show(
                "Файл успешно сохранён.",
                "Сохранение",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить файл:\n{ex.Message}",
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Обновляет заголовок окна в зависимости от текущего файла.
    /// </summary>
    private void UpdateTitle()
    {
        Title = _currentFilePath != null
            ? $"Текстовый редактор — {Path.GetFileName(_currentFilePath)}"
            : "Текстовый редактор — новый документ";
    }
}
