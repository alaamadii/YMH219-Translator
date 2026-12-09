using Translator.App.Forms;
using Translator.Core.Models;
using Translator.Core.Services;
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

        Application.Run(new MainForm(translationService, languages));
    }
}
