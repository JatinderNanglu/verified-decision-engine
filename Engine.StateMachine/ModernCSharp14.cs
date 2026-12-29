using System.Text.Json.Serialization;

namespace Engine.StateMachine;

public sealed class VendorPayoutV2
{
    public required string VendorId
    {
        get;
        init => field = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("VendorId cannot be empty.", nameof(value))
            : value.Trim().ToUpperInvariant();
    }

    public required decimal Amount
    {
        get;
        init => field = value > 0
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Amount must be positive.");
    }

    public string? AuditNote { get; set; }
}

public static class VendorPayoutExtensions
{
    extension(VendorPayoutV2 payout)
    {
        public bool RequiresDualApproval => payout.Amount > 10_000m;
    }

    extension(VendorPayoutV2)
    {
        public static decimal HighValueThreshold => 10_000m;
    }
}

public static class SpanConversionCheck
{
    public static int CountHighValueTags(string[] tags)
    {
        ReadOnlySpan<string> span = tags; // implicit array -> ReadOnlySpan conversion
        var count = 0;
        foreach (var tag in span)
        {
            if (tag.StartsWith("RISK_", StringComparison.Ordinal))
                count++;
        }
        return count;
    }
}

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow)]
[JsonSerializable(typeof(VendorPayoutV2))]
public partial class EngineJsonContext : JsonSerializerContext;
