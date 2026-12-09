using Translator.Core.Models;

namespace Translator.Core.Interfaces;

public interface ITextToSpeechService
{
    SpeechOperationResult StartSpeaking(string text, string languageCode);
    SpeechOperationResult StopSpeaking();
}
