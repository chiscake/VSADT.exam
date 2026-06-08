namespace Task02.MdiTextEditor;

internal sealed class DocumentForm : Form
{
    private readonly TextBox _textBox = new();

    public string? FilePath { get; set; }

    public DocumentForm()
    {
        Text = "Без названия";
        _textBox.Dock = DockStyle.Fill;
        _textBox.Multiline = true;
        _textBox.ScrollBars = ScrollBars.Both;
        _textBox.Font = new Font("Consolas", 12F);
        _textBox.WordWrap = false;
        _textBox.AcceptsTab = true;
        Controls.Add(_textBox);
    }

    public string DocumentText
    {
        get => _textBox.Text;
        set => _textBox.Text = value;
    }

    public void UpdateTitle()
    {
        Text = FilePath != null ? Path.GetFileName(FilePath) : "Без названия";
    }
}
