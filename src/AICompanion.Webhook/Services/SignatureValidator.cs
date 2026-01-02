using System.Security.Cryptography;
using System.Text;

namespace AICompanion.Webhook.Services;

/// <summary>
/// Validates Zalo webhook signatures using HMAC-SHA256.
/// </summary>
public class SignatureValidator : ISignatureValidator
{
    private readonly string _oaSecretKey;
    private readonly ILogger<SignatureValidator> _logger;

    public SignatureValidator(IConfiguration configuration, ILogger<SignatureValidator> logger)
    {
        _oaSecretKey = configuration["Zalo:OASecretKey"] ?? "";
        _logger = logger;
    }

    public bool Validate(string signature, string body)
    {
        // Skip validation in development if no secret key configured
        if (string.IsNullOrEmpty(_oaSecretKey))
        {
            _logger.LogWarning("Zalo OA Secret Key not configured - skipping signature validation");
            return true;
        }

        if (string.IsNullOrEmpty(signature))
        {
            _logger.LogWarning("Missing X-ZaloOA-Signature header");
            return false;
        }

        try
        {
            // Zalo uses HMAC-SHA256 with OA Secret Key
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_oaSecretKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
            var computedSignature = Convert.ToBase64String(hash);

            var isValid = signature == computedSignature;
            if (!isValid)
            {
                _logger.LogWarning("Signature validation failed");
            }

            return isValid;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating signature");
            return false;
        }
    }
}
