using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AICompanion.App.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace AICompanion.App.Services;

public class EnhancedVoiceService : IEnhancedVoiceService
{
    private readonly ILogger<EnhancedVoiceService> _logger;
    private readonly SpeechSynthesizer _synthesizer;
    private readonly Dictionary<string, CultureInfo> _languageMap;
    private string _preferredLanguage = "en-US";

    public bool IsAvailable => true;

    public EnhancedVoiceService(ILogger<EnhancedVoiceService> logger)
    {
        _logger = logger;
        _synthesizer = new SpeechSynthesizer();
        _synthesizer.SetOutputToDefaultAudioDevice();

        // Map language codes to cultures
        _languageMap = new Dictionary<string, CultureInfo>
        {
            { "en", new CultureInfo("en-US") },
            { "zh", new CultureInfo("zh-CN") },
            { "zh-CN", new CultureInfo("zh-CN") },
            { "zh-TW", new CultureInfo("zh-TW") },
            { "ja", new CultureInfo("ja-JP") },
            { "ko", new CultureInfo("ko-KR") },
            { "es", new CultureInfo("es-ES") },
            { "fr", new CultureInfo("fr-FR") },
            { "de", new CultureInfo("de-DE") },
            { "it", new CultureInfo("it-IT") },
            { "ru", new CultureInfo("ru-RU") },
            { "pt", new CultureInfo("pt-BR") },
            { "ar", new CultureInfo("ar-SA") },
            { "hi", new CultureInfo("hi-IN") },
            { "vi", new CultureInfo("vi-VN") }
        };

        _logger.LogInformation("Enhanced Voice Service initialized");
    }

    public async Task<(string Text, string DetectedLanguage)> TranscribeAudioAsync(string audioFilePath)
    {
        // For now, use Windows speech recognition
        // TODO: Integrate with OpenAI Whisper API for better multi-language support
        _logger.LogWarning("TranscribeAudioAsync not fully implemented - using fallback");

        // Fallback to Windows speech recognition
        var text = await Task.Run(() => TranscribeWithWindowsSpeech(audioFilePath));
        var language = DetectLanguage(text);

        return (text, language);
    }

    public async Task<string> TranscribeAudioAsync(string audioFilePath, string language)
    {
        _logger.LogInformation("Transcribing audio with language: {Language}", language);
        var (text, _) = await TranscribeAudioAsync(audioFilePath);
        return text;
    }

    private string TranscribeWithWindowsSpeech(string audioFilePath)
    {
        try
        {
            using var recognizer = new SpeechRecognitionEngine();
            recognizer.LoadGrammar(new DictationGrammar());
            recognizer.SetInputToWaveFile(audioFilePath);

            var result = recognizer.Recognize();
            return result?.Text ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Windows speech recognition failed");
            return string.Empty;
        }
    }

    public async Task SpeakAsync(string text, string language = "en-US")
    {
        await Task.Run(() =>
        {
            try
            {
                _synthesizer.SpeakAsyncCancelAll();

                // Try to find voice for the specified language
                var voice = FindVoiceForLanguage(language);
                if (voice != null)
                {
                    _synthesizer.SelectVoice(voice.VoiceInfo.Name);
                    _logger.LogInformation("Speaking with voice: {Voice} for language: {Language}",
                        voice.VoiceInfo.Name, language);
                }
                else
                {
                    _logger.LogWarning("No voice found for language: {Language}, using default", language);
                }

                _synthesizer.SpeakAsync(text);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Speech synthesis failed");
            }
        });
    }

