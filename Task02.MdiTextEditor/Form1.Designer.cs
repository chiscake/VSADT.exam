namespace Task02.MdiTextEditor;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        toolStrip = new ToolStrip();
        newButton = new ToolStripButton();
        openButton = new ToolStripButton();
        saveButton = new ToolStripButton();
        saveAsButton = new ToolStripButton();
        windowSeparator = new ToolStripSeparator();
        cascadeButton = new ToolStripButton();
        tileHorizontalButton = new ToolStripButton();
        tileVerticalButton = new ToolStripButton();
        toolStrip.SuspendLayout();
        SuspendLayout();
        //
        // toolStrip
        //
        toolStrip.Items.AddRange(new ToolStripItem[]
        {
            newButton, openButton, saveButton, saveAsButton,
            windowSeparator, cascadeButton, tileHorizontalButton, tileVerticalButton
        });
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(800, 25);
        toolStrip.TabIndex = 0;
        toolStrip.Text = "toolStrip";
        //
        // newButton
        //
        newButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        newButton.Name = "newButton";
        newButton.Size = new Size(47, 22);
        newButton.Text = "Новый";
        newButton.Click += NewButton_Click;
        //
        // openButton
        //
        openButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        openButton.Name = "openButton";
        openButton.Size = new Size(55, 22);
        openButton.Text = "Открыть";
        openButton.Click += OpenButton_Click;
        //
        // saveButton
        //
        saveButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(65, 22);
        saveButton.Text = "Сохранить";
        saveButton.Click += SaveButton_Click;
        //
        // saveAsButton
        //
        saveAsButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        saveAsButton.Name = "saveAsButton";
        saveAsButton.Size = new Size(85, 22);
        saveAsButton.Text = "Сохранить как";
        saveAsButton.Click += SaveAsButton_Click;
        //
        // cascadeButton
        //
        cascadeButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        cascadeButton.Name = "cascadeButton";
        cascadeButton.Size = new Size(68, 22);
        cascadeButton.Text = "Каскадом";
        cascadeButton.Click += CascadeButton_Click;
        //
        // tileHorizontalButton
        //
        tileHorizontalButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tileHorizontalButton.Name = "tileHorizontalButton";
        tileHorizontalButton.Size = new Size(103, 22);
        tileHorizontalButton.Text = "По горизонтали";
        tileHorizontalButton.Click += TileHorizontalButton_Click;
        //
        // tileVerticalButton
        //
        tileVerticalButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tileVerticalButton.Name = "tileVerticalButton";
        tileVerticalButton.Size = new Size(88, 22);
        tileVerticalButton.Text = "По вертикали";
        tileVerticalButton.Click += TileVerticalButton_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(toolStrip);
        IsMdiContainer = true;
        MainMenuStrip = null;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Текстовый редактор (MDI)";
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolStrip toolStrip;
    private ToolStripButton newButton;
    private ToolStripButton openButton;
    private ToolStripButton saveButton;
    private ToolStripButton saveAsButton;
    private ToolStripSeparator windowSeparator;
    private ToolStripButton cascadeButton;
    private ToolStripButton tileHorizontalButton;
    private ToolStripButton tileVerticalButton;
}
