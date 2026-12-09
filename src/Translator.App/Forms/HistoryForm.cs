using Translator.Core.Interfaces;
using Translator.Core.Models;

namespace Translator.App.Forms;

public partial class HistoryForm : Form
{
    private readonly IHistoryRepository historyRepository;
    private bool isClosing;

    public HistoryForm(IHistoryRepository historyRepository)
    {
        ArgumentNullException.ThrowIfNull(historyRepository);
        this.historyRepository = historyRepository;

        InitializeComponent();
        historyListBox.SelectedIndexChanged += HandleSelectionChanged;
        clearHistoryButton.Click += async (_, _) => await ClearHistoryAsync();
        Shown += async (_, _) => await LoadHistoryAsync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        isClosing = true;
        base.OnFormClosing(e);
    }

    private async Task LoadHistoryAsync()
    {
        historyListBox.Enabled = false;
        clearHistoryButton.Enabled = false;
        statusLabel.Text = "Loading saved translations...";

        try
        {
            var items = await historyRepository.LoadAsync();
            if (isClosing)
                return;

            historyListBox.Items.Clear();
            historyListBox.Items.AddRange(items
                .Select(item => new HistoryListRow(item))
                .Cast<object>()
                .ToArray());
            statusLabel.Text = items.Count == 0
                ? "No saved translations."
                : $"{items.Count} saved translation(s).";
        }
        catch (InvalidDataException)
        {
            if (!isClosing)
            {
                statusLabel.Text =
                    "Saved history is damaged or an interrupted write was found. It was not changed; use Clear history to remove it.";
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            if (!isClosing)
                statusLabel.Text = "Could not read local translation history.";
        }
        finally
        {
            if (!isClosing)
            {
                historyListBox.Enabled = true;
                clearHistoryButton.Enabled = true;
            }
        }
    }

    private async Task ClearHistoryAsync()
    {
        var confirmation = MessageBox.Show(
            this,
            "This permanently deletes saved translations, including any unreadable history file. Continue?",
            "Delete translation history",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (confirmation != DialogResult.Yes)
            return;

        clearHistoryButton.Enabled = false;
        try
        {
            await historyRepository.ClearAsync();
            if (isClosing)
                return;

            historyListBox.Items.Clear();
            sourceTextBox.Clear();
            translatedTextBox.Clear();
            statusLabel.Text = "Saved translation history was deleted.";
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            if (!isClosing)
                statusLabel.Text = "Could not delete local translation history.";
        }
        finally
        {
            if (!isClosing)
                clearHistoryButton.Enabled = true;
        }
    }

    private void HandleSelectionChanged(object? sender, EventArgs e)
    {
        if (historyListBox.SelectedItem is not HistoryListRow row)
        {
            sourceTextBox.Clear();
            translatedTextBox.Clear();
            return;
        }

        sourceTextBox.Text = row.Item.SourceText;
        translatedTextBox.Text = row.Item.TranslatedText;
    }

    private sealed record HistoryListRow(TranslationHistoryItem Item)
    {
        public override string ToString() =>
            $"{Item.CreatedAtUtc.ToLocalTime():g} · {Item.SourceLanguageCode} → {Item.TargetLanguageCode}";
    }
}
