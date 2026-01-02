namespace AICompanion.App.Services.Interfaces;

/// <summary>
/// Enhanced voice service with multi-language support
/// </summary>
public interface IEnhancedVoiceService
{
    /// <summary>
    /// Transcribe audio file to text with automatic language detection
    /// </summary>
    /// <param name="audioFilePath">Path to audio file (mp3, wav, etc.)</param>
    /// <returns>Transcribed text and detected language</returns>
    Task<(string Text, string DetectedLanguage)> TranscribeAudioAsync(string audioFilePath);

    /// <summary>
    /// Transcribe audio file to text with specific language
    /// </summary>
    /// <param name="audioFilePath">Path to audio file</param>
    /// <param name="language">Target language code (e.g., "en", "zh", "ja")</param>
    /// <returns>Transcribed text</returns>
    Task<string> TranscribeAudioAsync(string audioFilePath, string language);

    /// <summary>
    /// Speak text using TTS with specified language
    /// </summary>
    /// <param name="text">Text to speak</param>
    /// <param name="language">Language code (e.g., "en-US", "zh-CN")</param>
    Task SpeakAsync(string text, string language = "en-US");

    /// <summary>
    /// Speak text using TTS with specific voice name
    /// </summary>
    /// <param name="text">Text to speak</param>
    /// <param name="voiceName">Specific voice name to use</param>
    /// <param name="language">Language code for fallback</param>
    Task SpeakWithVoiceAsync(string text, string voiceName, string language = "en-US");

    /// <summary>
    /// Stop current speech
    /// </summary>
    void StopSpeaking();

    /// <summary>
    /// Get available voices for a specific language
    /// </summary>
    /// <param name="language">Language code</param>
    /// <returns>List of available voice names</returns>
    List<string> GetAvailableVoices(string language = "en-US");

    /// <summary>
    /// Detect language from text
    /// </summary>
    /// <param name="text">Input text</param>
    /// <returns>Detected language code</returns>
    string DetectLanguage(string text);

    /// <summary>
    /// Check if voice service is available
    /// </summary>
    bool IsAvailable { get; }
}
