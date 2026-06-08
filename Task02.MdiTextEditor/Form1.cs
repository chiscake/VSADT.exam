using System.Text;

namespace Task02.MdiTextEditor;

public partial class Form1 : Form
{
    /// <summary>
    /// Инициализирует главное MDI-окно и открывает первый документ.
    /// </summary>
    public Form1()
    {
        InitializeComponent();
        CreateDocument();
    }

    /// <summary>
    /// Активный дочерний документ MDI.
    /// </summary>
    private DocumentForm? ActiveDocument =>
        ActiveMdiChild as DocumentForm;

    /// <summary>
    /// Создаёт новый пустой документ.
    /// </summary>
    private void NewButton_Click(object sender, EventArgs e) => CreateDocument();

    /// <summary>
    /// Открывает файл и загружает его в новый документ.
    /// </summary>
    private void OpenButton_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Открыть текстовый файл",
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            DefaultExt = "txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var document = CreateDocument();
            document.DocumentText = File.ReadAllText(dialog.FileName, Encoding.UTF8);
            document.FilePath = dialog.FileName;
            document.UpdateTitle();
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                $"Не удалось открыть файл:\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Сохраняет текст активного документа в текущий файл или открывает диалог.
    /// </summary>
    private void SaveButton_Click(object sender, EventArgs e)
    {
        var document = ActiveDocument;
        if (document == null)
        {
            MessageBox.Show(
                "Нет открытого документа для сохранения.",
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (document.FilePath == null)
        {
            SaveAsButton_Click(sender, e);
            return;
        }

        SaveDocumentToFile(document, document.FilePath);
    }

    /// <summary>
    /// Открывает диалог сохранения и записывает текст активного документа в новый файл.
    /// </summary>
    private void SaveAsButton_Click(object sender, EventArgs e)
    {
        var document = ActiveDocument;
        if (document == null)
        {
            MessageBox.Show(
                "Нет открытого документа для сохранения.",
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить текст в файл",
            Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            DefaultExt = "txt",
            FileName = document.FilePath != null
                ? Path.GetFileName(document.FilePath)
                : "document.txt"
        };

        if (!string.IsNullOrEmpty(document.FilePath))
            dialog.InitialDirectory = Path.GetDirectoryName(document.FilePath);

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        SaveDocumentToFile(document, dialog.FileName);
    }

    /// <summary>
    /// Записывает текст документа в указанный файл.
    /// </summary>
    private static void SaveDocumentToFile(DocumentForm document, string filePath)
    {
        try
        {
            File.WriteAllText(filePath, document.DocumentText, Encoding.UTF8);
            document.FilePath = filePath;
            document.UpdateTitle();
            MessageBox.Show(
                "Файл успешно сохранён.",
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить файл:\n{ex.Message}",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Располагает дочерние окна каскадом.
    /// </summary>
    private void CascadeButton_Click(object sender, EventArgs e) =>
        LayoutMdi(MdiLayout.Cascade);

    /// <summary>
    /// Располагает дочерние окна плиткой по горизонтали.
    /// </summary>
    private void TileHorizontalButton_Click(object sender, EventArgs e) =>
        LayoutMdi(MdiLayout.TileHorizontal);

    /// <summary>
    /// Располагает дочерние окна плиткой по вертикали.
    /// </summary>
    private void TileVerticalButton_Click(object sender, EventArgs e) =>
        LayoutMdi(MdiLayout.TileVertical);

    /// <summary>
    /// Создаёт и отображает новое дочернее окно документа.
    /// </summary>
    private DocumentForm CreateDocument()
    {
        var document = new DocumentForm
        {
            MdiParent = this
        };
        document.Show();
        return document;
    }
}
