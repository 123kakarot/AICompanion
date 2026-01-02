namespace AICompanion.App.Models.Enums;

/// <summary>
/// Direction of a message (inbound/outbound).
/// </summary>
public enum MessageDirection
{
    /// <summary>Message received from user via Zalo.</summary>
    Inbound = 0,

    /// <summary>Message sent to user via Zalo.</summary>
    Outbound = 1
}