    public async Task SpeakWithVoiceAsync(string text, string voiceName, string language = "en-US")
    {
        await Task.Run(() =>
        {
            try
            {
                _synthesizer.SpeakAsyncCancelAll();

                // Try to use the specified voice name
                if (!string.IsNullOrEmpty(voiceName))
                {
                    try
                    {
                        _synthesizer.SelectVoice(voiceName);
                        _logger.LogInformation("Speaking with selected voice: {Voice}", voiceName);
                    }
                    catch (ArgumentException ex)
                    {
                        _logger.LogWarning(ex, "Failed to select voice {Voice}, falling back to language-based selection", voiceName);

                        // Fallback to language-based voice selection
                        var voice = FindVoiceForLanguage(language);
                        if (voice != null)
                        {
                            _synthesizer.SelectVoice(voice.VoiceInfo.Name);
                            _logger.LogInformation("Using fallback voice: {Voice}", voice.VoiceInfo.Name);
                        }
                    }
                }
                else
                {
                    // No voice specified, use language-based selection
                    var voice = FindVoiceForLanguage(language);
                    if (voice != null)
                    {
                        _synthesizer.SelectVoice(voice.VoiceInfo.Name);
                    }
                }

                _synthesizer.SpeakAsync(text);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Speech synthesis failed");
            }
        });
    }

    public void StopSpeaking()
    {
        _synthesizer.SpeakAsyncCancelAll();
    }

    public List<string> GetAvailableVoices(string language = "en-US")
    {
        var voices = new List<string>();

        try
        {
            var installedVoices = _synthesizer.GetInstalledVoices();
            var culture = GetCultureForLanguage(language);

            foreach (var voice in installedVoices)
            {
                if (voice.Enabled && (culture == null || voice.VoiceInfo.Culture.Equals(culture)))
                {
                    voices.Add($"{voice.VoiceInfo.Name} ({voice.VoiceInfo.Culture.Name})");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get available voices");
        }

        return voices;
    }

    public string DetectLanguage(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "en";

        // Simple language detection based on character patterns
        // Chinese characters
        if (Regex.IsMatch(text, @"[\u4e00-\u9fff]"))
        {
            // Check for traditional vs simplified (rough heuristic)
            var traditionalChars = new[] { "臺", "灣", "繁", "體" };
            if (traditionalChars.Any(c => text.Contains(c)))
                return "zh-TW";
            return "zh-CN";
        }

        // Japanese (Hiragana, Katakana, Kanji)
        if (Regex.IsMatch(text, @"[\u3040-\u309f\u30a0-\u30ff\u4e00-\u9faf]"))
            return "ja";

        // Korean (Hangul)
        if (Regex.IsMatch(text, @"[\uac00-\ud7af]"))
            return "ko";

        // Arabic
        if (Regex.IsMatch(text, @"[\u0600-\u06ff]"))
            return "ar";

        // Cyrillic (Russian, etc.)
        if (Regex.IsMatch(text, @"[\u0400-\u04ff]"))
            return "ru";

        // Thai
        if (Regex.IsMatch(text, @"[\u0e00-\u0e7f]"))
            return "th";

        // Vietnamese (with diacritics)
        if (Regex.IsMatch(text, @"[àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ]", RegexOptions.IgnoreCase))
            return "vi";

        // Default to English
        return "en";
    }

    private InstalledVoice? FindVoiceForLanguage(string language)
    {
        var culture = GetCultureForLanguage(language);
        if (culture == null)
            return null;

        var voices = _synthesizer.GetInstalledVoices();

        // Try exact match first
        var exactMatch = voices.FirstOrDefault(v =>
            v.Enabled && v.VoiceInfo.Culture.Equals(culture));

        if (exactMatch != null)
            return exactMatch;

        // Try matching just the language part (e.g., "zh" matches "zh-CN" or "zh-TW")
        var languageCode = culture.TwoLetterISOLanguageName;
        var partialMatch = voices.FirstOrDefault(v =>
            v.Enabled && v.VoiceInfo.Culture.TwoLetterISOLanguageName == languageCode);

        return partialMatch;
    }

    private CultureInfo? GetCultureForLanguage(string language)
    {
        if (_languageMap.TryGetValue(language, out var culture))
            return culture;

        // Try to create culture directly
        try
        {
            return new CultureInfo(language);
        }
        catch
        {
            return null;
        }
    }

    public void SetPreferredLanguage(string language)
    {
        _preferredLanguage = language;
        _logger.LogInformation("Preferred language set to: {Language}", language);
    }
}
