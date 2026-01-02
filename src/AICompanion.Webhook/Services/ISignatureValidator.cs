namespace AICompanion.Webhook.Services;

/// <summary>
/// Validates Zalo webhook request signatures.
/// </summary>
public interface ISignatureValidator
{
    /// <summary>
    /// Validates webhook signature against request body.
    /// </summary>
    /// <param name="signature">Signature from X-ZaloOA-Signature header</param>
    /// <param name="body">Raw request body</param>
    /// <returns>True if signature is valid</returns>
    bool Validate(string signature, string body);
}
