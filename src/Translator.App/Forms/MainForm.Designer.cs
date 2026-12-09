namespace Translator.App.Forms;

partial class MainForm
{
    private TableLayoutPanel rootLayout = null!;
    private ComboBox sourceLanguageComboBox = null!;
    private ComboBox targetLanguageComboBox = null!;
    private Button swapLanguagesButton = null!;
    private TextBox sourceTextBox = null!;
    private RichTextBox translatedTextBox = null!;
    private Button translateButton = null!;
    private Button cancelButton = null!;
    private Button clearButton = null!;
    private Button saveHistoryButton = null!;
    private Button openHistoryButton = null!;
    private Button speakButton = null!;
    private Button stopSpeakingButton = null!;
    private Label statusLabel = null!;
    private Label byteCountLabel = null!;

    private void InitializeComponent()
    {
        rootLayout = new TableLayoutPanel();
        var heading = new Label();
        var description = new Label();
        var privacyNotice = new Label();
        var languageLayout = new FlowLayoutPanel();
        var sourceLanguageLabel = new Label();
        var targetLanguageLabel = new Label();
        var contentLayout = new TableLayoutPanel();
        var sourceLabel = new Label();
        var translatedLabel = new Label();
        var footerLayout = new TableLayoutPanel();
        var actionLayout = new FlowLayoutPanel();

        sourceLanguageComboBox = new ComboBox();
        targetLanguageComboBox = new ComboBox();
        swapLanguagesButton = new Button();
        sourceTextBox = new TextBox();
        translatedTextBox = new RichTextBox();
        translateButton = new Button();
        cancelButton = new Button();
        clearButton = new Button();
        saveHistoryButton = new Button();
        openHistoryButton = new Button();
        speakButton = new Button();
        stopSpeakingButton = new Button();
        statusLabel = new Label();
        byteCountLabel = new Label();

        SuspendLayout();

        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Padding = new Padding(28, 22, 28, 20);
        rootLayout.ColumnCount = 1;
        rootLayout.RowCount = 6;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        heading.AutoSize = true;
        heading.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        heading.Text = "Multilingual Translator";

        description.AutoSize = true;
        description.Margin = new Padding(3, 2, 3, 14);
        description.Text = "Translate text between English and Turkish.";

        privacyNotice.AutoSize = true;
        privacyNotice.Dock = DockStyle.Fill;
        privacyNotice.MaximumSize = new Size(920, 0);
        privacyNotice.Margin = new Padding(0, 0, 0, 14);
        privacyNotice.Padding = new Padding(10, 8, 10, 8);
        privacyNotice.BackColor = Color.FromArgb(255, 246, 220);
        privacyNotice.ForeColor = Color.FromArgb(105, 72, 0);
        privacyNotice.Text = "Translation text is sent to MyMemory and may be retained by the provider. Do not submit confidential or sensitive information. Saved history stays on this device and is kept only when you choose Save.";

        languageLayout.AutoSize = true;
        languageLayout.Dock = DockStyle.Fill;
        languageLayout.FlowDirection = FlowDirection.LeftToRight;
        languageLayout.WrapContents = false;
        languageLayout.Margin = new Padding(0, 2, 0, 14);

        sourceLanguageLabel.AutoSize = true;
        sourceLanguageLabel.Anchor = AnchorStyles.Left;
        sourceLanguageLabel.Margin = new Padding(0, 8, 8, 0);
        sourceLanguageLabel.Text = "From";

        ConfigureLanguageComboBox(sourceLanguageComboBox);

        swapLanguagesButton.AutoSize = true;
        swapLanguagesButton.Margin = new Padding(10, 0, 10, 0);
        swapLanguagesButton.Text = "Swap";
        swapLanguagesButton.UseVisualStyleBackColor = true;

        targetLanguageLabel.AutoSize = true;
        targetLanguageLabel.Anchor = AnchorStyles.Left;
        targetLanguageLabel.Margin = new Padding(0, 8, 8, 0);
        targetLanguageLabel.Text = "To";

        ConfigureLanguageComboBox(targetLanguageComboBox);

        languageLayout.Controls.Add(sourceLanguageLabel);
        languageLayout.Controls.Add(sourceLanguageComboBox);
        languageLayout.Controls.Add(swapLanguagesButton);
        languageLayout.Controls.Add(targetLanguageLabel);
        languageLayout.Controls.Add(targetLanguageComboBox);

        contentLayout.Dock = DockStyle.Fill;
        contentLayout.ColumnCount = 2;
        contentLayout.RowCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Margin = new Padding(0, 0, 0, 14);

        sourceLabel.AutoSize = true;
        sourceLabel.Margin = new Padding(0, 0, 0, 6);
        sourceLabel.Text = "Text to translate";
        translatedLabel.AutoSize = true;
        translatedLabel.Margin = new Padding(12, 0, 0, 6);
        translatedLabel.Text = "Translation";

        sourceTextBox.AcceptsReturn = true;
        sourceTextBox.AcceptsTab = false;
        sourceTextBox.Dock = DockStyle.Fill;
        sourceTextBox.Font = new Font("Segoe UI", 11F);
        sourceTextBox.Multiline = true;
        sourceTextBox.PlaceholderText = "Type or paste text here...";
        sourceTextBox.ScrollBars = ScrollBars.Vertical;
        sourceTextBox.BorderStyle = BorderStyle.FixedSingle;
        sourceTextBox.Margin = new Padding(0, 0, 12, 0);

        translatedTextBox.Dock = DockStyle.Fill;
        translatedTextBox.Font = new Font("Segoe UI", 11F);
        translatedTextBox.ReadOnly = true;
        translatedTextBox.BorderStyle = BorderStyle.FixedSingle;
        translatedTextBox.BackColor = SystemColors.Window;
        translatedTextBox.Margin = new Padding(0);

        contentLayout.Controls.Add(sourceLabel, 0, 0);
        contentLayout.Controls.Add(translatedLabel, 1, 0);
        contentLayout.Controls.Add(sourceTextBox, 0, 1);
        contentLayout.Controls.Add(translatedTextBox, 1, 1);

        footerLayout.Dock = DockStyle.Fill;
        footerLayout.ColumnCount = 1;
        footerLayout.RowCount = 2;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        actionLayout.AutoSize = true;
        actionLayout.Dock = DockStyle.Fill;
        actionLayout.FlowDirection = FlowDirection.LeftToRight;
        actionLayout.WrapContents = false;
        actionLayout.Margin = new Padding(0, 0, 0, 8);

        translateButton.AutoSize = true;
        translateButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        translateButton.Text = "Translate";
        translateButton.UseVisualStyleBackColor = true;
        translateButton.Margin = new Padding(0, 0, 8, 0);

        cancelButton.AutoSize = true;
        cancelButton.Text = "Cancel";
        cancelButton.Enabled = false;
        cancelButton.UseVisualStyleBackColor = true;
        cancelButton.Margin = new Padding(0, 0, 8, 0);

        clearButton.AutoSize = true;
        clearButton.Text = "Clear";
        clearButton.UseVisualStyleBackColor = true;
        clearButton.Margin = new Padding(0, 0, 8, 0);

        saveHistoryButton.AutoSize = true;
        saveHistoryButton.Text = "Save translation";
        saveHistoryButton.Enabled = false;
        saveHistoryButton.UseVisualStyleBackColor = true;
        saveHistoryButton.Margin = new Padding(0, 0, 8, 0);

        openHistoryButton.AutoSize = true;
        openHistoryButton.Text = "History";
        openHistoryButton.UseVisualStyleBackColor = true;
        openHistoryButton.Margin = new Padding(0, 0, 8, 0);

        speakButton.AutoSize = true;
        speakButton.Text = "Read aloud";
        speakButton.Enabled = false;
        speakButton.UseVisualStyleBackColor = true;
        speakButton.Margin = new Padding(0, 0, 8, 0);

        stopSpeakingButton.AutoSize = true;
        stopSpeakingButton.Text = "Stop speech";
        stopSpeakingButton.Enabled = false;
        stopSpeakingButton.UseVisualStyleBackColor = true;

        actionLayout.Controls.Add(translateButton);
        actionLayout.Controls.Add(cancelButton);
        actionLayout.Controls.Add(clearButton);
        actionLayout.Controls.Add(saveHistoryButton);
        actionLayout.Controls.Add(openHistoryButton);
        actionLayout.Controls.Add(speakButton);
        actionLayout.Controls.Add(stopSpeakingButton);

        var infoLayout = new TableLayoutPanel();
        infoLayout.Dock = DockStyle.Fill;
        infoLayout.ColumnCount = 2;
        infoLayout.RowCount = 1;
        infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        statusLabel.AutoSize = true;
        statusLabel.Anchor = AnchorStyles.Left;
        statusLabel.Text = "Ready.";

        byteCountLabel.AutoSize = true;
        byteCountLabel.Anchor = AnchorStyles.Right;
        byteCountLabel.TextAlign = ContentAlignment.MiddleRight;

        infoLayout.Controls.Add(statusLabel, 0, 0);
        infoLayout.Controls.Add(byteCountLabel, 1, 0);
        footerLayout.Controls.Add(actionLayout, 0, 0);
        footerLayout.Controls.Add(infoLayout, 0, 1);

        rootLayout.Controls.Add(heading, 0, 0);
        rootLayout.Controls.Add(description, 0, 1);
        rootLayout.Controls.Add(privacyNotice, 0, 2);
        rootLayout.Controls.Add(languageLayout, 0, 3);
        rootLayout.Controls.Add(contentLayout, 0, 4);
        rootLayout.Controls.Add(footerLayout, 0, 5);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 700);
        MinimumSize = new Size(720, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 — Multilingual Translator";
        AcceptButton = translateButton;
        Controls.Add(rootLayout);
        ResumeLayout(false);
    }

    private static void ConfigureLanguageComboBox(ComboBox comboBox)
    {
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBox.Width = 180;
        comboBox.Margin = new Padding(0, 2, 0, 0);
        comboBox.FormattingEnabled = true;
    }
}
