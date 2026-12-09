using System.Globalization;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using Translator.Core.Interfaces;
using Translator.Core.Models;

namespace Translator.App.Speech;

public sealed class WindowsTextToSpeechService : ITextToSpeechService, IDisposable
{
    private SpeechSynthesizer? speechSynthesizer;

    public SpeechOperationResult StartSpeaking(string text, string languageCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentException.ThrowIfNullOrWhiteSpace(languageCode);

        try
        {
            var synthesizer = speechSynthesizer ??= new SpeechSynthesizer();
            synthesizer.SpeakAsyncCancelAll();
            var language = CultureInfo.GetCultureInfo(languageCode).TwoLetterISOLanguageName;
            var voice = synthesizer.GetInstalledVoices()
                .FirstOrDefault(installedVoice =>
                    installedVoice.Enabled &&
                    installedVoice.VoiceInfo?.Culture is { } voiceCulture &&
                    string.Equals(
                        voiceCulture.TwoLetterISOLanguageName,
                        language,
                        StringComparison.OrdinalIgnoreCase));
            if (voice is null)
                return SpeechOperationResult.NoCompatibleVoice;

            var voiceName = voice.VoiceInfo?.Name;
            if (string.IsNullOrWhiteSpace(voiceName))
                return SpeechOperationResult.Unavailable;

            synthesizer.SelectVoice(voiceName);
            synthesizer.SpeakAsync(text);
            return SpeechOperationResult.Started;
        }
        catch (Exception exception) when (
            exception is COMException
                or ArgumentException
                or InvalidOperationException
                or PlatformNotSupportedException)
        {
            return SpeechOperationResult.Unavailable;
        }
    }

    public SpeechOperationResult StopSpeaking()
    {
        if (speechSynthesizer is null)
            return SpeechOperationResult.Stopped;

        try
        {
            speechSynthesizer.SpeakAsyncCancelAll();
            return SpeechOperationResult.Stopped;
        }
        catch (Exception exception) when (
            exception is COMException
                or InvalidOperationException
                or PlatformNotSupportedException)
        {
            return SpeechOperationResult.Unavailable;
        }
    }

    public void Dispose()
    {
        speechSynthesizer?.Dispose();
        speechSynthesizer = null;
    }
}
