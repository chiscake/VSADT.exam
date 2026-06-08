using System.Text;

namespace Task02.MdiTextEditor;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        CreateDocument();
    }

    private DocumentForm? ActiveDocument =>
        ActiveMdiChild as DocumentForm;

    private void NewButton_Click(object sender, EventArgs e) => CreateDocument();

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

        try
        {
            File.WriteAllText(dialog.FileName, document.DocumentText, Encoding.UTF8);
            document.FilePath = dialog.FileName;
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

    private void CascadeButton_Click(object sender, EventArgs e) =>
        LayoutMdi(MdiLayout.Cascade);

    private void TileHorizontalButton_Click(object sender, EventArgs e) =>
        LayoutMdi(MdiLayout.TileHorizontal);

    private void TileVerticalButton_Click(object sender, EventArgs e) =>
        LayoutMdi(MdiLayout.TileVertical);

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
