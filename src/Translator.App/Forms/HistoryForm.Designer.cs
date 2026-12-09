namespace Translator.App.Forms;

partial class HistoryForm
{
    private ListBox historyListBox = null!;
    private TextBox sourceTextBox = null!;
    private TextBox translatedTextBox = null!;
    private Label statusLabel = null!;
    private Button clearHistoryButton = null!;

    private void InitializeComponent()
    {
        var rootLayout = new TableLayoutPanel();
        var heading = new Label();
        var privacyNotice = new Label();
        var entriesLabel = new Label();
        var detailsLayout = new TableLayoutPanel();
        var sourceLabel = new Label();
        var translatedLabel = new Label();
        var footerLayout = new TableLayoutPanel();
        var closeButton = new Button();

        historyListBox = new ListBox();
        sourceTextBox = new TextBox();
        translatedTextBox = new TextBox();
        statusLabel = new Label();
        clearHistoryButton = new Button();

        SuspendLayout();

        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Padding = new Padding(20);
        rootLayout.ColumnCount = 1;
        rootLayout.RowCount = 6;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        heading.AutoSize = true;
        heading.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        heading.Margin = new Padding(0, 0, 0, 8);
        heading.Text = "Saved translation history";

        privacyNotice.AutoSize = true;
        privacyNotice.Dock = DockStyle.Fill;
        privacyNotice.MaximumSize = new Size(740, 0);
        privacyNotice.Margin = new Padding(0, 0, 0, 12);
        privacyNotice.Text =
            "History is stored locally on this Windows account. Saving is explicit; clear history to delete saved entries.";

        entriesLabel.AutoSize = true;
        entriesLabel.Margin = new Padding(0, 0, 0, 5);
        entriesLabel.Text = "Saved entries";

        historyListBox.Dock = DockStyle.Fill;
        historyListBox.IntegralHeight = false;
        historyListBox.Margin = new Padding(0, 0, 0, 12);

        detailsLayout.Dock = DockStyle.Fill;
        detailsLayout.ColumnCount = 2;
        detailsLayout.RowCount = 2;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.Margin = new Padding(0, 0, 0, 12);

        sourceLabel.AutoSize = true;
        sourceLabel.Margin = new Padding(0, 0, 8, 5);
        sourceLabel.Text = "Source text";
        translatedLabel.AutoSize = true;
        translatedLabel.Margin = new Padding(8, 0, 0, 5);
        translatedLabel.Text = "Saved translation";

        ConfigureTextBox(sourceTextBox);
        sourceTextBox.Margin = new Padding(0, 0, 8, 0);
        ConfigureTextBox(translatedTextBox);
        translatedTextBox.Margin = new Padding(8, 0, 0, 0);

        detailsLayout.Controls.Add(sourceLabel, 0, 0);
        detailsLayout.Controls.Add(translatedLabel, 1, 0);
        detailsLayout.Controls.Add(sourceTextBox, 0, 1);
        detailsLayout.Controls.Add(translatedTextBox, 1, 1);

        footerLayout.Dock = DockStyle.Fill;
        footerLayout.ColumnCount = 3;
        footerLayout.RowCount = 1;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        statusLabel.AutoSize = true;
        statusLabel.Anchor = AnchorStyles.Left;
        statusLabel.Margin = new Padding(0, 8, 8, 0);
        statusLabel.Text = "Ready.";

        clearHistoryButton.AutoSize = true;
        clearHistoryButton.Text = "Clear history";
        clearHistoryButton.UseVisualStyleBackColor = true;
        clearHistoryButton.Margin = new Padding(0, 0, 8, 0);

        closeButton.AutoSize = true;
        closeButton.Text = "Close";
        closeButton.UseVisualStyleBackColor = true;
        closeButton.DialogResult = DialogResult.OK;

        footerLayout.Controls.Add(statusLabel, 0, 0);
        footerLayout.Controls.Add(clearHistoryButton, 1, 0);
        footerLayout.Controls.Add(closeButton, 2, 0);

        rootLayout.Controls.Add(heading, 0, 0);
        rootLayout.Controls.Add(privacyNotice, 0, 1);
        rootLayout.Controls.Add(entriesLabel, 0, 2);
        rootLayout.Controls.Add(historyListBox, 0, 3);
        rootLayout.Controls.Add(detailsLayout, 0, 4);
        rootLayout.Controls.Add(footerLayout, 0, 5);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 640);
        MinimumSize = new Size(680, 520);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Translation history";
        CancelButton = closeButton;
        Controls.Add(rootLayout);
        ResumeLayout(false);
    }

    private static void ConfigureTextBox(TextBox textBox)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.Multiline = true;
        textBox.ReadOnly = true;
        textBox.ScrollBars = ScrollBars.Vertical;
        textBox.BorderStyle = BorderStyle.FixedSingle;
    }
}
