using Translator.App.Forms;
using Translator.App.Speech;
using Translator.Core.Models;
using Translator.Core.Services;
using Translator.Infrastructure.Persistence;
using Translator.Infrastructure.Translation;

namespace Translator.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var languages = new LanguageCatalog(
        [
            new Language("en", "English"),
            new Language("tr", "Turkish")
        ]);
        using var httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
        var translationService = new MyMemoryTranslationService(httpClient, languages);
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localAppData))
            throw new InvalidOperationException("The current user's LocalAppData folder is unavailable.");

        var historyPath = Path.Combine(
            localAppData,
            "YMH219-Translator",
            "translation-history.json");
        var historyRepository = new JsonHistoryRepository(historyPath);
        using var textToSpeechService = new WindowsTextToSpeechService();

        Application.Run(new MainForm(
            translationService,
            languages,
            historyRepository,
            textToSpeechService));
    }
}
